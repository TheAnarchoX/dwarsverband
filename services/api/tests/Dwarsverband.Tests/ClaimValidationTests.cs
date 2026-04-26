using Dwarsverband.Application.Models;
using Dwarsverband.Application.Validation;
using Dwarsverband.Domain.Common;

namespace Dwarsverband.Tests;

public sealed class ClaimValidationTests
{
    [Fact]
    public async Task PublicClaimRequiresEvidence()
    {
        var validator = new CreateClaimRequestValidator();
        var request = new CreateClaimRequest(
            SubjectEntityId: null,
            Statement: "A source-backed public claim should include evidence.",
            Interpretation: null,
            Confidence: ConfidenceLevel.Medium,
            Visibility: VisibilityLevel.Public,
            ReviewStatus: ReviewStatus.Draft,
            Evidence: []);

        var result = await validator.ValidateAsync(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(CreateClaimRequest.Evidence));
    }

    [Fact]
    public async Task DraftInternalClaimMayStartWithoutEvidence()
    {
        var validator = new CreateClaimRequestValidator();
        var request = new CreateClaimRequest(
            SubjectEntityId: null,
            Statement: "Draft research notes can be captured before evidence is attached.",
            Interpretation: null,
            Confidence: ConfidenceLevel.Unknown,
            Visibility: VisibilityLevel.Internal,
            ReviewStatus: ReviewStatus.Draft,
            Evidence: []);

        var result = await validator.ValidateAsync(request);

        Assert.True(result.IsValid);
    }
}
