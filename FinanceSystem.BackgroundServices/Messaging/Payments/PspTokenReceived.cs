namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public record PspTokenReceived(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
