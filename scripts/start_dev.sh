#!/bin/bash

set -e

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/.." && pwd)"
COMPOSE_FILE="$PROJECT_ROOT/docker-compose.yml"
DB_SERVICE="learnsite-db"
WEB_SERVICE="learnsite-web"
DB_HOST="${DB_HOST:-learnsite-db}"
DB_NAME="learnsite"
SQL_INIT_FILE="$PROJECT_ROOT/sql/learnsite.sql"
TARGET_PASSWORD="$(python3 - "$PROJECT_ROOT/web.config" <<'PY'
import sys
import xml.etree.ElementTree as ET

config_path = sys.argv[1]

try:
    root = ET.parse(config_path).getroot()
except Exception:
    print("")
    raise SystemExit(0)

password = ""
connection_strings = root.find("connectionStrings")
if connection_strings is not None:
    for element in connection_strings.findall("add"):
        if element.get("name") != "SqlServer":
            continue
        connection_string = element.get("connectionString", "")
        for part in connection_string.split(";"):
            key, separator, value = part.partition("=")
            if separator and key.strip().lower() == "pwd":
                password = value.strip()
                break
        if password:
            break

print(password)
PY
)"
LEGACY_PASSWORD="${LEGACY_DB_PASSWORD:-}"
LEGACY_CONTAINER_NAME="learnsite-mssql"

if [ -z "$TARGET_PASSWORD" ]; then
    echo "ERROR: Failed to read target SQL password from $PROJECT_ROOT/web.config"
    exit 1
fi

if ! command -v docker > /dev/null 2>&1; then
    echo "ERROR: docker is not installed."
    exit 1
fi

compose()
{
    docker compose -f "$COMPOSE_FILE" "$@"
}

docker_container_exists()
{
    docker ps -a --format '{{.Names}}' | grep -Fx "$1" > /dev/null 2>&1
}

read_container_password_env()
{
    local container_name="$1"
    local env_name="$2"

    docker inspect --format '{{range .Config.Env}}{{println .}}{{end}}' "$container_name" 2> /dev/null | while IFS= read -r line; do
        case "$line" in
            "$env_name"=*)
                printf '%s\n' "${line#*=}"
                break
                ;;
        esac
    done
}

discover_legacy_password()
{
    local compose_container_id
    local candidate

    if [ -n "$LEGACY_PASSWORD" ]; then
        printf '%s\n' "$LEGACY_PASSWORD"
        return 0
    fi

    compose_container_id="$(get_db_container_id)"
    if [ -n "$compose_container_id" ]; then
        candidate="$(read_container_password_env "$compose_container_id" "MSSQL_SA_PASSWORD")"
        if [ -n "$candidate" ] && [ "$candidate" != "$TARGET_PASSWORD" ]; then
            printf '%s\n' "$candidate"
            return 0
        fi
    fi

    if docker_container_exists "$LEGACY_CONTAINER_NAME"; then
        candidate="$(read_container_password_env "$LEGACY_CONTAINER_NAME" "MSSQL_SA_PASSWORD")"
        if [ -z "$candidate" ]; then
            candidate="$(read_container_password_env "$LEGACY_CONTAINER_NAME" "SA_PASSWORD")"
        fi
        if [ -n "$candidate" ] && [ "$candidate" != "$TARGET_PASSWORD" ]; then
            printf '%s\n' "$candidate"
            return 0
        fi
    fi

    return 1
}

get_db_container_id()
{
    compose ps -q "$DB_SERVICE"
}

wait_for_sql()
{
    local max_retries="${1:-40}"
    local retry_count=0
    local container_id

    container_id="$(get_db_container_id)"
    if [ -z "$container_id" ]; then
        return 1
    fi

    until docker exec "$container_id" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$TARGET_PASSWORD" -C -Q "SELECT 1" > /dev/null 2>&1; do
        retry_count=$((retry_count + 1))
        if [ "$retry_count" -ge "$max_retries" ]; then
            return 1
        fi
        sleep 3
    done

    return 0
}

