using Dwarsverband.Api.Features.Common;
using Dwarsverband.Application.Models;
using Dwarsverband.Domain.Common;
using Dwarsverband.Domain.Movements;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Api.Features.Movements;

public static class MovementEndpoints
{
    public static IEndpointRouteBuilder MapMovementEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/movements").WithTags("Movements");

        group.MapGet("/", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var movements = await db.MovementOrganisations
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

            return Results.Ok(movements.Select(ToResponse));
        });

        group.MapGet("/{id:guid}", async (Guid id, DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var movement = await db.MovementOrganisations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            return movement is null ? Results.NotFound() : Results.Ok(ToResponse(movement));
        });

        group.MapPost("/", async (
            CreateMovementRequest request,
            IValidator<CreateMovementRequest> validator,
            DwarsverbandDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var movement = new MovementOrganisation
            {
                Name = request.Name!.Trim(),
                Summary = request.Summary!.Trim(),
                Kind = request.Kind!.Trim(),
                WebsiteUrl = string.IsNullOrWhiteSpace(request.WebsiteUrl) ? null : request.WebsiteUrl.Trim(),
                Visibility = request.Visibility,
                ReviewStatus = ReviewStatus.Draft
            };

            db.MovementOrganisations.Add(movement);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/movements/{movement.Id}", ToResponse(movement));
        });

        return app;
    }

    private static MovementResponse ToResponse(MovementOrganisation movement) =>
        new(
            movement.Id,
            movement.Name,
            movement.Summary,
            movement.Kind,
            movement.WebsiteUrl,
            movement.Visibility,
            movement.ReviewStatus,
            movement.CreatedAt,
            movement.UpdatedAt);
}
