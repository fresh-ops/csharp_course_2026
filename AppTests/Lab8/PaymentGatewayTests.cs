using App.Lab8;

namespace AppTests.Lab8;

public class PaymentGatewayTests
{
    [Test]
    public static async Task ProcessPaymentAsync_ShouldNotProcessMoreThanThreePaymentAtATime()
    {
        var meter = new ConcurrencyMeter();
        var gateway = new PaymentGateway(meter, 10);

        await Task.WhenAll(
            Enumerable
                .Repeat(1000, 10)
                .Select(amount => gateway.ProcessPaymentAsync(amount)));

        Assert.That(meter.Max, Is.EqualTo(3));
    }

    [Test]
    public static void ProcessPaymentAsync_ShouldFreeSlotOnError()
    {
        var meter = new ConcurrencyMeter();
        var gateway = new PaymentGateway(meter, 1000);

        var tokenSource = new CancellationTokenSource();
        var task = gateway.ProcessPaymentAsync(1000, tokenSource.Token);

        Assert.That(gateway.AvailableSlots, Is.EqualTo(2));
        tokenSource.Cancel();
        Assert.That(
                async () => await task,
                Throws.InstanceOf<OperationCanceledException>());
        Assert.That(gateway.AvailableSlots, Is.EqualTo(3));
    }
}
