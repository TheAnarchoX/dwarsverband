from datetime import UTC, datetime

from dwarsverband_ingestion.jobs.models import SourceFetchRecord
from dwarsverband_ingestion.sources.base import SourceAdapter


class StaticSeedSource(SourceAdapter):
    name = "static-seed"

    async def fetch(self) -> list[SourceFetchRecord]:
        return [
            SourceFetchRecord(
                title="Fictional public consultation index",
                publisher="Dwarsverband development seed",
                retrieved_at=datetime.now(UTC),
                language="nl",
                content_hash="sha256-static-seed-placeholder",
                content=(
                    "This development-only seed record describes a fictional public consultation index. "
                    "It is not evidence about a real person or organisation."
                ),
            )
        ]
