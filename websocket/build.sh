#!/bin/bash
# Build the LearnSite WebSocket Chat Server (Mono / .NET Framework)
set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
OUTPUT="${SCRIPT_DIR}/ChatServer.exe"

echo "Building ChatServer..."
mcs \
    -out:"${OUTPUT}" \
    -target:exe \
    -r:System.Web \
    -r:System.Runtime.Serialization \
    "${SCRIPT_DIR}/Program.cs" \
    "${SCRIPT_DIR}/ChatServer.cs" \
    "${SCRIPT_DIR}/WsContext.cs" \
    "${SCRIPT_DIR}/SensitiveFilter.cs" \
    "${SCRIPT_DIR}/ChatLogger.cs"

echo "Build complete: ${OUTPUT}"
