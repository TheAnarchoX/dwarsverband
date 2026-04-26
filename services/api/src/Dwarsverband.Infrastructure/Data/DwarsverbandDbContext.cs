using Dwarsverband.Domain.Campaigns;
using Dwarsverband.Domain.Common;
using Dwarsverband.Domain.Ingestion;
using Dwarsverband.Domain.Intelligence;
using Dwarsverband.Domain.Movements;
using Dwarsverband.Domain.ResearchDesk;
using Dwarsverband.Domain.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dwarsverband.Infrastructure.Data;

public sealed class DwarsverbandDbContext(DbContextOptions<DwarsverbandDbContext> options) : DbContext(options)
{
    public DbSet<MovementOrganisation> MovementOrganisations => Set<MovementOrganisation>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<CampaignTimelineEntry> CampaignTimelineEntries => Set<CampaignTimelineEntry>();
    public DbSet<Resource> Resources => Set<Resource>();
    public DbSet<ResourceVersion> ResourceVersions => Set<ResourceVersion>();
    public DbSet<PublicInterestEntity> PublicInterestEntities => Set<PublicInterestEntity>();
    public DbSet<EntityRelationship> EntityRelationships => Set<EntityRelationship>();
    public DbSet<Claim> Claims => Set<Claim>();
    public DbSet<Evidence> Evidence => Set<Evidence>();
    public DbSet<SourceReference> SourceReferences => Set<SourceReference>();
    public DbSet<ResearchRequest> ResearchRequests => Set<ResearchRequest>();
    public DbSet<IngestionJob> IngestionJobs => Set<IngestionJob>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureMovementOrganisations(modelBuilder);
        ConfigureCampaigns(modelBuilder);
        ConfigureResources(modelBuilder);
        ConfigureIntelligence(modelBuilder);
        ConfigureResearchDesk(modelBuilder);
        ConfigureIngestion(modelBuilder);
        SeedData.Apply(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampEntities(ChangeTracker.Entries<Entity>());
        return base.SaveChangesAsync(cancellationToken);
    }

