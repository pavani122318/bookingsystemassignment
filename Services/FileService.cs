namespace MOVIETICKETBOOKING.Services;

public class FileService
{
    private readonly string _filePath;

    public FileService()
    {
        Directory.CreateDirectory("Bookings");

        _filePath = Path.Combine(
            "Bookings",
            "bookings.txt");

        if (!File.Exists(_filePath))
        {
            File.Create(_filePath).Close();
        }
    }

    public void SaveBooking(string booking)
    {
        File.AppendAllText(
            _filePath,
            booking + Environment.NewLine);
    }

    public void DisplayBookings()
    {
        Console.WriteLine();

        string content =
            File.ReadAllText(_filePath);

        if (string.IsNullOrWhiteSpace(content))
        {
            Console.WriteLine(
                "No Booking History Found");
            return;
        }

        Console.WriteLine(content);
    }
}