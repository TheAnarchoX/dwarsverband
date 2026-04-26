using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.ResearchDesk;

public sealed class ResearchRequest : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Question { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty;
    public string RequestedBy { get; set; } = string.Empty;
    public ResearchRequestStatus Status { get; set; } = ResearchRequestStatus.Submitted;
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
    public ReviewStatus ReviewStatus { get; set; } = ReviewStatus.Draft;
}
