# Dwarsverband Ingestion Worker

Python workers consume `dwarsverband.ingestion.job.requested.v1` events, fetch public sources politely, extract source metadata and candidate claims, and publish completion/discovery events.

This scaffold deliberately avoids aggressive crawling. New adapters should document source terms, robots handling, rate limits, reproducible fetch metadata, and public-interest justification.

## Local commands

```bash
uv sync
uv run dwarsverband-ingestion --once
uv run pytest tests
uv run ruff check .
uv run mypy
```

The long-running worker expects RabbitMQ on `RABBITMQ_HOST` and publishes to the topic exchange `dwarsverband.events`.
