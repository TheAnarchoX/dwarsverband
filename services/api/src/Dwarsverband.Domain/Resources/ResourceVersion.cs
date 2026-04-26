using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Resources;

public sealed class ResourceVersion : Entity
{
    public Guid ResourceId { get; set; }
    public Resource? Resource { get; set; }
    public string VersionLabel { get; set; } = "v1";
    public string ContentMarkdown { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
}
