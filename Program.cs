using MOVIETICKETBOOKING.Interfaces;
using MOVIETICKETBOOKING.Models;
using MOVIETICKETBOOKING.Services;

DataService dataService = new();

List<Movie> movies = dataService.LoadMovies();
List<Theater> theaters = dataService.LoadTheaters();
List<Show> shows = dataService.LoadShows();
List<Customers> customers = dataService.LoadCustomers();

FileService fileService = new();
INotificationService notificationService =
    new EmailNotificationService();

int bookingId = 1;

while (true)
{
    Console.WriteLine("\n==============================");
    Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
    Console.WriteLine("==============================");

    Console.WriteLine("1. View Movies");
    Console.WriteLine("2. View Customers");
    Console.WriteLine("3. Book Ticket");
    Console.WriteLine("4. View Booking History");
    Console.WriteLine("5. Exit");

    Console.Write("Choose Option : ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            foreach (var movie in movies)
            {
                Console.WriteLine($"{movie.MovieId}. {movie.MovieName} | {movie.Language} | ₹{movie.TicketPrice}");
            }
            break;

        case 2:
            foreach (var customer in customers)
            {
                Console.WriteLine($"{customer.CustomerId}. {customer.CustomerName} | ₹{customer.WalletBalance}");
            }
            break;

        case 3:
        {
            Console.WriteLine("\nAVAILABLE CUSTOMERS");
            foreach (var c in customers)
                Console.WriteLine($"{c.CustomerId}. {c.CustomerName}");

            Console.Write("\nChoose Customer Id : ");
            int customerId = Convert.ToInt32(Console.ReadLine());

            Customers? customerObj =
                customers.FirstOrDefault(c => c.CustomerId == customerId);

            if (customerObj == null)
            {
                Console.WriteLine("Invalid Customer");
                break;
            }

            Console.WriteLine("\nAVAILABLE MOVIES");
            foreach (var m in movies)
                Console.WriteLine($"{m.MovieId}. {m.MovieName}");

            Console.Write("\nChoose Movie Id : ");
            int movieId = Convert.ToInt32(Console.ReadLine());

            Movie? movieObj =
                movies.FirstOrDefault(m => m.MovieId == movieId);

            if (movieObj == null)
            {
                Console.WriteLine("Invalid Movie");
                break;
            }

            Console.WriteLine("\nAVAILABLE SHOWS");
            var movieShows = shows.Where(s => s.MovieId == movieId).ToList();

            foreach (var s in movieShows)
                Console.WriteLine($"{s.ShowId}. {s.ShowTime}");

            Console.Write("\nChoose Show Id : ");
            int showId = Convert.ToInt32(Console.ReadLine());

            Show? showObj =
                movieShows.FirstOrDefault(s => s.ShowId == showId);

            if (showObj == null)
            {
                Console.WriteLine("Invalid Show");
                break;
            }

            Console.Write("\nEnter Ticket Count : ");
            int ticketCount = Convert.ToInt32(Console.ReadLine());

            if (ticketCount <= 0)
            {
                Console.WriteLine("Invalid Ticket Count");
                break;
            }

            decimal amount = movieObj.TicketPrice * ticketCount;

            if (customerObj.WalletBalance < amount)
            {
                Console.WriteLine("Insufficient Balance");
                break;
            }

            Console.WriteLine("\n1. UPI");
            Console.WriteLine("2. Card");

            Console.Write("Choose Payment Method : ");
            int paymentChoice = Convert.ToInt32(Console.ReadLine());

            IPaymentService paymentService =
                paymentChoice == 1
                    ? new UpiPaymentService()
                    : new CardPaymentService();

            decimal beforeBalance = customerObj.WalletBalance;

            paymentService.ProcessPayment(amount);

            customerObj.WalletBalance -= amount;

            Theater? theaterObj =
                theaters.FirstOrDefault(t => t.TheaterId == showObj.TheaterId);

            if (theaterObj == null)
            {
                Console.WriteLine("Invalid Theater Mapping");
                break;
            }

            Booking booking = new Booking
            {
                BookingId = bookingId++,
                CustomerName = customerObj.CustomerName,
                MovieName = movieObj.MovieName,
                TheaterName = theaterObj.TheaterName,
                ShowTime = showObj.ShowTime,
                TicketCount = ticketCount,
                Amount = amount,
                RemainingBalance = customerObj.WalletBalance,
                BookingDate = DateTime.Now
            };

            BookingService bookingService =
                new BookingService(paymentService, notificationService, fileService);

            bookingService.BookTicket(booking);

            Console.WriteLine("\nBooking Completed Successfully");

            break;
        }

        case 4:
            Console.WriteLine("\n========== BOOKING HISTORY ==========\n");
            fileService.DisplayBookings();
            break;

        case 5:
            Console.WriteLine("Exiting...");
            return;

        default:
            Console.WriteLine("Invalid Option");
            break;
    }
}//pavani