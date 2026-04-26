using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Movements;

public sealed class MovementOrganisation : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "NL";
    public string? WebsiteUrl { get; set; }
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
}
