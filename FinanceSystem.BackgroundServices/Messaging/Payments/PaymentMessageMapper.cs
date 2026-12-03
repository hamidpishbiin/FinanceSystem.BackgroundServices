using System.Text.Json;
using FinanceSystem.BackgroundServices.Outbox;

namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public static class PaymentMessageMapper
{
    private sealed record PaymentBody(string? ReferenceId);

    public static PaymentCreated ToPaymentCreated(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadReferenceId(message));

    public static PaymentFailed ToPaymentFailed(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadReferenceId(message));

    public static PaymentReversed ToPaymentReversed(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadReferenceId(message));

    public static PaymentSucceeded ToPaymentSucceeded(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadReferenceId(message));

    public static PaymentTokenRequestFailed ToPaymentTokenRequestFailed(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadReferenceId(message));

    public static PspTokenReceived ToPspTokenReceived(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadReferenceId(message));

    private static string ReadReferenceId(OutboxMessage message)
    {
        var body = JsonSerializer.Deserialize<PaymentBody>(message.EventBody);

        if (string.IsNullOrWhiteSpace(body?.ReferenceId))
        {
            throw new InvalidOperationException($"Event {message.EventId} ({message.EventType}) has no ReferenceId in its body.");
        }

        return body.ReferenceId;
    }
}
