using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Intelligence;

public sealed class Claim : Entity
{
    public Guid? SubjectEntityId { get; set; }
    public PublicInterestEntity? SubjectEntity { get; set; }
    public string Statement { get; set; } = string.Empty;
    public string? Interpretation { get; set; }
    public ConfidenceLevel Confidence { get; set; } = ConfidenceLevel.Unknown;
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
    public string? CorrectionNotes { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public List<Evidence> Evidence { get; set; } = [];
}
