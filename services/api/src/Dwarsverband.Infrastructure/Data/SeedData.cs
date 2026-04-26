using Dwarsverband.Domain.Campaigns;
using Dwarsverband.Domain.Common;
using Dwarsverband.Domain.Ingestion;
using Dwarsverband.Domain.Intelligence;
using Dwarsverband.Domain.Movements;
using Dwarsverband.Domain.ResearchDesk;
using Dwarsverband.Domain.Resources;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Infrastructure.Data;

internal static class SeedData
{
    private static readonly DateTimeOffset SeededAt = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static void Apply(ModelBuilder modelBuilder)
    {
        var movementId = Guid.Parse("9b33e6d3-7428-45f2-912d-20fd7ea3d7b8");
        var campaignId = Guid.Parse("f15f5f77-7e8e-41a3-a0a2-497ec8e0be57");
        var timelineId = Guid.Parse("1d1cb5ee-f4ea-4f4e-b388-3ca48b81c46c");
        var resourceId = Guid.Parse("b9798ac8-4025-4f8f-8db4-5046df7c0a68");
        var resourceVersionId = Guid.Parse("6e60dbb7-b443-4cc8-9371-574662a5906d");
        var entityId = Guid.Parse("f6c2e921-8376-4741-9fb6-c32627eadcb3");
        var sourceId = Guid.Parse("ca295bc6-7558-4fd5-93cf-d62e5c7e8f7e");
        var claimId = Guid.Parse("0f0090de-2341-4eab-8d7e-9afaa66bd081");
        var evidenceId = Guid.Parse("0fda6121-f524-4726-b128-4629ad44eae6");
        var researchId = Guid.Parse("49eab254-a258-43d3-a3d6-3b6af6a8a0d9");
        var ingestionJobId = Guid.Parse("af08c896-4599-422f-9e57-4d33abf80808");

        modelBuilder.Entity<MovementOrganisation>().HasData(new MovementOrganisation
        {
            Id = movementId,
            Name = "Fictional Climate Workshop Collective",
            Summary = "Development seed organisation for training, facilitation, and campaign memory examples.",
            Kind = "Training collective",
            WebsiteUrl = "https://example.test/climate-workshops",
            Visibility = VisibilityLevel.Internal,
            ReviewStatus = ReviewStatus.Draft,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<Campaign>().HasData(new Campaign
        {
            Id = campaignId,
            Name = "Neighbourhood Air Quality Dossier",
            Summary = "Fictional development campaign dossier about public air-quality reporting and reusable research practices.",
            Demand = "Publish accessible public measurements and decision timelines.",
            Status = "Learning archive",
            Visibility = VisibilityLevel.Internal,
            ReviewStatus = ReviewStatus.Draft,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<CampaignTimelineEntry>().HasData(new CampaignTimelineEntry
        {
            Id = timelineId,
            CampaignId = campaignId,
            OccurredOn = new DateOnly(2026, 1, 15),
            Title = "Seed timeline entry",
            Description = "Fictional note showing how campaign memory can preserve a milestone without naming real parties.",
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<Resource>().HasData(new Resource
        {
            Id = resourceId,
            Title = "Woo Request Checklist",
            Summary = "Generic development resource for preparing a lawful public-records request.",
            ResourceType = "Template",
            Language = "nl",
            Visibility = VisibilityLevel.Internal,
            ReviewStatus = ReviewStatus.Draft,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<ResourceVersion>().HasData(new ResourceVersion
        {
            Id = resourceVersionId,
            ResourceId = resourceId,
            VersionLabel = "v0.1",
            ContentMarkdown = "Development seed template. Replace with legally reviewed content before publication.",
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<PublicInterestEntity>().HasData(new PublicInterestEntity
        {
            Id = entityId,
            Name = "Generic Public Institution Example",
            EntityType = EntityType.PublicBody,
            Jurisdiction = "NL",
            Description = "Fictional public-interest entity used only for local development.",
            Visibility = VisibilityLevel.Internal,
            ReviewStatus = ReviewStatus.Draft,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<SourceReference>().HasData(new SourceReference
        {
            Id = sourceId,
            Url = "https://example.test/public-document",
            Title = "Example public document",
            Publisher = "Example Publisher",
            RetrievedAt = SeededAt,
            Language = "nl",
            ContentHash = "sha256-placeholder",
            Notes = "Fictional seed source; do not treat as evidence about real entities.",
            Visibility = VisibilityLevel.Internal,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<Claim>().HasData(new Claim
        {
            Id = claimId,
            SubjectEntityId = entityId,
            Statement = "This fictional institution appears in a development-only example document.",
            Interpretation = "Seed data demonstrates facts and interpretation being stored separately.",
            Confidence = ConfidenceLevel.Low,
            Visibility = VisibilityLevel.Internal,
            ReviewStatus = ReviewStatus.Draft,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<Evidence>().HasData(new Evidence
        {
            Id = evidenceId,
            ClaimId = claimId,
            SourceReferenceId = sourceId,
            QuoteOrSummary = "Example evidence summary for local development only.",
            Locator = "seed:1",
            SupportsClaim = true,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<ResearchRequest>().HasData(new ResearchRequest
        {
            Id = researchId,
            Title = "Map public consultation documents",
            Question = "Which public consultation documents are relevant to the fictional air-quality dossier?",
            Context = "Development seed request for the research desk workflow.",
            RequestedBy = "seed",
            Status = ResearchRequestStatus.Submitted,
            Visibility = VisibilityLevel.Internal,
            ReviewStatus = ReviewStatus.Draft,
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });

        modelBuilder.Entity<IngestionJob>().HasData(new IngestionJob
        {
            Id = ingestionJobId,
            SourceType = "static-seed",
            Target = "development-seed",
            ParametersJson = "{}",
            RequestedBy = "seed",
            Status = IngestionJobStatus.Completed,
            CompletedAt = SeededAt,
            ResultSummary = "Development seed job.",
            CreatedAt = SeededAt,
            UpdatedAt = SeededAt,
            Version = 1
        });
    }
}
