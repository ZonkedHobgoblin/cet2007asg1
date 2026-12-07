using unibookingsys.Models;
using unibookingsys.Services;
using unibookingsys.Tests;

namespace unibookingsys.Tests
{
    public class BookingServiceTests
    {
        private static (BookingService service, FakeDataRepository repo) CreateServiceWithSampleData()
        {
            var rooms = new List<Room>
            {
                new LectureTheatre("LT101", "David Goldman", 120, true, true, true),
                new SeminarRoom("DG204", "David Goldman", 28, true, true)
            };

            var existingBookings = new List<Booking>
            {
                new Booking(
                    "BK-001", "LT101", "Dr. Patel", "CET200",
                    new DateOnly(2026, 12, 10), new TimeOnly(9, 0), new TimeOnly(11, 0))
            };

            var repo = new FakeDataRepository(rooms, existingBookings);
            var logger = new FakeLogService();
            var service = new BookingService(repo, logger);
            service.LoadData();

            return (service, repo);
        }

        [Fact]
        public void CreateBooking_CreatesAndPersistsBooking_WhenSlotIsAvailable()
        {
            var (service, repo) = CreateServiceWithSampleData();

            Booking created = service.CreateBooking(
                "DG204", "Dr. Smith", "CET205", 5, Enums.SessionType.SEMINAR,
                new DateOnly(2026, 12, 10), new TimeOnly(10, 0), new TimeOnly(12, 0));

            Assert.Equal("BK-002", created.BookingID);
            Assert.Equal("DG204", created.RoomCode);
            Assert.Equal(2, service.GetAllBookings().Count);
            Assert.Equal(1, repo.SaveCallCount);
        }

        [Fact]
        public void CreateBooking_ThrowsInvalidOperationException_WhenTimeSlotClashes()
        {
            var (service, repo) = CreateServiceWithSampleData();

            Assert.Throws<InvalidOperationException>(() =>
                service.CreateBooking(
                    "LT101", "Dr. Jones", "CET201", 8, Enums.SessionType.SEMINAR,
                    new DateOnly(2026, 12, 10), new TimeOnly(10, 0), new TimeOnly(12, 0)));

            Assert.Equal(0, repo.SaveCallCount);
        }

        [Fact]
        public void CreateBooking_ThrowsArgumentException_WhenRoomDoesNotExist()
        {
            var (service, _) = CreateServiceWithSampleData();

            Assert.Throws<ArgumentException>(() =>
                service.CreateBooking(
                    "INVALID99", "Dr. Jones", "CET201", 10, Enums.SessionType.SEMINAR,
                    new DateOnly(2026, 12, 10), new TimeOnly(14, 0), new TimeOnly(15, 0)));
        }
    }
}