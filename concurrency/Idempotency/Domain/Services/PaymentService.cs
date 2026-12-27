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
        try
        {
            _payments.Add(paymentId, amount);
        }
        catch (ArgumentException)
        {
            Console.WriteLine($"Payment already processed: {paymentId}");
            return false;
        }

        Console.WriteLine($"Payment processed: {paymentId}, Amount: {amount}. Awaited: {delay} ms");
        return true;
    }
}
