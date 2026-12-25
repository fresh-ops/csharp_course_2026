using App.Lab8;

namespace AppTests.Lab8;

public class AsyncConnectionPoolTest
{
    [Test]
    public static async Task AcquireAsync_ShouldNotSupplyTooMuchConnections()
    {
        var meter = new ConcurrencyMeter();
        using var pool = new AsyncConnectionPool(2, meter);
        var c1 = await pool.AcquireAsync();
        var c2 = await pool.AcquireAsync();

        var pending = pool.AcquireAsync();
        var winner = await Task.WhenAny(pending, Task.Delay(300));
        Assert.That(winner, Is.Not.SameAs(pending));

        pool.Release(c1);
        var c3 = await pending.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.That(c3.Id, Is.EqualTo(c1.Id));

        pool.Release(c2);
        pool.Release(c3);
    }

    [Test]
    public static async Task AcquireAsync_ShouldNotLoseSlot_WhenException()
    {
        var meter = new ConcurrencyMeter();
        using var pool = new AsyncConnectionPool(2, meter);
        var c1 = await pool.AcquireAsync();
        var c2 = await pool.AcquireAsync();

        var cts = new CancellationTokenSource();
        var pending = pool.AcquireAsync(cts.Token);
        cts.Cancel();

        Assert.That(async () => await pending,
                Throws.InstanceOf<OperationCanceledException>());
        pool.Release(c1);
        pool.Release(c2);
        Assert.That(pool.AvailableConnection, Is.EqualTo(2));
    }

    [Test]
    public static void Dispose_ShouldForbidNewConnectionRequests()
    {
        var meter = new ConcurrencyMeter();
        using var pool = new AsyncConnectionPool(2, meter);
        pool.Dispose();

        Assert.That(
                async () => await pool.AcquireAsync(),
                Throws.InstanceOf<ObjectDisposedException>());
        Assert.That(pool.AvailableConnection, Is.EqualTo(2));
    }

    [Test]
    public static void Dispose_ShouldInterruptPending()
    {
        var meter = new ConcurrencyMeter();
        using var pool = new AsyncConnectionPool(0, meter);
        var pending = pool.AcquireAsync();

        pool.Dispose();
        Assert.That(async () => await pending,
                Throws.InstanceOf<OperationCanceledException>());
    }

    [Test, Timeout(2000)]
    public static async Task ShouldNotHaveTooMuchConcurrentConnections()
    {
        var meter = new ConcurrencyMeter();
        using var pool = new AsyncConnectionPool(4, meter);

        await Task.WhenAll(
            Enumerable.Range(0, 50)
                .Select(async (_) =>
                {
                    var connection = await pool.AcquireAsync();
                    await connection.ExecuteQueryAsync();
                    pool.Release(connection);
                }));

        Assert.That(meter.Max, Is.EqualTo(4));
    }
}
