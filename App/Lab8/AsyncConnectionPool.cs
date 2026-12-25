using System.Collections.Concurrent;

namespace App.Lab8;

public sealed class AsyncConnectionPool : IDisposable
{
    private readonly SemaphoreSlim semaphore;
    private readonly ConcurrentQueue<SimulatedDbConnection> connections;
    private readonly ConcurrencyMeter meter;
    private readonly CancellationTokenSource cts = new();

    public AsyncConnectionPool(int maxSize, ConcurrencyMeter meter)
    {
        this.meter = meter;
        semaphore = new(maxSize);
        connections = new(
                Enumerable.Range(0, maxSize)
                .Select(_ => new SimulatedDbConnection(Guid.NewGuid(), cts.Token)));

    }

    public int AvailableConnection => semaphore.CurrentCount;

    public bool IsDisposed { get; private set; }

    public void Dispose()
    {
        IsDisposed = true;
        cts.Cancel();

        foreach (var connection in connections)
        {
            connection.Dispose();
        }
    }

    public async Task<SimulatedDbConnection> AcquireAsync(CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, ct);
        await semaphore.WaitAsync(linkedCts.Token);
        if (!connections.TryDequeue(out var retrieved))
        {
            throw new Exception("AsyncConnectionPool is broken");
        }

        meter.Enter();
        return retrieved;
    }

    public void Release(SimulatedDbConnection connection)
    {
        if (connections.Contains(connection)) return;

        meter.Exit();
        connections.Enqueue(connection);
        semaphore.Release();

        if (IsDisposed)
        {
            connection.Dispose();
        }
    }
}
