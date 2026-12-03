namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public record PaymentFailed(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
