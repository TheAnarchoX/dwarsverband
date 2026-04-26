namespace Dwarsverband.Contracts.Events;

public static class EventTypes
{
    public const string EntityCreated = "dwarsverband.entity.created.v1";
    public const string ClaimSubmitted = "dwarsverband.claim.submitted.v1";
    public const string ClaimVerified = "dwarsverband.claim.verified.v1";
    public const string SourceDiscovered = "dwarsverband.source.discovered.v1";
    public const string IngestionJobRequested = "dwarsverband.ingestion.job.requested.v1";
    public const string IngestionJobCompleted = "dwarsverband.ingestion.job.completed.v1";
    public const string ResearchRequestSubmitted = "dwarsverband.research.request.submitted.v1";
}
