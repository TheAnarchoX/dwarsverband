using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Intelligence;

public sealed class SourceReference : Entity
{
    public string? Url { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public DateTimeOffset RetrievedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PublishedAt { get; set; }
    public string Language { get; set; } = "nl";
    public string? ContentHash { get; set; }
    public string? Notes { get; set; }
    public VisibilityLevel Visibility { get; set; } = VisibilityLevel.Internal;
}
