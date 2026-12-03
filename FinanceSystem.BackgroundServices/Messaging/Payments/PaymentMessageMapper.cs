using System.Text.Json;
using FinanceSystem.BackgroundServices.Exceptions;
using FinanceSystem.BackgroundServices.Outbox;

namespace FinanceSystem.BackgroundServices.Messaging.Payments;

public static class PaymentMessageMapper
{
    private sealed record PaymentBody(string? ReferenceId);

    public static PaymentCreated ToPaymentCreated(OutboxMessage message)
    {
        return new PaymentCreated(message.EventId, message.HappenDateTime, ReadReferenceId(message));
    }

    public static PaymentFailed ToPaymentFailed(OutboxMessage message)
    {
        return new PaymentFailed(message.EventId, message.HappenDateTime, ReadReferenceId(message));
    }

    public static PaymentReversed ToPaymentReversed(OutboxMessage message)
    {
        return new PaymentReversed(message.EventId, message.HappenDateTime, ReadReferenceId(message));
    }

    public static PaymentSucceeded ToPaymentSucceeded(OutboxMessage message)
    {
        return new PaymentSucceeded(message.EventId, message.HappenDateTime, ReadReferenceId(message));
    }

    public static PaymentTokenRequestFailed ToPaymentTokenRequestFailed(OutboxMessage message)
    {
        return new PaymentTokenRequestFailed(message.EventId, message.HappenDateTime, ReadReferenceId(message));
    }

    public static PspTokenReceived ToPspTokenReceived(OutboxMessage message)
    {
        return new PspTokenReceived(message.EventId, message.HappenDateTime, ReadReferenceId(message));
    }

    private static string ReadReferenceId(OutboxMessage message)
    {
        var body = JsonSerializer.Deserialize<PaymentBody>(message.EventBody);

        if (string.IsNullOrWhiteSpace(body?.ReferenceId))
        {
            throw new PermanentDispatchException($"Event {message.EventId} ({message.EventType}) has no ReferenceId in its body.");
        }

        return body.ReferenceId;
    }
}
