using Dwarsverband.Api.Features.Common;
using Dwarsverband.Application.Abstractions;
using Dwarsverband.Application.Models;
using Dwarsverband.Contracts.Events;
using Dwarsverband.Domain.Common;
using Dwarsverband.Domain.Ingestion;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Dwarsverband.Api.Features.Ingestion;

public static class IngestionEndpoints
{
    public static IEndpointRouteBuilder MapIngestionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/ingestion/jobs").WithTags("Ingestion");

        group.MapGet("/", async (DwarsverbandDbContext db, CancellationToken cancellationToken) =>
        {
            var jobs = await db.IngestionJobs
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);

            return Results.Ok(jobs.Select(ToResponse));
        });

        group.MapPost("/", async (
            CreateIngestionJobRequest request,
            IValidator<CreateIngestionJobRequest> validator,
            DwarsverbandDbContext db,
            IEventPublisher eventPublisher,
            CancellationToken cancellationToken) =>
        {
            if (await validator.ValidateRequestAsync(request, cancellationToken) is { } validationProblem)
            {
                return validationProblem;
            }

            var job = new IngestionJob
            {
                SourceType = request.SourceType!.Trim(),
                Target = request.Target!.Trim(),
                ParametersJson = string.IsNullOrWhiteSpace(request.ParametersJson) ? "{}" : request.ParametersJson.Trim(),
                RequestedBy = request.RequestedBy!.Trim(),
                Status = IngestionJobStatus.Requested
            };

            db.IngestionJobs.Add(job);
            await db.SaveChangesAsync(cancellationToken);

            await eventPublisher.PublishAsync(
                EventEnvelope.Create(
                    EventTypes.IngestionJobRequested,
                    new IngestionJobRequestedV1(
                        job.Id,
                        job.SourceType,
                        job.Target,
                        job.ParametersJson,
                        job.RequestedBy),
                    "dwarsverband.api",
                    job.Id.ToString()),
                cancellationToken);

            return Results.Created($"/api/ingestion/jobs/{job.Id}", ToResponse(job));
        });

        return app;
    }

    private static IngestionJobResponse ToResponse(IngestionJob job) =>
        new(
            job.Id,
            job.SourceType,
            job.Target,
            job.ParametersJson,
            job.RequestedBy,
            job.Status,
            job.StartedAt,
            job.CompletedAt,
            job.ResultSummary,
            job.CreatedAt,
            job.UpdatedAt);
}
