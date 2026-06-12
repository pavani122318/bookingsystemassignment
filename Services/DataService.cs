using MOVIETICKETBOOKING.Models;

namespace MOVIETICKETBOOKING.Services;

public class DataService
{
    public List<Movie> LoadMovies()
    {
        List<Movie> movies = new();

        string path =
            Path.Combine("Data", "movies.txt");

        foreach (string line in File.ReadAllLines(path))
        {
            string[] data = line.Split('|');

            movies.Add(new Movie
            {
                MovieId = Convert.ToInt32(data[0]),
                MovieName = data[1],
                Language = data[2],
                Duration = Convert.ToInt32(data[3]),
                TicketPrice = Convert.ToDecimal(data[4])
            });
        }

        return movies;
    }

    public List<Theater> LoadTheaters()
    {
        List<Theater> theaters = new();

        string path =
            Path.Combine("Data", "theaters.txt");

        foreach (string line in File.ReadAllLines(path))
        {
            string[] data = line.Split('|');

            theaters.Add(new Theater
            {
                TheaterId = Convert.ToInt32(data[0]),
                TheaterName = data[1],
                Location = data[2]
            });
        }

        return theaters;
    }

    public List<Show> LoadShows()
    {
        List<Show> shows = new();

        string path =
            Path.Combine("Data", "shows.txt");

        foreach (string line in File.ReadAllLines(path))
        {
            string[] data = line.Split('|');

            shows.Add(new Show
            {
                ShowId = Convert.ToInt32(data[0]),
                MovieId = Convert.ToInt32(data[1]),
                TheaterId = Convert.ToInt32(data[2]),
                ShowTime = data[3]
            });
        }

        return shows;
    }

    public List<Customers> LoadCustomers()
    {
        List<Customers> customers = new();

        string path =
            Path.Combine("Data", "customers.txt");

        foreach (string line in File.ReadAllLines(path))
        {
            string[] data = line.Split('|');

            customers.Add(new Customers
            {
                CustomerId = Convert.ToInt32(data[0]),
                CustomerName = data[1],
                WalletBalance = Convert.ToDecimal(data[2])
            });
        }

        return customers;
    }
}