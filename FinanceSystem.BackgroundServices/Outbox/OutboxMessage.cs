namespace FinanceSystem.BackgroundServices.Outbox;

public sealed record OutboxMessage(
    Guid EventId,
    DateTime HappenDateTime,
    string EntityName,
    string EventType,
    string EventBody);
