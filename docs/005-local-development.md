# Local Development

## Tool Check

```bash
./scripts/check-tools.sh
```

## Install Dependencies

```bash
pnpm install
cd workers/ingestion && uv sync
```

## Docker Compose

```bash
docker compose up --build
```

If Docker daemon access fails in WSL2, keep working on API/frontend/worker builds and fix Docker separately.

## API

```bash
cd services/api
dotnet restore
dotnet run --project src/Dwarsverband.Api/Dwarsverband.Api.csproj
dotnet test Dwarsverband.Api.sln
```

## Frontend

```bash
pnpm --filter @dwarsverband/web dev
pnpm --filter @dwarsverband/web build
```

## Python Worker

```bash
cd workers/ingestion
uv run dwarsverband-ingestion --once
uv run pytest tests
uv run ruff check .
uv run mypy
```

## Reset Local Docker State

```bash
./scripts/reset-local.sh
```
