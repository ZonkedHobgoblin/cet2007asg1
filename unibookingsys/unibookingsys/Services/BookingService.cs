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

        public List<Room> FindSuitableRooms(int minCapacity, DateOnly date, TimeOnly start, TimeOnly end)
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
    }
}