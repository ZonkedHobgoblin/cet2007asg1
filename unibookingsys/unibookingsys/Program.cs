using unibookingsys.Interfaces;
using unibookingsys.Services;
using unibookingsys.UI;

namespace unibookingsys
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
            string roomsPath = Path.Combine(dataDir, "rooms.json");
            string bookingsPath = Path.Combine(dataDir, "bookings.json");
            string logPath = Path.Combine(dataDir, "system_log.txt");

            ILogService logService = new FileLogService(logPath);

            try
            {
                IDataRepository repository = new JsonDataRepository(roomsPath, bookingsPath, logService);
                BookingService bookingService = new BookingService(repository, logService);
                RoomQueryService queryService = new RoomQueryService();
                CLIManager cli = new CLIManager(bookingService, queryService, logService);

                cli.Run();
            }
            catch (Exception ex)
            {
                logService.LogError($"Unhandled fatal error: {ex}");
                Console.WriteLine($"A fatal error occured: {ex.Message}");
            }
        }
    }
}