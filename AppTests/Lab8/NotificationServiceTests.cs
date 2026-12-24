using App.Lab8;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace AppTests.Lab8;

public class NotificationServiceTests
{
    [Test]
    public static async Task NotifyCheckoutSuccessAsync_ShouldTakeLessTime()
    {
        var eventLogger = new MockEventLogger();
        var emailDelay = 20;
        var pushDelay = 10;
        var notificationService = new NotificationService(eventLogger, emailDelay, pushDelay);
        var stopwatch = new Stopwatch();

        stopwatch.Start();
        await notificationService.NotifyCheckoutSuccessAsync("test@example.org", "test_device");
        stopwatch.Stop();
        var elapsed = stopwatch.Elapsed.TotalMilliseconds;

        Assert.That(elapsed, Is.LessThan(emailDelay + pushDelay));
    }

    [Test]
    public static async Task NotifyCheckoutSuccessAsync_ShouldSendNotificatonsSimultaneously()
    {
        var eventLogger = new MockEventLogger();
        var emailDelay = 20;
        var pushDelay = 10;
        var notificationService = new NotificationService(eventLogger, emailDelay, pushDelay);

        await notificationService.NotifyCheckoutSuccessAsync("test@example.org", "test_device");
        var events = eventLogger.Events;

        Assert.That(events.Count(), Is.EqualTo(4));
        Assert.That(events[0], Does.StartWith("start"));
        Assert.That(events[1], Does.StartWith("start"));
        Assert.That(events[2], Does.StartWith("finish"));
        Assert.That(events[3], Does.StartWith("finish"));
    }

    private class MockEventLogger : IEventLogger
    {
        private readonly ConcurrentQueue<string> queue = new();

        public string[] Events => queue.ToArray();

        public void LogEvent(string eventMessage) => queue.Enqueue(eventMessage);
    }
}
