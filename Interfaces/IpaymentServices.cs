namespace MOVIETICKETBOOKING.Interfaces;

public interface IPaymentService
{
    void ProcessPayment(decimal amount);
}