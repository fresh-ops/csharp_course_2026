namespace App.Lab6;

public class DisplacementCache<T>
{
    private readonly Dictionary<string, T> items = new();
    private readonly Dictionary<string, DateTime> expireTime = new();
    private readonly LinkedList<string> lastSeenQueue = new();
    private int capacity;

    public DisplacementCache(ITimeService timeService, int capacity)
    {
        TimeService = timeService ?? throw new ArgumentNullException(nameof(timeService));
        Capacity = capacity;
    }

    public int Capacity
    {
        get => capacity;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, 0);
            capacity = value;
            ClearNotRelevantItems();
        }
    }
    public TimeSpan Ttl { get; set; }
    public ITimeService TimeService { get; }

    public IReadOnlyDictionary<string, T> GetAllCacheItems()
        => items.AsReadOnly();

    public void AddOrUpdate(string key, T item)
    {
        items[key] = item;
        expireTime[key] = TimeService.GetNowTime() + Ttl;
        lastSeenQueue.Remove(key);
        lastSeenQueue.AddLast(key);
        ClearNotRelevantItems();
    }

    public T TryGet(string key)
    {
        if (!items.ContainsKey(key)) return default;

        lastSeenQueue.Remove(key);
        if (expireTime[key] > TimeService.GetNowTime())
        {
            lastSeenQueue.AddLast(key);
            return items[key];
        }

        items.Remove(key);
        expireTime.Remove(key);
        return default;
    }

    public void ClearExpiredItems()
    {
        var staledKeys = new List<string>();
        foreach (var key in items.Keys)
        {
            if (expireTime[key] <= TimeService.GetNowTime())
            {
                staledKeys.Add(key);
            }
        }

        foreach (var key in staledKeys)
        {
            items.Remove(key);
            expireTime.Remove(key);
            lastSeenQueue.Remove(key);
        }
    }

    private void ClearNotRelevantItems()
    {
        while (items.Count > Capacity)
        {
            var key = lastSeenQueue.First.Value;
            items.Remove(key);
            expireTime.Remove(key);
            lastSeenQueue.RemoveFirst();
        }
    }
}
