namespace FinanceSystem.BackgroundServices.Messaging.Bills;

public record BillCreated(Guid EventId, DateTime OccurredAtUtc, long BillId);
