using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Ingestion;

public sealed class IngestionJob : Entity
{
    public string SourceType { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string ParametersJson { get; set; } = "{}";
    public string RequestedBy { get; set; } = string.Empty;
    public IngestionJobStatus Status { get; set; } = IngestionJobStatus.Requested;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? ResultSummary { get; set; }
}
