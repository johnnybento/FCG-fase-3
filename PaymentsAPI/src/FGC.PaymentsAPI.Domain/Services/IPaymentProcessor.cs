namespace FGC.PaymentsAPI.Domain.Services;

public interface IPaymentProcessor
{
    bool Evaluate(decimal price);
}
