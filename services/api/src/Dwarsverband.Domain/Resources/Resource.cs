using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Resources;

public sealed class Resource : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string Language { get; set; } = "nl";
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
    public List<ResourceVersion> Versions { get; set; } = [];
}
