using System.Text.Json.Serialization;
using Dwarsverband.Api.Features.Campaigns;
using Dwarsverband.Api.Features.Ingestion;
using Dwarsverband.Api.Features.Intelligence;
using Dwarsverband.Api.Features.Movements;
using Dwarsverband.Api.Features.ResearchDesk;
using Dwarsverband.Api.Features.Resources;
using Dwarsverband.Application.Validation;
using Dwarsverband.Infrastructure;
using Dwarsverband.Infrastructure.Data;
using FluentValidation;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddValidatorsFromAssemblyContaining<CreateMovementRequestValidator>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();
builder.Services.AddCors(options =>
{
    options.AddPolicy("web", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5173",
                "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Logging.AddJsonConsole();
builder.Services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation();
    })
    .WithMetrics(metrics =>
    {
        metrics.AddAspNetCoreInstrumentation();
    });

var app = builder.Build();

await app.Services.InitialiseDatabaseAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors("web");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Redirect("/swagger"));

app.MapMovementEndpoints();
app.MapCampaignEndpoints();
app.MapResourceEndpoints();
app.MapIntelligenceEndpoints();
app.MapResearchDeskEndpoints();
app.MapIngestionEndpoints();

app.Run();

public partial class Program;
