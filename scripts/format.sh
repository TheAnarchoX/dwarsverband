#!/usr/bin/env bash
set -euo pipefail

dotnet format services/api/Dwarsverband.Api.sln
pnpm --filter @dwarsverband/web lint
(
  cd workers/ingestion
  uv run ruff format .
  uv run ruff check . --fix
)
