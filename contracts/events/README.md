# Event Contracts

Dwarsverband events use a small CloudEvents-inspired JSON envelope that can be produced by .NET and Python without framework-specific dependencies.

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

The local RabbitMQ topic exchange is `dwarsverband.events`. The routing key is the event `type`.
