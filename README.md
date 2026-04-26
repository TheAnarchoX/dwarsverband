# Dwarsverband

Dwarsverband is a movement intelligence and resource platform for lawful, democratic, progressive activism in the Netherlands. It is shared infrastructure for movement memory, campaign dossiers, public-interest actor mapping, reusable resources, source-backed research, and cross-movement coordination. It is not a social network.

## Ethical And Safety Boundaries

- Support lawful civic action, democratic organising, public-interest research, and evidence-based campaigning.
- Do not build or use features for doxing, intimidation, stalking, harassment, sabotage, evasion of law enforcement, violence, or illegal access.
- Do not store private addresses, private phone numbers, family details, private schedules, or personal data unrelated to a person's public or professional role.
- Public officials, executives, lobbyists, spokespeople, and politicians may only be represented in their public/professional capacity with data minimisation.
- Every factual claim in the intelligence graph must be source-backed or clearly marked as unverified/draft.
- Facts, interpretation, review status, visibility, confidence, and correction metadata are separate concerns.

## Architecture

- `services/api`: .NET 10 ASP.NET Core modular monolith with vertical endpoint groups, EF Core, PostgreSQL, FluentValidation, OpenAPI/Swagger, health checks, structured logging, and RabbitMQ publishing.
- `apps/web`: React, TypeScript, Vite, Tailwind CSS, shadcn/ui-style components, React Router, TanStack Query, and Zod.
- `workers/ingestion`: Python worker using uv, pydantic, httpx, BeautifulSoup, tenacity, aio-pika, pytest, ruff, and mypy.
- `contracts/events`: language-neutral JSON event schemas using a CloudEvents-inspired envelope.
- `docker-compose.yml`: local Postgres, RabbitMQ, API, web, and ingestion worker.

Postgres is the system of record. Graph relationships are modelled relationally first so a graph projection can be added later.

## Prerequisites On Arch Linux / WSL2

```bash
paru -S --needed git base-devel make curl jq \
  dotnet-sdk aspnet-runtime \
  nodejs npm pnpm \
  python python-pip python-uv \
  docker docker-compose
```

If Docker CLI exists but the daemon is unavailable, continue normal scaffolding/build work and fix Docker separately. In WSL2, Docker Desktop integration or a Linux Docker daemon must be reachable for `docker compose up`.

Check tools:

```bash
./scripts/check-tools.sh
```

## Local Setup

```bash
cp .env.example .env
pnpm install
cd workers/ingestion && uv sync
```

## Run With Docker Compose

```bash
docker compose up --build
```

Useful ports:

- Web: <http://localhost:5173>
- API: <http://localhost:5000>
- Swagger: <http://localhost:5000/swagger>
- Health: <http://localhost:5000/health>
- PostgreSQL: `localhost:5432`
- RabbitMQ: `localhost:5672`
- RabbitMQ management: <http://localhost:15672>

If a host port is already in use, override the host binding while preserving container ports:

```bash
POSTGRES_HOST_PORT=55432 docker compose up --build
```

## Run Components Locally

API:

```bash
cd services/api
dotnet run --project src/Dwarsverband.Api/Dwarsverband.Api.csproj
```

Frontend:

```bash
pnpm --filter @dwarsverband/web dev
```

Ingestion worker:

```bash
cd workers/ingestion
uv run dwarsverband-ingestion
uv run dwarsverband-ingestion --once
```

## Tests And Checks

```bash
./scripts/test.sh
```

This runs .NET tests, frontend TypeScript/build checks, Python tests, ruff, and mypy.

## Project Structure

```text
apps/web                 React/Vite frontend
contracts/events         JSON event schemas
docs                     Vision, architecture, domain, eventing, safety, development docs
infra                    Placeholder only
scripts                  Linux development helper scripts
services/api             .NET 10 API solution
workers/ingestion        Python ingestion worker
```

## Next Steps

- Add authentication and role-based access around the existing identity placeholders.
- Add EF migrations once schema iteration slows down.
- Add ingestion-result consumers in the .NET API.
- Add correction/review workflows and legal review queues.
- Add source-specific adapters for lawful public datasets.
