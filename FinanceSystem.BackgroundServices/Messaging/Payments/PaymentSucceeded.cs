namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public record PaymentSucceeded(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
