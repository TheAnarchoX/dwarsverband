using Dwarsverband.Api.Features.Common;
using Dwarsverband.Application.Models;
using Dwarsverband.Domain.Common;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Api.Features.Resources;

public static class ResourceEndpoints
{
    public static IEndpointRouteBuilder MapResourceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/resources").WithTags("Resources");

        group.MapGet("/", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var resources = await db.Resources
                .AsNoTracking()
                .Include(x => x.Versions)
                .OrderBy(x => x.Title)
                .ToListAsync(cancellationToken);

            return Results.Ok(resources.Select(ToResponse));
        });

        group.MapGet("/{id:guid}", async (Guid id, DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var resource = await db.Resources
                .AsNoTracking()
                .Include(x => x.Versions)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return resource is null ? Results.NotFound() : Results.Ok(ToResponse(resource));
        });

        group.MapPost("/", async (
            CreateResourceRequest request,
            IValidator<CreateResourceRequest> validator,
            DwarsverbandDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var resource = new Domain.Resources.Resource
            {
                Title = request.Title!.Trim(),
                Summary = request.Summary!.Trim(),
                ResourceType = request.ResourceType!.Trim(),
                Language = request.Language.Trim(),
                Visibility = request.Visibility,
                ReviewStatus = ReviewStatus.Draft
            };

            db.Resources.Add(resource);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/resources/{resource.Id}", ToResponse(resource));
        });

        return app;
    }

    private static ResourceResponse ToResponse(Domain.Resources.Resource resource) =>
        new(
            resource.Id,
            resource.Title,
            resource.Summary,
            resource.ResourceType,
            resource.Language,
            resource.Visibility,
            resource.ReviewStatus,
            resource.Versions.Count,
            resource.CreatedAt,
            resource.UpdatedAt);
}
