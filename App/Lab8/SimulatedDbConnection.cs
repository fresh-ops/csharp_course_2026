namespace App.Lab8;

public class SimulatedDbConnection : IDisposable
{
    private readonly CancellationToken poolToken;

    public SimulatedDbConnection(Guid id, CancellationToken poolToken = default)
    {
        Id = id;
        this.poolToken = poolToken;
    }

    public Guid Id { get; }
    public bool IsDisposed { get; private set; }

    public void Dispose()
    {
        IsDisposed = true;
    }

    public async Task ExecuteQueryAsync()
    {
        ObjectDisposedException.ThrowIf(IsDisposed, this);
        await Task.Delay(10, poolToken);
    }
}
