using Dwarsverband.Domain.Common;

namespace Dwarsverband.Domain.IdentityAndAccess;

public sealed class UserProfile : Entity
{
    public string DisplayName { get; set; } = string.Empty;
    public string? OrganisationName { get; set; }
    public AccessRole Role { get; set; } = AccessRole.Reader;
    public TrustLevel TrustLevel { get; set; } = TrustLevel.New;
}
