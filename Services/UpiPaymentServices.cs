using MOVIETICKETBOOKING.Interfaces;

namespace MOVIETICKETBOOKING.Services;

public class UpiPaymentService : IPaymentService
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"UPI Payment Successful : ₹{amount}");
    }
}