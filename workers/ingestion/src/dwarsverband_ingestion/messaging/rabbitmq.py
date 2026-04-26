from __future__ import annotations

import json
from collections.abc import Awaitable, Callable
from typing import Any

import aio_pika
from aio_pika import ExchangeType, Message

from dwarsverband_ingestion.jobs.models import EventEnvelope, IngestionJobRequestedV1
from dwarsverband_ingestion.settings import Settings

INGESTION_JOB_REQUESTED = "dwarsverband.ingestion.job.requested.v1"


class RabbitMqClient:
    def __init__(self, settings: Settings) -> None:
        self.settings = settings
        self._connection: aio_pika.abc.AbstractRobustConnection | None = None
        self._channel: aio_pika.abc.AbstractChannel | None = None
        self._exchange: aio_pika.abc.AbstractExchange | None = None

    async def connect(self) -> None:
        connection = await aio_pika.connect_robust(self.settings.rabbitmq_url)
        self._connection = connection
        self._channel = await connection.channel()
        self._exchange = await self._channel.declare_exchange(
            self.settings.rabbitmq_exchange,
            ExchangeType.TOPIC,
            durable=True,
        )

    async def close(self) -> None:
        if self._connection:
            await self._connection.close()

    async def publish(self, envelope: EventEnvelope[Any]) -> None:
        exchange = self._require_exchange()
        payload = envelope.model_dump_json(by_alias=True).encode("utf-8")
        await exchange.publish(
            Message(
                body=payload,
                content_type="application/json",
                message_id=str(envelope.id),
                type=envelope.type,
            ),
            routing_key=envelope.type,
        )

    async def consume_job_requests(
        self,
        handler: Callable[[EventEnvelope[IngestionJobRequestedV1]], Awaitable[None]],
    ) -> None:
        channel = self._require_channel()
        exchange = self._require_exchange()
        queue = await channel.declare_queue(self.settings.ingestion_queue, durable=True)
        await queue.bind(exchange, routing_key=INGESTION_JOB_REQUESTED)

        async with queue.iterator() as queue_iter:
            async for message in queue_iter:
                async with message.process():
                    body = json.loads(message.body.decode("utf-8"))
                    envelope = EventEnvelope[IngestionJobRequestedV1].model_validate(body)
                    await handler(envelope)

    def _require_channel(self) -> aio_pika.abc.AbstractChannel:
        if self._channel is None:
            raise RuntimeError("RabbitMQ channel is not connected")
        return self._channel

    def _require_exchange(self) -> aio_pika.abc.AbstractExchange:
        if self._exchange is None:
            raise RuntimeError("RabbitMQ exchange is not connected")
        return self._exchange
