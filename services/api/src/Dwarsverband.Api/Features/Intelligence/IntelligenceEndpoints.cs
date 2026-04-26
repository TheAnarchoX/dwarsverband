using Dwarsverband.Api.Features.Common;
using Dwarsverband.Application.Abstractions;
using Dwarsverband.Application.Models;
using Dwarsverband.Contracts.Events;
using Dwarsverband.Domain.Common;
using Dwarsverband.Domain.Intelligence;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Api.Features.Intelligence;

public static class IntelligenceEndpoints
{
    public static IEndpointRouteBuilder MapIntelligenceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/intelligence").WithTags("Intelligence");

        group.MapGet("/entities", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var entities = await db.PublicInterestEntities
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

            return Results.Ok(entities.Select(ToEntityResponse));
        });

        group.MapGet("/entities/{id:guid}", async (Guid id, DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var entity = await db.PublicInterestEntities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return entity is null ? Results.NotFound() : Results.Ok(ToEntityResponse(entity));
        });

        group.MapPost("/entities", async (
            CreateEntityRequest request,
            IValidator<CreateEntityRequest> validator,
            DwarsverbandDbContext db,
            IEventPublisher eventPublisher,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var entity = new PublicInterestEntity
            {
                Name = request.Name!.Trim(),
                EntityType = request.EntityType,
                Jurisdiction = request.Jurisdiction.Trim(),
                Description = request.Description?.Trim() ?? string.Empty,
                PublicRole = string.IsNullOrWhiteSpace(request.PublicRole) ? null : request.PublicRole.Trim(),
                Visibility = request.Visibility,
                ReviewStatus = ReviewStatus.Draft
            };

            db.PublicInterestEntities.Add(entity);
            await db.SaveChangesAsync(cancellationToken);

            await eventPublisher.PublishAsync(
                EventEnvelope.Create(
                    EventTypes.EntityCreated,
                    new EntityCreatedV1(
                        entity.Id,
                        entity.Name,
                        entity.EntityType.ToString(),
                        entity.ReviewStatus.ToString(),
                        entity.Visibility.ToString()),
                    "dwarsverband.api",
                    entity.Id.ToString()),
                cancellationToken);

            return Results.Created($"/api/intelligence/entities/{entity.Id}", ToEntityResponse(entity));
        });

        group.MapGet("/entities/{id:guid}/relationships", async (Guid id, DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var exists = await db.PublicInterestEntities.AnyAsync(x => x.Id == id, cancellationToken);
            if (!exists)
            {
                return Results.NotFound();
            }

            var relationships = await db.EntityRelationships
                .AsNoTracking()
                .Include(x => x.TargetEntity)
                .Where(x => x.SourceEntityId == id)
                .OrderBy(x => x.TargetEntity!.Name)
                .ToListAsync(cancellationToken);

            return Results.Ok(relationships.Select(ToRelationshipResponse));
        });

        group.MapPost("/entities/{id:guid}/relationships", async (
            Guid id,
            CreateRelationshipRequest request,
            IValidator<CreateRelationshipRequest> validator,
            DwarsverbandDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var sourceExists = await db.PublicInterestEntities.AnyAsync(x => x.Id == id, cancellationToken);
            var target = await db.PublicInterestEntities.FirstOrDefaultAsync(x => x.Id == request.TargetEntityId, cancellationToken);

            if (!sourceExists || target is null)
            {
                return Results.NotFound();
            }

            var sourceReference = request.Source is null ? null : ToSourceReference(request.Source);
            var relationship = new EntityRelationship
            {
                SourceEntityId = id,
                TargetEntityId = request.TargetEntityId,
                RelationshipType = request.RelationshipType,
                Summary = request.Summary!.Trim(),
                Confidence = request.Confidence,
                Visibility = request.Visibility,
                ReviewStatus = ReviewStatus.Draft,
                SourceReference = sourceReference
            };

            db.EntityRelationships.Add(relationship);
            await db.SaveChangesAsync(cancellationToken);
            relationship.TargetEntity = target;

            return Results.Created($"/api/intelligence/entities/{id}/relationships/{relationship.Id}", ToRelationshipResponse(relationship));
        });

        group.MapGet("/claims", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var claims = await db.Claims
                .AsNoTracking()
                .Include(x => x.SubjectEntity)
                .Include(x => x.Evidence)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            return Results.Ok(claims.Select(ToClaimResponse));
        });

        group.MapPost("/claims", async (
            CreateClaimRequest request,
            IValidator<CreateClaimRequest> validator,
            DwarsverbandDbContext db,
            IEventPublisher eventPublisher,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            if (request.SubjectEntityId is not null)
            {
                var subjectExists = await db.PublicInterestEntities.AnyAsync(x => x.Id == request.SubjectEntityId, cancellationToken);
                if (!subjectExists)
                {
                    return Results.NotFound();
                }
            }

            var claim = new Claim
            {
                SubjectEntityId = request.SubjectEntityId,
                Statement = request.Statement!.Trim(),
                Interpretation = string.IsNullOrWhiteSpace(request.Interpretation) ? null : request.Interpretation.Trim(),
                Confidence = request.Confidence,
                Visibility = request.Visibility,
                ReviewStatus = request.ReviewStatus,
                ReviewedAt = request.ReviewStatus == ReviewStatus.Verified ? DateTimeOffset.UtcNow : null
            };

            foreach (var evidenceRequest in request.Evidence ?? Array.Empty<CreateEvidenceRequest>())
            {
                claim.Evidence.Add(new Evidence
                {
                    QuoteOrSummary = evidenceRequest.QuoteOrSummary!.Trim(),
                    Locator = string.IsNullOrWhiteSpace(evidenceRequest.Locator) ? null : evidenceRequest.Locator.Trim(),
                    SupportsClaim = evidenceRequest.SupportsClaim,
                    SourceReference = ToSourceReference(evidenceRequest.Source!)
                });
            }

            db.Claims.Add(claim);
            await db.SaveChangesAsync(cancellationToken);

            await eventPublisher.PublishAsync(
                EventEnvelope.Create(
                    EventTypes.ClaimSubmitted,
                    new ClaimSubmittedV1(
                        claim.Id,
                        claim.SubjectEntityId,
                        claim.Statement,
                        claim.ReviewStatus.ToString(),
                        claim.Visibility.ToString(),
                        claim.Evidence.Count),
                    "dwarsverband.api",
                    claim.Id.ToString()),
                cancellationToken);

            if (claim.ReviewStatus == ReviewStatus.Verified)
            {
                await eventPublisher.PublishAsync(
                    EventEnvelope.Create(
                        EventTypes.ClaimVerified,
                        new ClaimVerifiedV1(
                            claim.Id,
                            claim.SubjectEntityId,
                            claim.ReviewedAt!.Value,
                            claim.Evidence.Count),
                        "dwarsverband.api",
                        claim.Id.ToString()),
                    cancellationToken);
            }

            return Results.Created($"/api/intelligence/claims/{claim.Id}", ToClaimResponse(claim));
        });

        return app;
    }

    private static SourceReference ToSourceReference(CreateSourceReferenceRequest request) =>
        new()
        {
            Url = string.IsNullOrWhiteSpace(request.Url) ? null : request.Url.Trim(),
            Title = request.Title!.Trim(),
            Publisher = request.Publisher!.Trim(),
            PublishedAt = request.PublishedAt,
            RetrievedAt = DateTimeOffset.UtcNow,
            Language = request.Language.Trim(),
            ContentHash = string.IsNullOrWhiteSpace(request.ContentHash) ? null : request.ContentHash.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            Visibility = VisibilityLevel.Internal
        };

    private static EntityResponse ToEntityResponse(PublicInterestEntity entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.EntityType,
            entity.Jurisdiction,
            entity.Description,
            entity.PublicRole,
            entity.Visibility,
            entity.ReviewStatus,
            entity.CreatedAt,
            entity.UpdatedAt);

    private static RelationshipResponse ToRelationshipResponse(EntityRelationship relationship) =>
        new(
            relationship.Id,
            relationship.SourceEntityId,
            relationship.TargetEntityId,
            relationship.TargetEntity?.Name ?? string.Empty,
            relationship.RelationshipType,
            relationship.Summary,
            relationship.Confidence,
            relationship.Visibility,
            relationship.ReviewStatus,
            relationship.CreatedAt);

    private static ClaimResponse ToClaimResponse(Claim claim) =>
        new(
            claim.Id,
            claim.SubjectEntityId,
            claim.SubjectEntity?.Name,
            claim.Statement,
            claim.Interpretation,
            claim.Confidence,
            claim.Visibility,
            claim.ReviewStatus,
            claim.Evidence.Count,
            claim.CorrectionNotes,
            claim.CreatedAt,
            claim.UpdatedAt);
}
