using Dwarsverband.Domain.Common;

namespace Dwarsverband.Application.Models;

public sealed record MovementResponse(
    Guid Id,
    string Name,
    string Summary,
    string Kind,
    string? WebsiteUrl,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record CampaignResponse(
    Guid Id,
    string Name,
    string Summary,
    string Demand,
    string Status,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    int TimelineCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record ResourceResponse(
    Guid Id,
    string Title,
    string Summary,
    string ResourceType,
    string Language,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    int VersionCount,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record EntityResponse(
    Guid Id,
    string Name,
    EntityType EntityType,
    string Jurisdiction,
    string Description,
    string? PublicRole,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record RelationshipResponse(
    Guid Id,
    Guid SourceEntityId,
    Guid TargetEntityId,
    string TargetEntityName,
    RelationshipType RelationshipType,
    string Summary,
    ConfidenceLevel Confidence,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    DateTimeOffset CreatedAt);

public sealed record ClaimResponse(
    Guid Id,
    Guid? SubjectEntityId,
    string? SubjectEntityName,
    string Statement,
    string? Interpretation,
    ConfidenceLevel Confidence,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    int EvidenceCount,
    string? CorrectionNotes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record ResearchRequestResponse(
    Guid Id,
    string Title,
    string Question,
    string Context,
    string RequestedBy,
    ResearchRequestStatus Status,
    VisibilityLevel Visibility,
    ReviewStatus ReviewStatus,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record IngestionJobResponse(
    Guid Id,
    string SourceType,
    string Target,
    string ParametersJson,
    string RequestedBy,
    IngestionJobStatus Status,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    string? ResultSummary,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
