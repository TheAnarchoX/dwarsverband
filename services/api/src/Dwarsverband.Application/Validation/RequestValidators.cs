using Dwarsverband.Application.Models;
using Dwarsverband.Domain.Common;
using FluentValidation;

namespace Dwarsverband.Application.Validation;

public sealed class CreateMovementRequestValidator : AbstractValidator<CreateMovementRequest>
{
    public CreateMovementRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(2_000);
        RuleFor(x => x.Kind).NotEmpty().MaximumLength(120);
        RuleFor(x => x.WebsiteUrl).MaximumLength(1_000).Must(BeAUrlWhenPresent).WithMessage("WebsiteUrl must be an absolute URL.");
    }

    private static bool BeAUrlWhenPresent(string? url) => string.IsNullOrWhiteSpace(url) || Uri.TryCreate(url, UriKind.Absolute, out _);
}

public sealed class CreateCampaignRequestValidator : AbstractValidator<CreateCampaignRequest>
{
    public CreateCampaignRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(2_000);
        RuleFor(x => x.Demand).MaximumLength(2_000);
        RuleFor(x => x.Status).NotEmpty().MaximumLength(80);
    }
}

public sealed class CreateResourceRequestValidator : AbstractValidator<CreateResourceRequest>
{
    public CreateResourceRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(2_000);
        RuleFor(x => x.ResourceType).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Language).NotEmpty().MaximumLength(16);
    }
}

public sealed class CreateEntityRequestValidator : AbstractValidator<CreateEntityRequest>
{
    public CreateEntityRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Jurisdiction).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Description).MaximumLength(2_000);
        RuleFor(x => x.PublicRole).MaximumLength(240);
    }
}

public sealed class CreateRelationshipRequestValidator : AbstractValidator<CreateRelationshipRequest>
{
    public CreateRelationshipRequestValidator()
    {
        RuleFor(x => x.TargetEntityId).NotEmpty();
        RuleFor(x => x.Summary).NotEmpty().MaximumLength(2_000);
        When(x => x.Visibility is VisibilityLevel.Public or VisibilityLevel.LegallyReviewed, () =>
        {
            RuleFor(x => x.Source).NotNull().WithMessage("Public or legally reviewed relationships should include a source.");
        });
        When(x => x.Source is not null, () =>
        {
            RuleFor(x => x.Source!).SetValidator(new CreateSourceReferenceRequestValidator());
        });
    }
}

public sealed class CreateClaimRequestValidator : AbstractValidator<CreateClaimRequest>
{
    public CreateClaimRequestValidator()
    {
        RuleFor(x => x.Statement).NotEmpty().MaximumLength(4_000);
        RuleFor(x => x.Interpretation).MaximumLength(4_000);
        RuleForEach(x => x.Evidence).SetValidator(new CreateEvidenceRequestValidator());
        When(x => x.Visibility == VisibilityLevel.Public || x.ReviewStatus == ReviewStatus.Verified, () =>
        {
            RuleFor(x => x.Evidence)
                .NotEmpty()
                .WithMessage("Public or verified claims require at least one source-backed evidence record.");
        });
    }
}

public sealed class CreateEvidenceRequestValidator : AbstractValidator<CreateEvidenceRequest>
{
    public CreateEvidenceRequestValidator()
    {
        RuleFor(x => x.QuoteOrSummary).NotEmpty().MaximumLength(4_000);
        RuleFor(x => x.Locator).MaximumLength(500);
        RuleFor(x => x.Source).NotNull();
        When(x => x.Source is not null, () =>
        {
            RuleFor(x => x.Source!).SetValidator(new CreateSourceReferenceRequestValidator());
        });
    }
}

public sealed class CreateSourceReferenceRequestValidator : AbstractValidator<CreateSourceReferenceRequest>
{
    public CreateSourceReferenceRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Publisher).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Url).MaximumLength(1_000).Must(BeAUrlWhenPresent).WithMessage("Url must be an absolute URL.");
        RuleFor(x => x.Language).NotEmpty().MaximumLength(16);
        RuleFor(x => x.ContentHash).MaximumLength(256);
        RuleFor(x => x.Notes).MaximumLength(2_000);
    }

    private static bool BeAUrlWhenPresent(string? url) => string.IsNullOrWhiteSpace(url) || Uri.TryCreate(url, UriKind.Absolute, out _);
}

public sealed class CreateResearchRequestValidator : AbstractValidator<CreateResearchRequest>
{
    public CreateResearchRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(240);
        RuleFor(x => x.Question).NotEmpty().MaximumLength(4_000);
        RuleFor(x => x.Context).MaximumLength(4_000);
        RuleFor(x => x.RequestedBy).NotEmpty().MaximumLength(160);
    }
}

public sealed class CreateIngestionJobRequestValidator : AbstractValidator<CreateIngestionJobRequest>
{
    public CreateIngestionJobRequestValidator()
    {
        RuleFor(x => x.SourceType).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Target).NotEmpty().MaximumLength(1_000);
        RuleFor(x => x.ParametersJson).NotEmpty().MaximumLength(8_000);
        RuleFor(x => x.RequestedBy).NotEmpty().MaximumLength(160);
    }
}
