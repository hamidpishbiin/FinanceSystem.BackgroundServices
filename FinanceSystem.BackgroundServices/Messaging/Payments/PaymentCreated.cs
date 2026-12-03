namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public record PaymentCreated(Guid EventId, DateTime OccurredAtUtc, string ReferenceId);
