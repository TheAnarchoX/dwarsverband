#!/usr/bin/env bash
set -euo pipefail

missing=0

check_tool() {
  local name="$1"
  local command_name="${2:-$1}"

  if command -v "$command_name" >/dev/null 2>&1; then
    printf "%-16s %s\n" "$name" "$(command -v "$command_name")"
  else
    printf "%-16s MISSING\n" "$name"
    missing=1
  fi
}

check_tool git
check_tool dotnet
check_tool node
check_tool npm
check_tool pnpm
check_tool python
check_tool uv
check_tool docker
check_tool make

if docker compose version >/dev/null 2>&1; then
  printf "%-16s %s\n" "docker compose" "$(docker compose version --short)"
else
  printf "%-16s MISSING\n" "docker compose"
  missing=1
fi

if [ "$missing" -ne 0 ]; then
  cat <<'EOF'

Install missing Arch Linux development dependencies with:

paru -S --needed git base-devel make curl jq \
  dotnet-sdk aspnet-runtime \
  nodejs npm pnpm \
  python python-pip python-uv \
  docker docker-compose

If pnpm is unavailable but corepack works:

corepack enable
corepack prepare pnpm@latest --activate
EOF
  exit 1
fi

if ! docker info >/dev/null 2>&1; then
  cat <<'EOF'

Docker CLI is installed, but the daemon is not reachable.
On WSL2, ensure Docker Desktop integration is enabled or start the Linux Docker service.
Project scaffolding and non-Docker builds can still run.
EOF
fi