ensure_database_initialized()
{
    local container_id

    container_id="$(get_db_container_id)"
    if [ -z "$container_id" ]; then
        echo "ERROR: Database container is not running."
        exit 1
    fi

    echo "Ensuring database '$DB_NAME' exists..."
    docker exec "$container_id" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$TARGET_PASSWORD" -C -Q "IF DB_ID(N'$DB_NAME') IS NULL CREATE DATABASE [$DB_NAME];"

    if [ -f "$SQL_INIT_FILE" ]; then
        echo "Applying $SQL_INIT_FILE to $DB_NAME..."
        docker cp "$SQL_INIT_FILE" "$container_id":/tmp/learnsite.sql
        docker exec "$container_id" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$TARGET_PASSWORD" -C -d "$DB_NAME" -i /tmp/learnsite.sql
    else
        echo "WARNING: SQL init file not found at $SQL_INIT_FILE"
    fi
}

escape_tsql_literal()
{
    printf '%s' "$1" | sed "s/'/''/g"
}

rotate_password_if_needed()
{
    local legacy_password_value="$1"
    local container_id
    local escaped_target_password

    if wait_for_sql 3; then
        echo "Target SQL password is already active."
        return 0
    fi

    if [ -z "$legacy_password_value" ]; then
        echo "Legacy SQL password could not be discovered."
        return 1
    fi

    container_id="$(get_db_container_id)"
    if [ -z "$container_id" ]; then
        echo "Database container is not running for password rotation."
        return 1
    fi

    echo "Trying discovered legacy password to rotate sa login..."
    if ! docker exec "$container_id" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$legacy_password_value" -C -Q "SELECT 1" > /dev/null 2>&1; then
        echo "Discovered legacy password was not accepted by the current SQL volume."
        return 1
    fi

    escaped_target_password="$(escape_tsql_literal "$TARGET_PASSWORD")"
    docker exec "$container_id" /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$legacy_password_value" -C -Q "ALTER LOGIN sa WITH PASSWORD = N'$escaped_target_password';"

    if ! wait_for_sql 10; then
        echo "Rotated SQL password but verification with the target password failed."
        return 1
    fi

    echo "Rotated SQL password to match web.config."
    return 0
}

cleanup_legacy_container()
{
    if docker_container_exists "$LEGACY_CONTAINER_NAME"; then
        echo "Removing legacy local dev container '$LEGACY_CONTAINER_NAME'..."
        docker rm -f "$LEGACY_CONTAINER_NAME" > /dev/null
    fi
}

rebuild_local_dev_database()
{
    echo "Running controlled rebuild for local dev SQL Server..."
    cleanup_legacy_container
    compose down -v --remove-orphans || true
    compose up -d "$DB_SERVICE"

    echo "Waiting for rebuilt SQL Server to accept the target password..."
    if ! wait_for_sql 50; then
        echo "ERROR: Rebuilt SQL Server did not accept the target password."
        compose logs "$DB_SERVICE"
        exit 1
    fi
}

echo "Starting local Docker development database sync..."
echo "Compose file: $COMPOSE_FILE"
echo "SQL host for web container: $DB_HOST"
echo "Target SQL password source: web.config"

export DB_PASSWORD="$TARGET_PASSWORD"
export DB_HOST="$DB_HOST"

DISCOVERED_LEGACY_PASSWORD="$(discover_legacy_password || true)"

if docker_container_exists "$LEGACY_CONTAINER_NAME"; then
    echo "Found legacy local dev container '$LEGACY_CONTAINER_NAME'."
fi

compose up -d "$DB_SERVICE"

echo "Waiting for SQL Server container to accept the target password..."
if ! wait_for_sql 15; then
    echo "SQL Server did not yet accept the target password."
    if ! rotate_password_if_needed "$DISCOVERED_LEGACY_PASSWORD"; then
        rebuild_local_dev_database
    fi
fi

ensure_database_initialized

echo "Starting development web service with synced database credentials..."
compose up -d --build --force-recreate "$WEB_SERVICE"

echo "=================================================="
echo "Development stack is ready."
echo "Database service: $DB_SERVICE"
echo "Web service: $WEB_SERVICE"
echo "Database: $DB_NAME"
echo "Username: sa"
echo "Password: $TARGET_PASSWORD"
echo "Application URL: http://localhost:8080"
echo "=================================================="
