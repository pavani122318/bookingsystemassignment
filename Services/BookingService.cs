using MOVIETICKETBOOKING.Exceptions;
using MOVIETICKETBOOKING.Interfaces;
using MOVIETICKETBOOKING.Models;

namespace MOVIETICKETBOOKING.Services;
public class BookingService
{
    private readonly IPaymentService _paymentService;
    private readonly INotificationService _notificationService;
    private readonly FileService _fileService;

    public BookingService(IPaymentService paymentService, INotificationService notificationService, FileService fileService)
    {
        _paymentService = paymentService;
        _notificationService = notificationService;
        _fileService = fileService;
    }

    public void BookTicket(Booking booking)
    {
        if (booking == null)
        {
            throw new BookingException( "Booking Cannot Be Null");
        }

        if (booking.TicketCount <= 0)
        {
            throw new BookingException("Invalid Ticket Count");
        }

        if (booking.Amount <= 0)
        {
            throw new BookingException( "Invalid Amount");
        }

        _paymentService.ProcessPayment( booking.Amount);

        _notificationService.SendNotification("Booking Successful");

        string bookingRecord =
            $"Customer : {booking.CustomerName}\n" +
            $"Movie : {booking.MovieName}\n" +
            $"Theater : {booking.TheaterName}\n" +
            $"Show : {booking.ShowTime}\n" +
            $"Tickets : {booking.TicketCount}\n" +
            $"Amount : {booking.Amount}\n" +
            $"Remaining Balance : {booking.RemainingBalance}\n" +
            $"Date : {booking.BookingDate:d}\n" +
            $"-----------------------------------";

        _fileService.SaveBooking( bookingRecord);

        Console.WriteLine( "\nBooking Completed Successfully");
    }
}