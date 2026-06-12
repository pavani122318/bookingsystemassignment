namespace MOVIETICKETBOOKING.Models;

public class Movie
{
    public int MovieId { get; set; }
    public string MovieName { get; set; } = " ";
    public string Language { get; set; } = " ";
    public int Duration { get; set; }
    public decimal TicketPrice { get; set; }
}