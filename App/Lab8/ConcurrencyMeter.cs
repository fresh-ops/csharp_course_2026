namespace App.Lab8;

public sealed class ConcurrencyMeter
{
    private int _current;
    private int _max;
    private readonly object _maxLock = new();

    public int Current => Volatile.Read(ref _current);

    public int Max
    {
        get { lock (_maxLock) return _max; }
    }

    public void Enter()
    {
        int now = Interlocked.Increment(ref _current);
        lock (_maxLock)
        {
            if (now > _max) _max = now;
        }
    }

    public void Exit() => Interlocked.Decrement(ref _current);
}
