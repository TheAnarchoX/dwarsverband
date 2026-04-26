using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Intelligence;

public sealed class PublicInterestEntity : Entity
{
    public string Name { get; set; } = string.Empty;
    public EntityType EntityType { get; set; } = EntityType.Other;
    public string Jurisdiction { get; set; } = "NL";
    public string Description { get; set; } = string.Empty;
    public string? PublicRole { get; set; }
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
    public List<EntityRelationship> OutgoingRelationships { get; set; } = [];
    public List<EntityRelationship> IncomingRelationships { get; set; } = [];
    public List<Claim> Claims { get; set; } = [];
}
