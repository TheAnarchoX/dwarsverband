from __future__ import annotations

import argparse
import asyncio
import json
from typing import Any
from uuid import uuid4

from dwarsverband_ingestion.jobs.models import (
    EventEnvelope,
    IngestionJobCompletedV1,
    IngestionJobRequestedV1,
    SourceDiscoveredV1,
)
from dwarsverband_ingestion.jobs.runner import IngestionRunner
from dwarsverband_ingestion.messaging.rabbitmq import INGESTION_JOB_REQUESTED, RabbitMqClient
from dwarsverband_ingestion.settings import Settings

INGESTION_JOB_COMPLETED = "dwarsverband.ingestion.job.completed.v1"
SOURCE_DISCOVERED = "dwarsverband.source.discovered.v1"


async def run_once(settings: Settings) -> dict[str, Any]:
    runner = IngestionRunner(settings)
    job = IngestionJobRequestedV1(
        jobId=uuid4(),
        sourceType="static-seed",
        target="development-seed",
        parametersJson="{}",
        requestedBy="local",
    )
    result = await runner.run(job)
    return result.model_dump(mode="json")


async def run_worker(settings: Settings) -> None:
    client = RabbitMqClient(settings)
    runner = IngestionRunner(settings)
    await client.connect()

    async def handle(envelope: EventEnvelope[IngestionJobRequestedV1]) -> None:
        result = await runner.run(envelope.data)

        for source in result.sources_discovered:
            await client.publish(
                EventEnvelope.create(
                    SOURCE_DISCOVERED,
                    settings.producer_name,
                    str(result.job_id),
                    SourceDiscoveredV1(
                        url=str(source.url) if source.url else None,
                        title=source.title,
                        publisher=source.publisher,
                        retrievedAt=source.retrieved_at,
                        contentHash=source.content_hash,
                    ),
                )
            )

        claims_extracted = sum(len(item.claim_candidates) for item in result.extraction_results)
        await client.publish(
            EventEnvelope.create(
                INGESTION_JOB_COMPLETED,
                settings.producer_name,
                str(result.job_id),
                IngestionJobCompletedV1(
                    jobId=result.job_id,
                    status=result.status,
                    sourcesDiscovered=len(result.sources_discovered),
                    claimsExtracted=claims_extracted,
                    resultSummary=result.result_summary,
                ),
            )
        )

    await client.consume_job_requests(handle)


def cli() -> None:
    parser = argparse.ArgumentParser(description="Dwarsverband ingestion worker")
    parser.add_argument(
        "--once",
        action="store_true",
        help="Run a static-seed job and print the result without RabbitMQ.",
    )
    args = parser.parse_args()
    settings = Settings()  # type: ignore[call-arg]

    if args.once:
        result = asyncio.run(run_once(settings))
        print(json.dumps(result, indent=2))
        return

    print(f"Consuming {INGESTION_JOB_REQUESTED} from RabbitMQ at {settings.rabbitmq_host}:{settings.rabbitmq_port}")
    asyncio.run(run_worker(settings))


if __name__ == "__main__":
    cli()
