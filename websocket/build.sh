#!/bin/bash
# Build the LearnSite WebSocket Chat Server (Mono / .NET Framework)
# Standalone build — server sources are in App_Code/ChatServer/
set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
PROJ_ROOT="$(cd "${SCRIPT_DIR}/.." && pwd)"
OUTPUT="${SCRIPT_DIR}/ChatServer.exe"

echo "Building ChatServer..."
mcs \
    -out:"${OUTPUT}" \
    -target:exe \
    -r:System.Web \
    "${SCRIPT_DIR}/Program.cs" \
    "${PROJ_ROOT}/App_Code/ChatServer/ChatServer.cs" \
    "${PROJ_ROOT}/App_Code/ChatServer/WsContext.cs" \
    "${PROJ_ROOT}/App_Code/ChatServer/SensitiveFilter.cs" \
    "${PROJ_ROOT}/App_Code/ChatServer/ChatLogger.cs"

echo "Build complete: ${OUTPUT}"
