using System.Security.Cryptography.X509Certificates;
using System.Text.Json.Serialization;
using unibookingsys.Enums;

namespace unibookingsys.Models
{
    public class Booking
    {
        public string BookingID { get; private set; }
        public string RoomCode { get; private set; }
        public string StaffName { get; private set; }
        public string ModuleCode { get; private set; }
        public DateOnly Date { get; private set; }
        public TimeOnly StartTime { get; private set; }
        public TimeOnly EndTime { get; private set; }

        [JsonConstructor]
        public Booking(
            string bookingID,
            string roomCode,
            string staffName,
            string moduleCode,
            DateOnly date,
            TimeOnly startTime,
            TimeOnly endTime)
        {
            if (string.IsNullOrWhiteSpace(bookingID))
                throw new ArgumentException("Booking ID cannot be empty.", nameof(bookingID));
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be empty.", nameof(roomCode));
            if (string.IsNullOrWhiteSpace(staffName))
                throw new ArgumentException("Staff name cannot be empty.", nameof(staffName));
            if (string.IsNullOrWhiteSpace(moduleCode))
                throw new ArgumentException("Module code cannot be empty.", nameof(moduleCode));
            if (endTime <= startTime)
                throw new ArgumentException("End time must be after start time.", nameof(endTime));
            BookingID = bookingID.Trim();
            RoomCode = roomCode.Trim().ToUpperInvariant();
            StaffName = staffName.Trim();
            ModuleCode = moduleCode.Trim().ToUpperInvariant();
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
        }

        public bool OverlapsWith(DateOnly date, TimeOnly start, TimeOnly end)
        {
            if (Date != date)
                return false;

            return start < EndTime && end > StartTime;
        }

        public override string ToString()
        {
            return $"[{BookingID}] Room: {RoomCode} | Staff: {StaffName} | Module: {ModuleCode} | Date: {Date:dd-MM-yyyy} {StartTime}-{EndTime}";
        }
    }
}