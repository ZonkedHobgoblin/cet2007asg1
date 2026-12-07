using unibookingsys.Interfaces;
using unibookingsys.Models;

namespace UniversityRoomBooking.Tests
{
    public class FakeLogService : ILogService
    {
        public List<string> Entries { get; } = new List<string>();

        public void LogInfo(string message) => Entries.Add($"INFO: {message}");
        public void LogWarning(string message) => Entries.Add($"WARN: {message}");
        public void LogError(string message) => Entries.Add($"ERROR: {message}");
    }

    public class FakeDataRepository : IDataRepository
    {
        private readonly List<Room> _rooms;
        private List<Booking> _bookings;
        public int SaveCallCount { get; private set; }

        public FakeDataRepository(List<Room> rooms, List<Booking>? bookings = null)
        {
            _rooms = rooms;
            _bookings = bookings ?? new List<Booking>();
        }

        public List<Room> LoadRooms() => new List<Room>(_rooms);

        public List<Booking> LoadBookings() => new List<Booking>(_bookings);

        public void SaveBookings(List<Booking> bookings)
        {
            _bookings = new List<Booking>(bookings);
            SaveCallCount++;
        }
    }
}