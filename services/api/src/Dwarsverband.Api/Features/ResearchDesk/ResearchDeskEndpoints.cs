using Dwarsverband.Api.Features.Common;
using Dwarsverband.Application.Abstractions;
using Dwarsverband.Application.Models;
using Dwarsverband.Contracts.Events;
using Dwarsverband.Domain.Common;
using Dwarsverband.Domain.ResearchDesk;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Api.Features.ResearchDesk;

public static class ResearchDeskEndpoints
{
    public static IEndpointRouteBuilder MapResearchDeskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/research/requests").WithTags("Research Desk");

        group.MapGet("/", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var requests = await db.ResearchRequests
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            return Results.Ok(requests.Select(ToResponse));
        });

        group.MapPost("/", async (
            CreateResearchRequest request,
            IValidator<CreateResearchRequest> validator,
            DwarsverbandDbContext db,
            IEventPublisher eventPublisher,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var researchRequest = new ResearchRequest
            {
                Title = request.Title!.Trim(),
                Question = request.Question!.Trim(),
                Context = request.Context?.Trim() ?? string.Empty,
                RequestedBy = request.RequestedBy!.Trim(),
                Visibility = request.Visibility,
                ReviewStatus = ReviewStatus.Draft,
                Status = ResearchRequestStatus.Submitted
            };

            db.ResearchRequests.Add(researchRequest);
            await db.SaveChangesAsync(cancellationToken);

            await eventPublisher.PublishAsync(
                EventEnvelope.Create(
                    EventTypes.ResearchRequestSubmitted,
                    new ResearchRequestSubmittedV1(
                        researchRequest.Id,
                        researchRequest.Title,
                        researchRequest.Question,
                        researchRequest.RequestedBy,
                        researchRequest.Visibility.ToString()),
                    "dwarsverband.api",
                    researchRequest.Id.ToString()),
                cancellationToken);

            return Results.Created($"/api/research/requests/{researchRequest.Id}", ToResponse(researchRequest));
        });

        return app;
    }

    private static ResearchRequestResponse ToResponse(ResearchRequest request) =>
        new(
            request.Id,
            request.Title,
            request.Question,
            request.Context,
            request.RequestedBy,
            request.Status,
            request.Visibility,
            request.ReviewStatus,
            request.CreatedAt,
            request.UpdatedAt);
}
