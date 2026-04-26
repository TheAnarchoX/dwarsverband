# ADR 0001: Modular Monolith

## Status

Accepted.

## Context

Dwarsverband needs several domains but will likely be built and maintained by a solo .NET-heavy developer. Premature microservices would add deployment, observability, and coordination cost.

## Decision

Use a pragmatic .NET modular monolith with separate projects for API, Domain, Application, Infrastructure, Contracts, and Tests. Organise endpoints by vertical slices/modules.

## Consequences

The system stays simple to run locally and deploy initially. Domain boundaries remain visible so selected modules can be separated later if there is a concrete reason.
