# Eventing

RabbitMQ is the local event backbone.

## Exchange

- Exchange: `dwarsverband.events`
- Type: topic
- Routing key: event `type`

## Queues

- `dwarsverband.ingestion.jobs`: bound to `dwarsverband.ingestion.job.requested.v1`

Retry and dead-letter queues are placeholders for the next iteration. Production event handling should add retry counts, poison-message handling, and idempotent consumers.

## Envelope

```json
{
  "id": "uuid",
  "type": "dwarsverband.claim.submitted.v1",
  "occurredAt": "ISO-8601 datetime",
  "correlationId": "uuid or string",
  "causationId": "uuid or string",
  "producer": "service name",
  "subject": "resource/entity id",
  "data": {}
}
```

## Initial Events

- `dwarsverband.entity.created.v1`
- `dwarsverband.claim.submitted.v1`
- `dwarsverband.claim.verified.v1`
- `dwarsverband.source.discovered.v1`
- `dwarsverband.ingestion.job.requested.v1`
- `dwarsverband.ingestion.job.completed.v1`
- `dwarsverband.research.request.submitted.v1`

Schemas live in `contracts/events`.
