using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Campaigns;

public sealed class Campaign : Entity
{
    public string Name { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string Demand { get; set; } = string.Empty;
    public string Status { get; set; } = "Draft";
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
    public List<CampaignTimelineEntry> TimelineEntries { get; set; } = [];
}
