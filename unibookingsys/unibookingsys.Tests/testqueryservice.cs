using unibookingsys.Enums;
using unibookingsys.Models;
using unibookingsys.Services;

namespace unibookingsys.Tests
{
    public class RoomQueryServiceTests
    {
        private static List<Room> CreateSampleRooms()
        {
            return new List<Room>
            {
                new LectureTheatre("LT101", "David Goldman", 120, true, true, true),
                new SeminarRoom("PH112", "Prospect Building", 18, false, true),
                new ComputerLab("CS305", "Sir Tom Cowie", 35, true, 35),
                new SeminarRoom("DG204", "David Goldman", 28, true, true)
            };
        }

        [Fact]
        public void SearchByBuilding_ReturnsMatchingRooms_IgnoringCase()
        {
            var queryService = new RoomQueryService();
            List<Room> rooms = CreateSampleRooms();

            List<Room> results = queryService.SearchByBuilding(rooms, "david goldman");

            Assert.Equal(2, results.Count);
            Assert.All(results, r => Assert.Equal("David Goldman", r.Building));
        }

        [Fact]
        public void SortRooms_ByCapacityAscending_OrdersRoomsFromSmallestToLargest()
        {
            var queryService = new RoomQueryService();
            List<Room> rooms = CreateSampleRooms();

            List<Room> sorted = queryService.SortRooms(rooms, RoomSortCriteria.BY_CAPACITY, ascending: true);

            Assert.Equal(new[] { 18, 28, 35, 120 }, sorted.Select(r => r.Capacity).ToArray());
        }
    }
}