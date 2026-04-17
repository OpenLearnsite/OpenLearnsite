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
TARGET_PASSWORD="$(python3 -c 'import pathlib,re,sys; text=pathlib.Path(sys.argv[1]).read_text(); match=re.search(r"pwd=([^;]+);", text); print(match.group(1) if match else "")' "$PROJECT_ROOT/web.config")"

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

echo "Starting local Docker development database sync..."
echo "Compose file: $COMPOSE_FILE"
echo "SQL host for web container: $DB_HOST"
echo "Target SQL password source: web.config"

export DB_PASSWORD="$TARGET_PASSWORD"
export DB_HOST="$DB_HOST"

compose up -d "$DB_SERVICE"

echo "Waiting for SQL Server container to accept the target password..."
if ! wait_for_sql 40; then
    echo "ERROR: SQL Server did not accept the target password from web.config."
    compose logs "$DB_SERVICE"
    exit 1
fi

ensure_database_initialized

echo "=================================================="
echo "Development database is ready."
echo "Database service: $DB_SERVICE"
echo "Web service: $WEB_SERVICE"
echo "Database: $DB_NAME"
echo "Username: sa"
echo "Password: $TARGET_PASSWORD"
echo "Start full stack with: docker compose up -d --build $DB_SERVICE $WEB_SERVICE"
echo "=================================================="
