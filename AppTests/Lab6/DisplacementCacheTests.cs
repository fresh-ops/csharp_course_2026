using App.Lab6;

namespace AppTests.Lab6;

public class DisplacementCacheTests
{
    [Test]
    public static void AddOrUpdate_ShouldPutItem()
    {
        var cache = new DisplacementCache<string>(new MockTimeService(), 4)
        {
            Ttl = TimeSpan.FromSeconds(1)
        };
        var item = "test item";

        cache.AddOrUpdate("test", item);
        Assert.That(cache.TryGet("test"), Is.EqualTo(item));
    }

    [Test]
    public static void AddOrUpdate_ShouldRemoveItems_WhenTooManyItems()
    {
        var cache = new DisplacementCache<string>(new MockTimeService(), 3)
        {
            Ttl = TimeSpan.FromSeconds(1)
        };
        string[] notRelevant = ["item 1", "item 2", "item 3"];
        string[] relevant = ["item 4", "item 5", "item 6"];

        foreach (var item in notRelevant)
        {
            cache.AddOrUpdate(item, item);
        }
        foreach (var item in relevant)
        {
            cache.AddOrUpdate(item, item);
        }

        var items = cache.GetAllCacheItems().Values;
        Assert.That(items.Count(), Is.LessThanOrEqualTo(cache.Capacity));
        Assert.That(relevant, Is.SubsetOf(items));
        Assert.That(notRelevant, Is.Not.SubsetOf(items));
    }

    [Test]
    public static void SetCapacity_ShouldRemoveItems_WhenTooManyItems()
    {
        var cache = new DisplacementCache<string>(new MockTimeService(), 6)
        {
            Ttl = TimeSpan.FromSeconds(1)
        };
        string[] notRelevant = ["item 1", "item 2", "item 3"];
        string[] relevant = ["item 4", "item 5", "item 6"];

        foreach (var item in notRelevant)
        {
            cache.AddOrUpdate(item, item);
        }
        foreach (var item in relevant)
        {
            cache.AddOrUpdate(item, item);
        }

        var itemsBeforeSet = cache.GetAllCacheItems().Values;
        Assert.That(relevant, Is.SubsetOf(itemsBeforeSet));
        Assert.That(notRelevant, Is.SubsetOf(itemsBeforeSet));

        cache.Capacity = 3;
        var itemsAfterSet = cache.GetAllCacheItems().Values;
        Assert.That(itemsAfterSet.Count(), Is.LessThanOrEqualTo(3));
        Assert.That(relevant, Is.SubsetOf(itemsAfterSet));
        Assert.That(notRelevant, Is.Not.SubsetOf(itemsAfterSet));
    }

    [Test]
    public static void ClearExpiredItems_ShouldRemoveExpiredItems()
    {
        var timeService = new MockTimeService
        {
            NowTime = DateTime.Now
        };
        var cache = new DisplacementCache<string>(timeService, 6)
        {
            Ttl = TimeSpan.FromSeconds(1)
        };
        var item = "test item";

        cache.AddOrUpdate(item, item);
        cache.ClearExpiredItems();
        Assert.That(cache.TryGet(item), Is.EqualTo(item));

        timeService.NowTime = DateTime.Now + cache.Ttl;
        cache.ClearExpiredItems();
        Assert.That(cache.GetAllCacheItems().Count(), Is.Zero);
    }

    [Test]
    public static void SetTtl_ShouldNotChangeExistingItems()
    {
        var timeService = new MockTimeService
        {
            NowTime = DateTime.Now
        };
        var cache = new DisplacementCache<string>(timeService, 6)
        {
            Ttl = TimeSpan.FromDays(1)
        };
        var oldItem = "old test item";
        var newItem = "new test item";

        cache.AddOrUpdate(oldItem, oldItem);
        cache.Ttl = TimeSpan.FromSeconds(1);
        cache.AddOrUpdate(newItem, newItem);

        timeService.NowTime = DateTime.Now + cache.Ttl;
        cache.ClearExpiredItems();

        Assert.That(cache.TryGet(oldItem), Is.EqualTo(oldItem));
        Assert.That(cache.TryGet(newItem), Is.EqualTo(default));
    }

    private class MockTimeService : ITimeService
    {
        public DateTime NowTime { get; set; }

        public DateTime GetNowTime() => NowTime;
    }
}
