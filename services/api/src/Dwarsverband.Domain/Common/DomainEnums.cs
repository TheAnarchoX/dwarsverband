namespace Dwarsverband.Domain.Common;

public enum ReviewStatus
{
    Draft,
    Unverified,
    InReview,
    Verified,
    Disputed,
    Outdated,
    Retracted
}

public enum VisibilityLevel
{
    Public,
    Internal,
    Sensitive,
    Disputed,
    Outdated,
    LegallyReviewed
}

public enum ConfidenceLevel
{
    Unknown,
    Low,
    Medium,
    High
}

public enum EntityType
{
    Organisation,
    Company,
    PublicBody,
    Institution,
    LobbyGroup,
    PersonPublicRole,
    Campaign,
    Contract,
    Other
}

public enum RelationshipType
{
    MemberOf,
    PartnerOf,
    Funds,
    ContractsWith,
    Employs,
    Represents,
    Lobbies,
    Owns,
    SubsidiaryOf,
    Opposes,
    Supports,
    RelatedTo
}

public enum ResearchRequestStatus
{
    Submitted,
    Triaged,
    InProgress,
    Blocked,
    ReadyForReview,
    Published,
    Closed
}

public enum IngestionJobStatus
{
    Requested,
    Running,
    Completed,
    Failed,
    Cancelled
}

public enum AccessRole
{
    Reader,
    Contributor,
    Researcher,
    Reviewer,
    LegalReviewer,
    Administrator
}

public enum TrustLevel
{
    New,
    KnownContributor,
    TrustedResearcher,
    Steward
}
