using Dapper;
using Npgsql;

namespace FinanceSystem.BackgroundServices.Outbox;

public sealed class OutboxِRepository(NpgsqlDataSource dataSource)
{
    private const int _pending = 0, _inProgress = 1, _dispatched = 2;

    public async Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(int batchSize, TimeSpan lockDuration, CancellationToken cancellationToken)
    {
        const string sql = """
                           UPDATE "DomainEvents"
                           SET "DispatchState" = @InProgress,
                               "LockedUntil" = now() + @LockDuration
                           WHERE "EventId" IN (
                               SELECT "EventId" FROM "DomainEvents"
                               WHERE "DispatchState" = @Pending
                                  OR ("DispatchState" = @InProgress AND "LockedUntil" < now())
                               ORDER BY "HappenDateTime"
                               LIMIT @BatchSize
                               FOR UPDATE SKIP LOCKED)
                           RETURNING "EventId", "HappenDateTime", "EntityName", "EventType", "EventBody"
                           """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        var rows = await connection.QueryAsync<OutboxMessage>(new CommandDefinition(
            sql,
            new
            {
                Pending = _pending,
                InProgress = _inProgress,
                LockDuration = lockDuration,
                BatchSize = batchSize
            },
            cancellationToken: cancellationToken));

        return rows.AsList();
    }

    public async Task MarkDispatchedAsync(Guid eventId, CancellationToken cancellationToken)
    {
        const string sql = """
                           UPDATE "DomainEvents"
                           SET "DispatchState" = @Dispatched, "DispatchedAtUtc" = now(), "LockedUntil" = NULL
                           WHERE "EventId" = @EventId
                           """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                Dispatched = _dispatched,
                EventId = eventId
            }, cancellationToken: cancellationToken));
    }
}
