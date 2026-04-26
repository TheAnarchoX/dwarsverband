# ADR 0002: Postgres First, Graph Later

## Status

Accepted.

## Context

The product needs entity and relationship mapping, but the first requirement is reliable source-backed records, review metadata, and maintainable persistence.

## Decision

Use PostgreSQL as the primary system of record. Model graph-like relationships relationally through `PublicInterestEntity`, `EntityRelationship`, `Claim`, `Evidence`, and `SourceReference`.

## Consequences

The initial system remains operationally simple. A Neo4j or search/graph projection can be added later from relational records and events without replacing the primary store.
