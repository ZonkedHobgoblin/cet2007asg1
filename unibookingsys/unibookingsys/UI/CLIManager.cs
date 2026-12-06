using unibookingsys.Models;
using unibookingsys.Interfaces;
using unibookingsys.Services;
using unibookingsys.Enums;

namespace unibookingsys.UI
{
    public class CLIManager
    {
        private readonly BookingService _bookingService;
        private readonly RoomQueryService _roomQueryService;
        private readonly ILogService _logService;

        public CLIManager(BookingService bookingService, RoomQueryService roomQueryService, ILogService logService)
        {
            _bookingService = bookingService;
            _roomQueryService = roomQueryService;
            _logService = logService;
        }

        public void Run()
        {
            _logService.LogInfo("Started Uni Booking System");
            _bookingService.LoadData();

            bool running = true;
            while (running)
            {
                DisplayMenu();
                Console.Write("Select an option: ");
                string? choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        HandleViewRooms();
                        break;
                    case "2":
                        HandleCheckSuitability();
                        break;
                    case "3":
                        HandleCreateBooking();
                        break;
                    case "4":
                        HandleSearchRooms();
                        break;
                    case "5":
                        HandleSortRooms();
                        break;
                    case "6":
                        HandleViewBookings();
                        break;
                    case "0":
                        running = false;
                        _logService.LogInfo("Exiting Uni Booking System");
                        Console.WriteLine("Exiting Uni Booking System. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }


    }
}