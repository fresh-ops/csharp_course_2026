namespace App.Lab8;

public sealed class NotificationService
{
    private readonly IEventLogger eventLogger;
    private readonly int emailDelay;
    private readonly int pushDelay;

    public NotificationService(IEventLogger eventLogger, int emailDelay, int pushDelay)
    {
        this.eventLogger = eventLogger;
        this.emailDelay = emailDelay;
        this.pushDelay = pushDelay;
    }

    public async Task SendEmailAsync(string email, string message)
    {
        eventLogger.LogEvent("start email");
        await Task.Delay(emailDelay);
        eventLogger.LogEvent("finished email");
    }

    public async Task SendPushAsync(string deviceId, string message)
    {
        eventLogger.LogEvent("start push");
        await Task.Delay(pushDelay);
        eventLogger.LogEvent("finished push");
    }

    public async Task NotifyCheckoutSuccessAsync(string email, string deviceId)
    {
        var message = "Checkout Success";
        var emailTask = SendEmailAsync(email, message);
        var pushTask = SendPushAsync(deviceId, message);

        await Task.WhenAll(emailTask, pushTask);
    }
}
