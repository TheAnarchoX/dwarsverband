# ADR 0004: Python Workers For Ingestion

## Status

Accepted.

## Context

Public-source ingestion, document parsing, enrichment, and source-specific collectors benefit from Python's ecosystem.

## Decision

Build ingestion workers as a separate Python project managed with uv. Workers consume RabbitMQ events and publish language-neutral JSON events back.

## Consequences

The .NET API remains focused on product workflows and persistence. Python can evolve source adapters independently while sharing event contracts with the backend.
