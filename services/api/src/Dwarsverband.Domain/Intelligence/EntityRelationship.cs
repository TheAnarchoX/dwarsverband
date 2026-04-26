using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Intelligence;

public sealed class EntityRelationship : Entity
{
    public Guid SourceEntityId { get; set; }
    public PublicInterestEntity? SourceEntity { get; set; }
    public Guid TargetEntityId { get; set; }
    public PublicInterestEntity? TargetEntity { get; set; }
    public RelationshipType RelationshipType { get; set; } = RelationshipType.RelatedTo;
    public string Summary { get; set; } = string.Empty;
    public ConfidenceLevel Confidence { get; set; } = ConfidenceLevel.Unknown;
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
    public Guid? SourceReferenceId { get; set; }
    public SourceReference? SourceReference { get; set; }
}
