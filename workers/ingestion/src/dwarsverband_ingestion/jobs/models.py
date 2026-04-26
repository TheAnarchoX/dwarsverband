from __future__ import annotations

from datetime import UTC, datetime
from uuid import UUID, uuid4

from pydantic import BaseModel, ConfigDict, Field


class EventEnvelope[T](BaseModel):
    id: UUID = Field(default_factory=uuid4)
    type: str
    occurred_at: datetime = Field(default_factory=lambda: datetime.now(UTC), alias="occurredAt")
    correlation_id: str | None = Field(default=None, alias="correlationId")
    causation_id: str | None = Field(default=None, alias="causationId")
    producer: str
    subject: str
    data: T

    model_config = ConfigDict(populate_by_name=True)

    @classmethod
    def create(cls, event_type: str, producer: str, subject: str, data: T) -> EventEnvelope[T]:
        return cls(type=event_type, producer=producer, subject=subject, data=data)


class IngestionJobRequestedV1(BaseModel):
    job_id: UUID = Field(alias="jobId")
    source_type: str = Field(alias="sourceType")
    target: str
    parameters_json: str = Field(alias="parametersJson")
    requested_by: str = Field(alias="requestedBy")

    model_config = ConfigDict(populate_by_name=True)


class IngestionJobCompletedV1(BaseModel):
    job_id: UUID = Field(alias="jobId")
    status: str
    sources_discovered: int = Field(alias="sourcesDiscovered")
    claims_extracted: int = Field(alias="claimsExtracted")
    result_summary: str | None = Field(default=None, alias="resultSummary")

    model_config = ConfigDict(populate_by_name=True)


class SourceDiscoveredV1(BaseModel):
    source_reference_id: UUID = Field(default_factory=uuid4, alias="sourceReferenceId")
    url: str | None
    title: str
    publisher: str
    retrieved_at: datetime = Field(alias="retrievedAt")
    content_hash: str | None = Field(default=None, alias="contentHash")

    model_config = ConfigDict(populate_by_name=True)


class SourceFetchRecord(BaseModel):
    url: str | None = None
    title: str
    publisher: str
    retrieved_at: datetime = Field(default_factory=lambda: datetime.now(UTC))
    published_at: datetime | None = None
    language: str = "nl"
    content_hash: str | None = None
    content: str


class ClaimCandidate(BaseModel):
    statement: str
    evidence_summary: str
    confidence: str = "Low"
    source_url: str | None = None


class ExtractionResult(BaseModel):
    source: SourceFetchRecord
    claim_candidates: list[ClaimCandidate] = Field(default_factory=list)


class JobRunResult(BaseModel):
    job_id: UUID
    status: str
    sources_discovered: list[SourceFetchRecord] = Field(default_factory=list)
    extraction_results: list[ExtractionResult] = Field(default_factory=list)
    result_summary: str | None = None
