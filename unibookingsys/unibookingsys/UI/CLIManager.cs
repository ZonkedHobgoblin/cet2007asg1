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
            int requiredCapacity = PromptPositiveInt("Required capacity: ");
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
            Console.WriteLine("--- Create a Room Booking ---");
            string roomCode = PromptNonEmptyString("Room code (e.g. CS101): ");
            string staff = PromptNonEmptyString("Staff name: ");
            string module = PromptNonEmptyString("Module name (e.g CET2000): ");
            int requiredCapacity = PromptPositiveInt("Number of students: ");
            SessionType sessionType = PromptSessionType();
            DateOnly date = PromptDate("Date (DD-MM-YYYY): ");
            TimeOnly start = PromptTime("Start Time (HH:MM): ");
            TimeOnly end = PromptTime("End Time (HH:MM): ");


            try
            {
                Booking newBooking = _bookingService.CreateBooking(roomCode, staff, module, requiredCapacity, sessionType, date, start, end);
                Console.WriteLine("\nBooking confirmed: ");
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

        private void HandleSearchRooms()
        {
            Console.WriteLine("--- Search Rooms ---");
            Console.WriteLine("1. By Room Code");
            Console.WriteLine("2. By Building");
            Console.WriteLine("3. By Minimum Capacity");
            Console.Write("Select search type: ");

            string? option = Console.ReadLine()?.Trim();
            List<Room> rooms = _bookingService.GetAllRooms();
            List<Room> results;

            switch (option)
            {
                case "1":
                    string code = PromptNonEmptyString("Enter room code (or partial code): ");
                    results = _roomQueryService.SearchByCode(rooms, code);
                    break;
                case "2":
                    string building = PromptNonEmptyString("Enter building name: ");
                    results = _roomQueryService.SearchByBuilding(rooms, building);
                    break;
                case "3":
                    int minCapacity = PromptPositiveInt("Enter minimum capacity: ");
                    results = _roomQueryService.SearchByMinCapacity(rooms, minCapacity);
                    break;
                default:
                    Console.WriteLine("Invalid search option.");
                    return;
            }

            PrintRooms(results, "Search Results");
        }

        private void HandleSortRooms()
        {
            Console.WriteLine("--- Sort Rooms ---");
            Console.WriteLine("1. By Room Code");
            Console.WriteLine("2. By Building");
            Console.WriteLine("3. By Capacity");
            Console.Write("Select sort option: ");


            RoomSortCriteria criteria;
            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    criteria = RoomSortCriteria.BY_CODE;
                    break;
                case "2":
                    criteria = RoomSortCriteria.BY_BUILDING;
                    break;
                case "3":
                    criteria = RoomSortCriteria.BY_CAPACITY;
                    break;
                default:
                    Console.WriteLine("Invalid sort option.");
                    return;
            }

            Console.Write("Sort Ascending? (y/n): ");
            bool ascending = !string.Equals(Console.ReadLine()?.Trim(), "n", StringComparison.OrdinalIgnoreCase);

            List<Room> sorted = _roomQueryService.SortRooms(_bookingService.GetAllRooms(), criteria, ascending);
            PrintRooms(sorted, $"Sorted Rooms ({criteria}, {(ascending ? "Ascending" : "Descending")})");
        }

        private void HandleViewBookings()
        {
            Console.WriteLine("--- View All Bookings ---");
            List<Booking> bookings = _bookingService.GetAllBookings();
            if (bookings.Count == 0)
            {
                Console.WriteLine("No bookings found.");
                return;
            }
            foreach (var booking in bookings)
            {
                Console.WriteLine(booking.ToString());
            }
        }

        private void PrintRooms(List<Room> rooms, string heading)
        {
            Console.WriteLine($"--- {heading} ({rooms.Count}) ---");
            if (rooms.Count == 0)
            {
                Console.WriteLine("No rooms found.");
                return;
            }

            foreach (Room room in rooms)
            {
                Console.WriteLine(room.ToString());
            }
        }

        private string PromptNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                if (!string.IsNullOrWhiteSpace(input))
                    return input;
                
                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        private int PromptPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value > 0)
                    return value;
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }

        private DateOnly PromptDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (DateOnly.TryParse(Console.ReadLine()?.Trim(), out DateOnly date))
                    return date;
                Console.WriteLine("Please enter a valid date in DD-MM-YYYY format.");
            }
        }

        private TimeOnly PromptTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (TimeOnly.TryParse(Console.ReadLine()?.Trim(), out TimeOnly time))
                    return time;
                Console.WriteLine("Please enter a valid time in HH:MM format.");
            }
        }

        private SessionType PromptSessionType()
        {
            while (true)
            {
                Console.Write("Session Type (1 = Lecture, 2 = Seminar, 3 = Lab): ");
                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        return SessionType.LECTURE;
                    case "2":
                        return SessionType.SEMINAR;
                    case "3":
                        return SessionType.LAB;
                    default:
                        Console.WriteLine("Invalid session type. Please enter 1, 2, or 3.");
                        break;
                }
            }
        }
    }
}