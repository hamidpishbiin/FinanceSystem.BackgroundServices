using FinanceSystem.BackgroundServices.Outbox;
using Microsoft.Extensions.Options;
using Shared.Core;

namespace FinanceSystem.BackgroundServices.Workers;

public class IntegrationEventDispatcherWorker(
    OutboxِRepository repository,
    ILoggerService logger,
    IOptions<EventDispatcherOptions> options) : BackgroundService
{
    override protected async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.PeriodicTimerInSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var domainEvents = await repository.GetPendingAsync(options.Value.BatchSize, TimeSpan.FromMinutes(options.Value.LockDurationInMinutes), stoppingToken);

            foreach (var domainEvent in domainEvents)
            {
                try
                {
                    // Publish to MassTransit.
                    // Should write the above part such that any message broker can easily be replaced
                    // by the current broker.
                }
                catch (Exception ex)
                {
                    logger.Error(ex, "Error publishing event {EventId} to broker.", domainEvent.EventId);
                    continue;
                }

                await repository.MarkDispatchedAsync(domainEvent.EventId, stoppingToken);
            }
        }
    }
}
