using System.Text.Json;
using FinanceSystem.BackgroundServices.Exceptions;
using FinanceSystem.BackgroundServices.Outbox;

namespace FinanceSystem.BackgroundServices.Messaging.Bills;

public static class BillMessageMapper
{
    private sealed record BillBody(long? BillId);

    public static BillCreated ToBillCreated(OutboxMessage message) =>
        new(message.EventId, message.HappenDateTime, ReadBillId(message));

    private static long ReadBillId(OutboxMessage message)
    {
        var body = JsonSerializer.Deserialize<BillBody>(message.EventBody);

        if (body?.BillId is not { } billId)
        {
            throw new PermanentDispatchException($"Event {message.EventId} ({message.EventType}) has no BillId in its body.");
        }

        return billId;
    }
}
