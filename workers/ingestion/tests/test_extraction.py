from datetime import UTC, datetime

from dwarsverband_ingestion.extraction.basic_extractor import BasicExtractor
from dwarsverband_ingestion.jobs.models import SourceFetchRecord
from dwarsverband_ingestion.normalisation.entities import stable_entity_key


def test_basic_extractor_returns_claim_candidate() -> None:
    source = SourceFetchRecord(
        title="Seed source",
        publisher="Seed publisher",
        retrieved_at=datetime.now(UTC),
        content="A short public-source record for development testing.",
    )

    result = BasicExtractor().extract(source)

    assert len(result.claim_candidates) == 1
    assert result.claim_candidates[0].confidence == "Low"


def test_stable_entity_key_normalises_spacing_and_case() -> None:
    assert stable_entity_key("  Generic   Public Institution  ") == "generic-public-institution"
