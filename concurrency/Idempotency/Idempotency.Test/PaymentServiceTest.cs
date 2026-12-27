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
      public async Task MultiplePayments_SameId_ReturnsFalse()
      {
        Guid paymentId = Guid.NewGuid();
        int delay = 100;
        decimal amount = 100.00m;

        bool[] results = await Task.WhenAll(
            service.ProcessAsync(paymentId, amount, delay),
            service.ProcessAsync(paymentId, amount, delay)
        );

        Assert.True(results[0]);
        Assert.False(results[1]);
      }
}