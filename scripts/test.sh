#!/usr/bin/env bash
set -euo pipefail

dotnet test services/api/Dwarsverband.Api.sln
pnpm --filter @dwarsverband/web build
(
  cd workers/ingestion
  uv run pytest tests
  uv run ruff check .
  uv run mypy
)
