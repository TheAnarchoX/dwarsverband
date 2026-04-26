from dwarsverband_ingestion.extraction.basic_extractor import BasicExtractor
from dwarsverband_ingestion.jobs.models import IngestionJobRequestedV1, JobRunResult
from dwarsverband_ingestion.settings import Settings
from dwarsverband_ingestion.sources.base import SourceAdapter
from dwarsverband_ingestion.sources.static_seed import StaticSeedSource
from dwarsverband_ingestion.sources.url_fetch import UrlFetchSource


class IngestionRunner:
    def __init__(self, settings: Settings, extractor: BasicExtractor | None = None) -> None:
        self.settings = settings
        self.extractor = extractor or BasicExtractor()

    async def run(self, job: IngestionJobRequestedV1) -> JobRunResult:
        adapter = self._adapter_for(job)
        sources = await adapter.fetch()
        extraction_results = [self.extractor.extract(source) for source in sources]
        claim_count = sum(len(result.claim_candidates) for result in extraction_results)

        return JobRunResult(
            job_id=job.job_id,
            status="Completed",
            sources_discovered=sources,
            extraction_results=extraction_results,
            result_summary=(
                f"{adapter.name}: {len(sources)} sources discovered, "
                f"{claim_count} claim candidates extracted."
            ),
        )

    def _adapter_for(self, job: IngestionJobRequestedV1) -> SourceAdapter:
        if job.source_type == "static-seed":
            return StaticSeedSource()

        if job.source_type == "url-fetch" or job.target.startswith(("http://", "https://")):
            return UrlFetchSource(job.target, self.settings.min_request_interval_seconds)

        raise ValueError(f"Unsupported source type: {job.source_type}")
