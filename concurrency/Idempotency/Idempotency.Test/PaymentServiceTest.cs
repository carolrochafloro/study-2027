using System.Security.Cryptography.X509Certificates;
using Domain;

namespace Idempotency.Test;

public class PaymentServiceTest
{
      public PaymentService service = new();

      [Fact(DisplayName = "Single payment returns true")]
      public async Task SinglePayment_ReturnsTrue()
      {
          Guid paymentId = Guid.NewGuid();
          int delay = 100;
          decimal amount = 100.00m;

          var result = await service.ProcessAsync(paymentId, amount, delay);
          Assert.True(result);
      }

      [Fact(DisplayName = "Multiple payments with same ID return false for subsequent payments")]
      public async Task ConcurrentDuplicatePayments_OnlyOneSucceeds()
      {
        var service = new PaymentService();
        const int callCount = 100;
        Guid paymentId = Guid.NewGuid();
        int delay = 100;
        decimal amount = 100.00m;

        Task<bool>[] calls = Enumerable.Range(0, callCount)
        .Select(_ => service.ProcessAsync(paymentId, amount, delay))
        .ToArray();

        bool[] results = await Task.WhenAll(calls);

        Assert.Equal(callCount, results.Length);
        Assert.Equal(1, results.Count(static succeeded => succeeded));
      }
}