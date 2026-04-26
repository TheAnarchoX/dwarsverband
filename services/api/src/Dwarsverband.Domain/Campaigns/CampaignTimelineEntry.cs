using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Campaigns;

public sealed class CampaignTimelineEntry : Entity
{
    public Guid CampaignId { get; set; }
    public Campaign? Campaign { get; set; }
    public DateOnly OccurredOn { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
