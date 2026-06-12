namespace MOVIETICKETBOOKING.Models;

public class Booking
{
    public int BookingId { get; set; }
    public string CustomerName { get; set; } = " ";
    public string MovieName { get; set; } = " ";
    public string TheaterName { get; set; } = " ";
    public string ShowTime { get; set; } = " ";
    public int TicketCount { get; set; }
    public decimal Amount { get; set; }
    public decimal RemainingBalance { get; set; }
    public DateTime BookingDate { get; set; }
}