# Ingestion

The ingestion worker is a polite public-source automation foundation. It consumes ingestion job requests from RabbitMQ, fetches sources, extracts metadata and candidate claims, and publishes source discovery and job completion events.

## Principles

- No illegal scraping or aggressive crawling.
- Add robots.txt and source terms checks before broader crawling.
- Keep source adapters small and source-specific.
- Store reproducible fetch metadata: URL, retrieved time, publisher, title, language, and content hash.
- Treat extracted claims as candidates requiring human review.

## Current Adapters

- `StaticSeedSource`: local fictional development seed data.
- `UrlFetchSource`: fetches one URL with metadata extraction, rate-limit placeholder, retry policy, and robots-aware placeholder.

## Adding A Source Adapter

1. Implement `SourceAdapter` in `sources/`.
2. Document allowed source scope and rate limits.
3. Return `SourceFetchRecord` values with metadata.
4. Add tests for parsing and metadata behaviour.
5. Wire the adapter in `IngestionRunner._adapter_for`.
