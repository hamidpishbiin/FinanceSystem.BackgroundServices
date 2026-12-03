namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public record PaymentTokenRequestFailed(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
