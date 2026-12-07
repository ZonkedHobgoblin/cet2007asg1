using unibookingsys.Models;
using unibookingsys.Interfaces;
using unibookingsys.Enums;

namespace unibookingsys.Services
{
    public class BookingService
    {
        private readonly IDataRepository _repository;
        private readonly ILogService _logService;
        private List<Room> _rooms;
        private List<Booking> _bookings;

        public BookingService(IDataRepository repository, ILogService logService)
        {
            _repository = repository;
            _logService = logService;
            _rooms = _repository.LoadRooms();
            _bookings = _repository.LoadBookings();
        }

        public void LoadData()
        {
            _rooms = _repository.LoadRooms();
            _bookings = _repository.LoadBookings();
        }

        public List<Room> GetAllRooms() => new List<Room>(_rooms);
        public List<Booking> GetAllBookings() => new List<Booking>(_bookings);
        public bool IsRoomAvailable(string roomCode, DateOnly date, TimeOnly start, TimeOnly end)
        {
            foreach (Booking existing in _bookings)
            {
                if (existing.RoomCode.Equals(roomCode, StringComparison.OrdinalIgnoreCase)
                    && existing.OverlapsWith(date, start, end))
                {
                    return false;
                }
            }
            return true;
        }

        public List<Room> FindSuitableRooms(int minCapacity, SessionType type, DateOnly date, TimeOnly start, TimeOnly end)
        {
            if (minCapacity <= 0)
                throw new ArgumentException("Minimum capacity must be greater than zero.", nameof(minCapacity));
            if (start >= end)
                throw new ArgumentException("Start time must be earlier than end time.");

            List<Room> suitableRooms = new List<Room>();
            foreach (Room room in _rooms)
            {
                if (room.IsSuitableFor(minCapacity, type)
                    && IsRoomAvailable(room.RoomCode, date, start, end))
                {
                    suitableRooms.Add(room);
                }
            }
            _logService.LogInfo($"Found {suitableRooms.Count} suitable room(s) for capacity {minCapacity} on {date} from {start} to {end}.");
            return suitableRooms;
        }

        public Booking CreateBooking(
            string roomCode,
            string staff,
            string module,
            int requiredCapacity,
            SessionType sessionType,
            DateOnly date,
            TimeOnly start,
            TimeOnly end)
        {
            Room? targetRoom = FindRoomByExactCode(roomCode); // todo i think
            if (targetRoom == null)
            {
                _logService.LogWarning($"Booking rejected: Room '{roomCode}' does not exist.");
                throw new ArgumentException($"Room '{roomCode}' does not exist.", nameof(roomCode));
            }

            if (!targetRoom.IsSuitableFor(requiredCapacity, sessionType))
            {
                _logService.LogWarning($"Booking rejected: Room '{targetRoom.RoomCode}' is not suitable for {requiredCapacity} students ({sessionType}).");
                throw new InvalidOperationException("Selected room does not meet the capacity or session type requirements.");
            }

            if (end <= start)
            {
                _logService.LogWarning($"Booking Rejected: Invalid time ranges {start:HH:mm} - {end:HH:mm}");
                throw new ArgumentException("End time must be later than start time.");
            }

            if (!IsRoomAvailable(targetRoom.RoomCode, date, start, end))
            {
                _logService.LogWarning($"Booking clash for room '{targetRoom.RoomCode}' on {date} from {start:HH:mm} to {end:HH:mm}");
                throw new InvalidOperationException("Selected room is not available for the specified time slot.");
            }

            string bookingId = GenerateNextBookingId(); // to do also
            Booking newBooking = new Booking(bookingId, targetRoom.RoomCode, staff, module, date, start, end);

            _bookings.Add(newBooking);
            _repository.SaveBookings(_bookings);
            _logService.LogInfo($"Created booking {newBooking.BookingID} for room '{newBooking.RoomCode}' by '{newBooking.StaffName}'");

            return newBooking;
        }

        private Room? FindRoomByExactCode(string roomCode)
        {
            foreach (Room room in _rooms)
            {
                if (room.RoomCode.Equals(roomCode.Trim(), StringComparison.OrdinalIgnoreCase))
                    return room;
            }
            return null;
        }

        private string GenerateNextBookingId()
        {
            int maxNumber = 0;
            foreach (Booking booking in _bookings)
            {
                if (booking.BookingID.StartsWith("BK-", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(booking.BookingID.Substring(3), out int num)
                    && num > maxNumber)
                {
                    maxNumber = num;
                }
            }
            return $"BK-{maxNumber + 1:D3}";
        }
    }
}