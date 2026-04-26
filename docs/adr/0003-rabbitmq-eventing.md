# ADR 0003: RabbitMQ Eventing

## Status

Accepted.

## Context

The API and Python ingestion worker need clean integration without direct coupling. Events should be readable by .NET and Python.

## Decision

Use RabbitMQ from day one with a topic exchange named `dwarsverband.events`. Use a small CloudEvents-inspired JSON envelope and schemas under `contracts/events`.

## Consequences

The API can publish ingestion jobs and domain events immediately. Retry, dead-lettering, idempotent consumers, and outbox persistence remain planned follow-up work.
