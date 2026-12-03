namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public record PaymentReversed(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
