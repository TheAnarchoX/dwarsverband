using Dwarsverband.Domain.Common;

namespace Dwarsverband.Application.Models;

public sealed record CreateMovementRequest(
    string? Name,
    string? Summary,
    string? Kind,
    string? WebsiteUrl,
    VisibilityLevel Visibility = VisibilityLevel.Internal);

public sealed record CreateCampaignRequest(
    string? Name,
    string? Summary,
    string? Demand,
    string Status = "Draft",
    VisibilityLevel Visibility = VisibilityLevel.Internal);

public sealed record CreateResourceRequest(
    string? Title,
    string? Summary,
    string? ResourceType,
    string Language = "nl",
    VisibilityLevel Visibility = VisibilityLevel.Internal);

public sealed record CreateEntityRequest(
    string? Name,
    EntityType EntityType,
    string Jurisdiction = "NL",
    string? Description = null,
    string? PublicRole = null,
    VisibilityLevel Visibility = VisibilityLevel.Internal);

public sealed record CreateSourceReferenceRequest(
    string? Url,
    string? Title,
    string? Publisher,
    DateTimeOffset? PublishedAt = null,
    string Language = "nl",
    string? ContentHash = null,
    string? Notes = null);

public sealed record CreateRelationshipRequest(
    Guid TargetEntityId,
    RelationshipType RelationshipType,
    string? Summary,
    ConfidenceLevel Confidence = ConfidenceLevel.Unknown,
    VisibilityLevel Visibility = VisibilityLevel.Internal,
    CreateSourceReferenceRequest? Source = null);

public sealed record CreateEvidenceRequest(
    string? QuoteOrSummary,
    string? Locator,
    bool SupportsClaim,
    CreateSourceReferenceRequest? Source);

public sealed record CreateClaimRequest(
    Guid? SubjectEntityId,
    string? Statement,
    string? Interpretation,
    ConfidenceLevel Confidence = ConfidenceLevel.Unknown,
    VisibilityLevel Visibility = VisibilityLevel.Internal,
    ReviewStatus ReviewStatus = ReviewStatus.Draft,
    IReadOnlyList<CreateEvidenceRequest>? Evidence = null);

public sealed record CreateResearchRequest(
    string? Title,
    string? Question,
    string? Context,
    string? RequestedBy,
    VisibilityLevel Visibility = VisibilityLevel.Internal);

public sealed record CreateIngestionJobRequest(
    string? SourceType,
    string? Target,
    string? ParametersJson,
    string? RequestedBy);
