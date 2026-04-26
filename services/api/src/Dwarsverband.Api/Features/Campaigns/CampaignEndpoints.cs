using Dwarsverband.Api.Features.Common;
using Dwarsverband.Application.Models;
using Dwarsverband.Domain.Campaigns;
using Dwarsverband.Domain.Common;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Api.Features.Campaigns;

public static class CampaignEndpoints
{
    public static IEndpointRouteBuilder MapCampaignEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/campaigns").WithTags("Campaigns");

        group.MapGet("/", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var campaigns = await db.Campaigns
                .AsNoTracking()
                .Include(x => x.TimelineEntries)
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);

            return Results.Ok(campaigns.Select(ToResponse));
        });

        group.MapGet("/{id:guid}", async (Guid id, DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var campaign = await db.Campaigns
                .AsNoTracking()
                .Include(x => x.TimelineEntries)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return campaign is null ? Results.NotFound() : Results.Ok(ToResponse(campaign));
        });

        group.MapPost("/", async (
            CreateCampaignRequest request,
            IValidator<CreateCampaignRequest> validator,
            DwarsverbandDbContext db,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var campaign = new Campaign
            {
                Name = request.Name!.Trim(),
                Summary = request.Summary!.Trim(),
                Demand = request.Demand?.Trim() ?? string.Empty,
                Status = request.Status.Trim(),
                Visibility = request.Visibility,
                ReviewStatus = ReviewStatus.Draft
            };

            db.Campaigns.Add(campaign);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/campaigns/{campaign.Id}", ToResponse(campaign));
        });

        return app;
    }

    private static CampaignResponse ToResponse(Campaign campaign) =>
        new(
            campaign.Id,
            campaign.Name,
            campaign.Summary,
            campaign.Demand,
            campaign.Status,
            campaign.Visibility,
            campaign.ReviewStatus,
            campaign.TimelineEntries.Count,
            campaign.CreatedAt,
            campaign.UpdatedAt);
}
