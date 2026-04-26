using Dwarsverband.Application.Abstractions;
using Dwarsverband.Infrastructure.Data;
using Dwarsverband.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Dwarsverband.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["DATABASE_URL"]
            ?? configuration.GetConnectionString("Default")
            ?? "Host=localhost;Port=5432;Database=dwarsverband;Username=dwarsverband;Password=dwarsverband";

        services.AddDbContext<DwarsverbandDbContext>(options => options.UseNpgsql(connectionString));

        services.Configure<RabbitMqOptions>(options =>
        {
            var rabbitMq = configuration.GetSection("RabbitMq");
            options.Host = rabbitMq["Host"] ?? options.Host;
            options.Port = int.TryParse(rabbitMq["Port"], out var sectionPort) ? sectionPort : options.Port;
            options.Username = rabbitMq["Username"] ?? options.Username;
            options.Password = rabbitMq["Password"] ?? options.Password;
            options.ExchangeName = rabbitMq["ExchangeName"] ?? options.ExchangeName;
            options.Host = configuration["RABBITMQ_HOST"] ?? options.Host;
            options.Port = int.TryParse(configuration["RABBITMQ_PORT"], out var port) ? port : options.Port;
            options.Username = configuration["RABBITMQ_USERNAME"] ?? options.Username;
            options.Password = configuration["RABBITMQ_PASSWORD"] ?? options.Password;
        });

        services.AddScoped<IEventPublisher, RabbitMqEventPublisher>();

        return services;
    }
}
