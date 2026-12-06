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

        private void DisplayMenu()
        {
            Console.WriteLine("\n=== University Booking System ===");
            Console.WriteLine("1. View Rooms");
            Console.WriteLine("2. Check Suitability");
            Console.WriteLine("3. Create Booking");
            Console.WriteLine("4. Search Rooms");
            Console.WriteLine("5. Sort Rooms");
            Console.WriteLine("6. View Bookings");
            Console.WriteLine("0. Exit");
            Console.WriteLine("=================================");
        }

        private void HandleViewRooms()
        {
            List<Room> rooms = _bookingService.GetAllRooms();
            PrintRooms(rooms, "All University Rooms"); // to do
        }

        private void HandleCheckSuitability()
        {
            Console.WriteLine("--- Check Room Suitability ---");
            int requiredCapacity = PromptPositiveInt("Rrequired capacity: ");
            SessionType sessionType = PromptSessionType();
            DateOnly date = PromptDate("Date (DD-MM-YYYY): ");
            TimeOnly start = PromptTime("Start Time (HH:MM): ");
            TimeOnly end = PromptTime("End Time (HH:MM): ");

            try
            {
                List<Room> suitable = _bookingService.FindSuitableRooms(requiredCapacity, sessionType, date, start, end);
                PrintRooms(suitable, "Suitable Available Rooms");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Validation Error: {ex.Message}");
            }
        }

        private void HandleCreateBooking()
        {
            ConsoleWriteLine("--- Create a Room Booking ---");
            string roomCode = PromptNonEmptyString("Room code (e.g. CS101): ");
            string staff = PromptNonEmptyString("Staff name: ");
            string module = PromptNonEmptyString("Module name (e.g CET2000): ");
            DateOnly date = PromptDate("Date (DD-MM-YYYY): ");
            TimeOnly start = PromptTime("Start Time (HH:MM): ");
            TimeOnly end = PromptTime("End Time (HH:MM): ");

            try
            {
                Booking newBooking = _bookingService.CreateBooking(roomCode, staff, module, date, start, end);
                Console.WriteLine("Booking confirmed: ");
                Console.WriteLine(newBooking.ToString());
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"\nValidation Error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\nBooking Error: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"\nFile Error: {ex.Message}");
            }
        }
    }
}