#!/bin/bash
set -e

DB_HOST_VALUE="${DB_HOST:-learnsite-db}"
DB_PASSWORD_VALUE="${DB_PASSWORD:-}"

escape_sed_replacement()
{
    printf '%s' "$1" | sed 's/[\\&|]/\\&/g'
}

if [ ! -f "/app/web.config" ]; then
    echo "Missing /app/web.config"
    exit 1
fi

echo "Updating database connection in web.config..."
ESCAPED_HOST="$(escape_sed_replacement "$DB_HOST_VALUE")"
sed -i "s|__DB_HOST__|${ESCAPED_HOST}|g" /app/web.config

if [ -n "$DB_PASSWORD_VALUE" ]; then
    ESCAPED_PASSWORD="$(escape_sed_replacement "$DB_PASSWORD_VALUE")"
    sed -i "s|__DB_PASSWORD__|${ESCAPED_PASSWORD}|g" /app/web.config
fi

# Start WebSocket chat server in background
CHAT_LOG_DIR="${CHAT_LOG_DIR:-/app/log/chat}"
export CHAT_LOG_DIR
echo "Starting ChatServer on port 8188..."
mono /app/websocket/ChatServer.exe --port 8188 --logdir "${CHAT_LOG_DIR}" &
CHAT_PID=$!

# Ensure ChatServer is cleaned up on exit
cleanup() {
    echo "Stopping ChatServer (PID $CHAT_PID)..."
    kill "$CHAT_PID" 2>/dev/null || true
    wait "$CHAT_PID" 2>/dev/null || true
}
trap cleanup EXIT

echo "Starting XSP4..."
exec xsp4 --port 8080 --root /app --nonstop
