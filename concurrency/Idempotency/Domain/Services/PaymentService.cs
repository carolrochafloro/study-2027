using System.Diagnostics;

namespace Domain;

public class PaymentService
{
    private readonly List<Guid> _payments = new();
    private static SemaphoreSlim _semaphore = new(1, 1);


    public async Task<bool> ProcessAsync(Guid paymentId, decimal amount, int delay)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();

        try
        {
            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId} [{stopwatch.ElapsedMilliseconds} ms] - Starting payment: {paymentId}");

            await _semaphore.WaitAsync();

            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId} [{stopwatch.ElapsedMilliseconds} ms] - Acquired semaphore");

            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId} [{stopwatch.ElapsedMilliseconds} ms] - Processing payment: {paymentId}, Amount: {amount}");
            if (_payments.Contains(paymentId))
            {
                Console.WriteLine($"Thread {Environment.CurrentManagedThreadId} [{stopwatch.ElapsedMilliseconds} ms] - Payment already processed: {paymentId}");
                stopwatch.Stop();
                return false;
            }

            await Task.Delay(delay);

            _payments.Add(paymentId);

            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId} [{stopwatch.ElapsedMilliseconds} ms] - Payment processed: {paymentId}, Amount: {amount}. Awaited: {delay} ms.");
            stopwatch.Stop();
            return true;
        }
        finally
        {
            Console.WriteLine($"Thread {Environment.CurrentManagedThreadId} [{stopwatch.ElapsedMilliseconds} ms] - Finished call; releasing semaphore");
            _semaphore.Release();
        }
    }
}
