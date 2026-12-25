namespace App.Lab8;

public sealed class PaymentGateway
{
    private readonly SemaphoreSlim semaphore = new(3);
    private readonly ConcurrencyMeter meter;
    private readonly int processingMs;

    public PaymentGateway(ConcurrencyMeter meter, int processingMs = 1000)
    {
        this.meter = meter;
        this.processingMs = processingMs;
    }

    public int AvailableSlots => semaphore.CurrentCount;

    public async Task ProcessPaymentAsync(decimal amount, CancellationToken cancellationToken = default)
    {
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            meter.Enter();
            await Task.Delay(processingMs, cancellationToken);
        }
        finally
        {
            meter.Exit();
            semaphore.Release();
        }
    }
}
