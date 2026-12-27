namespace Domain;

public class PaymentService
{
    private readonly Dictionary<Guid, decimal> _payments = new();

    public async Task<bool> ProcessAsync(Guid paymentId, decimal amount, int delay)
    {
        Console.WriteLine($"Processing payment: {paymentId}, Amount: {amount}");
        if (_payments.ContainsKey(paymentId))
        {
            Console.WriteLine($"Payment already processed: {paymentId}");
            return false;
        }

        await Task.Delay(delay);

        _payments.Add(paymentId, amount);

        Console.WriteLine($"Payment processed: {paymentId}, Amount: {amount}. Awaited: {delay} ms");
        return true;
    }
}
