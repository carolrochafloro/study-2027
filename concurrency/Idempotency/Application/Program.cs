using Domain;

var paymentService = new PaymentService();

Guid payment1 = Guid.NewGuid();
Guid payment2 = Guid.NewGuid();

Console.WriteLine("Starting payment processing...");

bool[] results = await Task.WhenAll(
    paymentService.ProcessAsync(payment1, 100m, 150),
    paymentService.ProcessAsync(payment1, 100m, 100),
    paymentService.ProcessAsync(payment2, 200m, 100));

Console.ReadLine();
