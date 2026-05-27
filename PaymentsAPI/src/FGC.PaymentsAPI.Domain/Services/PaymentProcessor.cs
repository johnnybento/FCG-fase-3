namespace FGC.PaymentsAPI.Domain.Services;

public sealed class PaymentProcessor : IPaymentProcessor
{
    public bool Evaluate(decimal price) => price > 0;
}
