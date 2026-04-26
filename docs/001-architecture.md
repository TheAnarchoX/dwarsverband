# Architecture

Dwarsverband is a pragmatic modular monolith with a separate frontend and ingestion worker.

## API

The .NET 10 API is an ASP.NET Core Web API using minimal endpoint groups by domain: Movements, Campaigns, Resources, Intelligence, ResearchDesk, Ingestion, and IdentityAndAccess placeholders. Domain classes live separately from infrastructure and API endpoint wiring.

## Frontend

The web app uses React, TypeScript, Vite, Tailwind CSS, shadcn/ui-style components, React Router, TanStack Query, and Zod. External integrations route through the API, not directly from the browser.

## Worker

Python ingestion workers handle public-source fetching, parsing, extraction, and enrichment. They communicate through RabbitMQ events and do not write directly to the frontend.

## Data

PostgreSQL is the primary store. Entity relationships are represented relationally first through typed relationship records, source references, evidence, and claims. This keeps the system simple while preserving a future graph projection path.

## Eventing

RabbitMQ is included from day one as the integration layer between API and workers. Event contracts are language-neutral JSON schemas under `contracts/events`.

## Local Environment

Docker Compose runs Postgres, RabbitMQ, API, web, and ingestion worker. Infrastructure-as-code is intentionally not implemented yet.
