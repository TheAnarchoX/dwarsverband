from dwarsverband_ingestion.jobs.models import ClaimCandidate, ExtractionResult, SourceFetchRecord


class BasicExtractor:
    def extract(self, source: SourceFetchRecord) -> ExtractionResult:
        text = " ".join(source.content.split())
        candidates: list[ClaimCandidate] = []

        if text:
            candidates.append(
                ClaimCandidate(
                    statement=text[:280],
                    evidence_summary=f"Extracted from source titled '{source.title}'.",
                    confidence="Low",
                    source_url=str(source.url) if source.url else None,
                )
            )

        return ExtractionResult(source=source, claim_candidates=candidates)
