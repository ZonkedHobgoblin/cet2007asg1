using unibookingsys.Enums;
using unibookingsys.Models;

namespace unibookingsys.Tests
{
    public class ModelTests
    {
        [Fact]
        public void OverlapsWith_ReturnsTrue_WhenTimeSlotsOverlapOnSameDate()
        {
            var date = new DateOnly(2026, 12, 10);
            var booking = new Booking(
                "BK-001", "LT101", "Dr. Patel", "CET200",
                date, new TimeOnly(9, 0), new TimeOnly(11, 0));

            bool overlaps = booking.OverlapsWith(date, new TimeOnly(10, 0), new TimeOnly(12, 0));

            Assert.True(overlaps);
        }

        [Fact]
        public void OverlapsWith_ReturnsFalse_WhenBookingsAreBackToBack()
        {
            var date = new DateOnly(2026, 12, 10);
            var booking = new Booking(
                "BK-001", "LT101", "Dr. Patel", "CET200",
                date, new TimeOnly(9, 0), new TimeOnly(11, 0));

            bool overlaps = booking.OverlapsWith(date, new TimeOnly(11, 0), new TimeOnly(13, 0));

            Assert.False(overlaps);
        }

        [Fact]
        public void ComputerLab_IsSuitableFor_ReturnsFalse_WhenWorkstationsAreInsufficient()
        {
            Room lab = new ComputerLab("CS305", "Sir Tom Cowie", 35, true, workstationCount: 20);

            bool suitable = lab.IsSuitableFor(requiredCapacity: 25, SessionType.LAB);

            Assert.False(suitable);
        }
    }
}