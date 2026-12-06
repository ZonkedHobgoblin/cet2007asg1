using unibookingsys.Models;

namespace unibookingsys.Interfaces
{
    public interface IDataRepository
    {
        List<Room> LoadRooms();
        List<Booking> LoadBookings();
        void SaveBookings(List<Booking> bookings);
    }
}