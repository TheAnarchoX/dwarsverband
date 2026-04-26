using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.Intelligence;

public sealed class Evidence : Entity
{
    public Guid ClaimId { get; set; }
    public Claim? Claim { get; set; }
    public Guid SourceReferenceId { get; set; }
    public SourceReference? SourceReference { get; set; }
    public string QuoteOrSummary { get; set; } = string.Empty;
    public string? Locator { get; set; }
    public bool SupportsClaim { get; set; } = true;
}
