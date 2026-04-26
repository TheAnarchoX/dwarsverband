namespace Dwarsverband.Contracts.Events;

public sealed record EntityCreatedV1(
    Guid EntityId,
    string Name,
    string EntityType,
    string ReviewStatus,
    string Visibility);

public sealed record ClaimSubmittedV1(
    Guid ClaimId,
    Guid? SubjectEntityId,
    string Statement,
    string ReviewStatus,
    string Visibility,
    int EvidenceCount);

public sealed record ClaimVerifiedV1(
    Guid ClaimId,
    Guid? SubjectEntityId,
    DateTimeOffset ReviewedAt,
    int EvidenceCount);

public sealed record SourceDiscoveredV1(
    Guid SourceReferenceId,
    string? Url,
    string Title,
    string Publisher,
    DateTimeOffset RetrievedAt,
    string? ContentHash);

public sealed record IngestionJobRequestedV1(
    Guid JobId,
    string SourceType,
    string Target,
    string ParametersJson,
    string RequestedBy);

public sealed record IngestionJobCompletedV1(
    Guid JobId,
    string Status,
    int SourcesDiscovered,
    int ClaimsExtracted,
    string? ResultSummary);

public sealed record ResearchRequestSubmittedV1(
    Guid RequestId,
    string Title,
    string Question,
    string RequestedBy,
    string Visibility);