    private static void StampEntities(IEnumerable<EntityEntry<Entity>> entries)
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
                entry.Entity.Version = 1;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.Version += 1;
            }
        }
    }

    private static void ConfigureMovementOrganisations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MovementOrganisation>(builder =>
        {
            ConfigureBase(builder, "movement_organisations");
            builder.Property(x => x.Name).HasMaxLength(240).IsRequired();
            builder.Property(x => x.Summary).HasMaxLength(2_000).IsRequired();
            builder.Property(x => x.Kind).HasMaxLength(120).IsRequired();
            builder.Property(x => x.CountryCode).HasMaxLength(8).IsRequired();
            builder.Property(x => x.WebsiteUrl).HasMaxLength(1_000);
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
        });
    }

    private static void ConfigureCampaigns(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Campaign>(builder =>
        {
            ConfigureBase(builder, "campaigns");
            builder.Property(x => x.Name).HasMaxLength(240).IsRequired();
            builder.Property(x => x.Summary).HasMaxLength(2_000).IsRequired();
            builder.Property(x => x.Demand).HasMaxLength(2_000).IsRequired();
            builder.Property(x => x.Status).HasMaxLength(80).IsRequired();
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.HasMany(x => x.TimelineEntries)
                .WithOne(x => x.Campaign)
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CampaignTimelineEntry>(builder =>
        {
            ConfigureBase(builder, "campaign_timeline_entries");
            builder.Property(x => x.Title).HasMaxLength(240).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(2_000).IsRequired();
        });
    }

    private static void ConfigureResources(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Resource>(builder =>
        {
            ConfigureBase(builder, "resources");
            builder.Property(x => x.Title).HasMaxLength(240).IsRequired();
            builder.Property(x => x.Summary).HasMaxLength(2_000).IsRequired();
            builder.Property(x => x.ResourceType).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Language).HasMaxLength(16).IsRequired();
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.HasMany(x => x.Versions)
                .WithOne(x => x.Resource)
                .HasForeignKey(x => x.ResourceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ResourceVersion>(builder =>
        {
            ConfigureBase(builder, "resource_versions");
            builder.Property(x => x.VersionLabel).HasMaxLength(80).IsRequired();
            builder.Property(x => x.ContentMarkdown).HasMaxLength(20_000).IsRequired();
            builder.Property(x => x.SourceUrl).HasMaxLength(1_000);
        });
    }

    private static void ConfigureIntelligence(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PublicInterestEntity>(builder =>
        {
            ConfigureBase(builder, "public_interest_entities");
            builder.Property(x => x.Name).HasMaxLength(240).IsRequired();
            builder.Property(x => x.EntityType).HasConversion<string>().HasMaxLength(80).IsRequired();
            builder.Property(x => x.Jurisdiction).HasMaxLength(80).IsRequired();
            builder.Property(x => x.Description).HasMaxLength(2_000).IsRequired();
            builder.Property(x => x.PublicRole).HasMaxLength(240);
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<EntityRelationship>(builder =>
        {
            ConfigureBase(builder, "entity_relationships");
            builder.Property(x => x.RelationshipType).HasConversion<string>().HasMaxLength(80).IsRequired();
            builder.Property(x => x.Summary).HasMaxLength(2_000).IsRequired();
            builder.Property(x => x.Confidence).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.HasOne(x => x.SourceEntity)
                .WithMany(x => x.OutgoingRelationships)
                .HasForeignKey(x => x.SourceEntityId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.TargetEntity)
                .WithMany(x => x.IncomingRelationships)
                .HasForeignKey(x => x.TargetEntityId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.SourceReference)
                .WithMany()
                .HasForeignKey(x => x.SourceReferenceId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Claim>(builder =>
        {
            ConfigureBase(builder, "claims");
            builder.Property(x => x.Statement).HasMaxLength(4_000).IsRequired();
            builder.Property(x => x.Interpretation).HasMaxLength(4_000);
            builder.Property(x => x.Confidence).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.CorrectionNotes).HasMaxLength(4_000);
            builder.HasOne(x => x.SubjectEntity)
                .WithMany(x => x.Claims)
                .HasForeignKey(x => x.SubjectEntityId)
                .OnDelete(DeleteBehavior.SetNull);
            builder.HasMany(x => x.Evidence)
                .WithOne(x => x.Claim)
                .HasForeignKey(x => x.ClaimId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Evidence>(builder =>
        {
            ConfigureBase(builder, "evidence");
            builder.Property(x => x.QuoteOrSummary).HasMaxLength(4_000).IsRequired();
            builder.Property(x => x.Locator).HasMaxLength(500);
            builder.HasOne(x => x.SourceReference)
                .WithMany()
                .HasForeignKey(x => x.SourceReferenceId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<SourceReference>(builder =>
        {
            ConfigureBase(builder, "source_references");
            builder.Property(x => x.Url).HasMaxLength(1_000);
            builder.Property(x => x.Title).HasMaxLength(500).IsRequired();
            builder.Property(x => x.Publisher).HasMaxLength(240).IsRequired();
            builder.Property(x => x.Language).HasMaxLength(16).IsRequired();
            builder.Property(x => x.ContentHash).HasMaxLength(256);
            builder.Property(x => x.Notes).HasMaxLength(2_000);
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
        });
    }

    private static void ConfigureResearchDesk(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ResearchRequest>(builder =>
        {
            ConfigureBase(builder, "research_requests");
            builder.Property(x => x.Title).HasMaxLength(240).IsRequired();
            builder.Property(x => x.Question).HasMaxLength(4_000).IsRequired();
            builder.Property(x => x.Context).HasMaxLength(4_000).IsRequired();
            builder.Property(x => x.RequestedBy).HasMaxLength(160).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.Visibility).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ReviewStatus).HasConversion<string>().HasMaxLength(40).IsRequired();
        });
    }

    private static void ConfigureIngestion(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IngestionJob>(builder =>
        {
            ConfigureBase(builder, "ingestion_jobs");
            builder.Property(x => x.SourceType).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Target).HasMaxLength(1_000).IsRequired();
            builder.Property(x => x.ParametersJson).HasMaxLength(8_000).IsRequired();
            builder.Property(x => x.RequestedBy).HasMaxLength(160).IsRequired();
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            builder.Property(x => x.ResultSummary).HasMaxLength(4_000);
        });
    }

    private static void ConfigureBase<TEntity>(EntityTypeBuilder<TEntity> builder, string tableName)
        where TEntity : Entity
    {
        builder.ToTable(tableName);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired();
        builder.Property(x => x.Version).IsConcurrencyToken();
    }
}
