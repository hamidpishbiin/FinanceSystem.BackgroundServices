using System.Text.Json;
using FinanceSystem.BackgroundServices.Exceptions;
using FinanceSystem.BackgroundServices.Messaging.Bills;
using FinanceSystem.BackgroundServices.Messaging.Payments;
using FinanceSystem.BackgroundServices.Outbox;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Core.Messaging;

namespace FinanceSystem.BackgroundServices.Workers;

public class IntegrationEventDispatcherWorker(
    OutboxRepository repository,
    ILoggerService logger,
    IOptions<EventDispatcherOptions> options,
    IIntegrationEventPublisher publisher) : BackgroundService
{
    override protected async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(options.Value.PeriodicTimerInSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                var domainEvents = await repository.GetPendingAsync(options.Value.BatchSize, TimeSpan.FromMinutes(options.Value.LockDurationInMinutes), stoppingToken);

                foreach (var domainEvent in domainEvents)
                {
                    try
                    {
                        await PublishAsync(domainEvent, stoppingToken);
                    }
                    catch (Exception ex) when (ex is PermanentDispatchException or JsonException)
                    {
                        logger.Error(ex, "Permanent Error on publishing event {EventId}.", domainEvent.EventId);

                        await repository.MarkFailedAsync(domainEvent.EventId, stoppingToken);

                        continue;
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex, "Error publishing event {EventId}. Scheduling for retry...", domainEvent.EventId);

                        await repository.ScheduleRetryAsync(
                            domainEvent.EventId,
                            options.Value.MaxRetryCount,
                            TimeSpan.FromSeconds(options.Value.RetryBaseDelayInSeconds),
                            TimeSpan.FromSeconds(options.Value.RetryMaxDelayInSeconds),
                            stoppingToken);

                        continue;
                    }

                    await repository.MarkDispatchedAsync(domainEvent.EventId, stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.Error(ex, "Outbox dispatch tick failed; retrying on next tick.");
            }
        }
    }

    private async Task PublishAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        switch (message.EventType)
        {
            case "PaymentCreated":
                await publisher.PublishAsync(PaymentMessageMapper.ToPaymentCreated(message), message.EventId, cancellationToken);
                break;
            case "PaymentFailed":
                await publisher.PublishAsync(PaymentMessageMapper.ToPaymentFailed(message), message.EventId, cancellationToken);
                break;
            case "PaymentReversed":
                await publisher.PublishAsync(PaymentMessageMapper.ToPaymentReversed(message), message.EventId, cancellationToken);
                break;
            case "PaymentSucceeded":
                await publisher.PublishAsync(PaymentMessageMapper.ToPaymentSucceeded(message), message.EventId, cancellationToken);
                break;
            case "PaymentTokenRequestFailed":
                await publisher.PublishAsync(PaymentMessageMapper.ToPaymentTokenRequestFailed(message), message.EventId, cancellationToken);
                break;
            case "PspTokenReceived":
                await publisher.PublishAsync(PaymentMessageMapper.ToPspTokenReceived(message), message.EventId, cancellationToken);
                break;
            case "BillCreated":
                await publisher.PublishAsync(BillMessageMapper.ToBillCreated(message), message.EventId, cancellationToken);
                break;
            default:
                throw new PermanentDispatchException($"Unknown event type '{message.EventType}'");
        }
    }
}
