using FinanceSystem.BackgroundServices.Outbox;
using FinanceSystem.BackgroundServices.Workers;
using Microsoft.Extensions.Options;
using Npgsql;
using Shared.Core;
using Shared.MassTransit;
using Shared.Serilog;

namespace FinanceSystem.BackgroundServices;

public static class BackgroundServicesExtensions
{
    public static void AddSharedServices(this IServiceCollection services)
    {
        services.AddSingleton<ILoggerService, SeriloggerService>();

        services.AddSingleton(sp =>
        {
            var cs = sp.GetRequiredService<IOptions<ConnectionStrings>>().Value;

            return NpgsqlDataSource.Create(cs.DefaultConnection);
        });

        services.AddSingleton<OutboxRepository>();
    }

    public static void AddHostedServices(this IServiceCollection services)
    {
        services.AddHostedService<IntegrationEventDispatcherWorker>();
    }

    public static void AddWorkerOptions(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddOptions<EventDispatcherOptions>()
            .Bind(configuration.GetSection(EventDispatcherOptions.SectionName))
            .Validate(o => o.BatchSize > 0, "BatchSize should be greater than 0")
            .Validate(o => o.LockDurationInMinutes > 0, "LockDurationInMinutes should be greater than 0")
            .Validate(o => o.PeriodicTimerInSeconds > 0, "PeriodicTimerInSeconds should be greater than 0")
            .Validate(o => o.MaxRetryCount > 0, "MaxRetryCount should be greater than 0")
            .Validate(o => o.RetryBaseDelayInSeconds > 0, "RetryBaseDelayInSeconds should be greater than 0")
            .Validate(o => o.RetryMaxDelayInSeconds > 0, "RetryMaxDelayInSeconds should be greater than 0")
            .Validate(o => o.RetryMaxDelayInSeconds >= o.RetryBaseDelayInSeconds, "RetryMaxDelayInSeconds should be greater than RetryBaseDelayInSeconds")
            .ValidateOnStart();

        services.AddOptions<ConnectionStrings>()
            .Bind(configuration.GetSection(ConnectionStrings.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.DefaultConnection), "ConnectionStrings:DefaultConnection is required")
            .Validate(o => !string.IsNullOrWhiteSpace(o.ReadOnlyConnection), "ConnectionStrings:ReadOnlyConnection is required")
            .ValidateOnStart();
    }

    public static void AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqOptions = configuration.GetSection(RabbitMqOptions.SectionName).Get<RabbitMqOptions>();

        if (rabbitMqOptions == null)
        {
            throw new InvalidOperationException($"Configuration section '{RabbitMqOptions.SectionName}' is missing.");
        }

        if (string.IsNullOrWhiteSpace(rabbitMqOptions.Host))
        {
            throw new InvalidOperationException($"{RabbitMqOptions.SectionName}:Host is required.");
        }

        if (string.IsNullOrWhiteSpace(rabbitMqOptions.Username))
        {
            throw new InvalidOperationException($"{RabbitMqOptions.SectionName}:Username is required.");
        }

        if (string.IsNullOrWhiteSpace(rabbitMqOptions.Password))
        {
            throw new InvalidOperationException($"{RabbitMqOptions.SectionName}:Password is required.");
        }

        services.AddMassTransitMessaging(
            host: rabbitMqOptions.Host,
            port: rabbitMqOptions.Port,
            virtualHost: rabbitMqOptions.VirtualHost,
            username: rabbitMqOptions.Username,
            password: rabbitMqOptions.Password);
    }
}
