using MOVIETICKETBOOKING.Interfaces;

namespace MOVIETICKETBOOKING.Services
{
    public class EmailNotificationService : INotificationService
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"Email Sent : {message}");
        }
    }
}