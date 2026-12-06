using System.Text.Json.Serialization;
using unibookingsys.Enums;

namespace unibookingsys.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(ComputerLab), "ComputerLab")]
    [JsonDerivedType(typeof(SeminarRoom), "SeminarRoom")]
    [JsonDerivedType(typeof(LectureTheatre), "LectureTheatre")]

    public abstract class Room
    {
        public string RoomCode { get; protected set; }
        public string Building { get; protected set; }
        public int Capacity { get; protected set; }
        public bool HasProjector { get; protected set; }

        protected Room(string roomCode, string building, int capacity, bool hasProjector)
        {
            if (string.IsNullOrWhiteSpace(roomCode))
                throw new ArgumentException("Room code cannot be null or empty.", nameof(roomCode));

            if (string.IsNullOrWhiteSpace(building))
                throw new ArgumentException("Building cannot be null or empty.", nameof(building));

            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            RoomCode = roomCode.Trim().ToUpperInvariant();
            Building = building.Trim();
            Capacity = capacity;
            HasProjector = hasProjector;

        }

        public abstract string GetRoomType();

        public virtual bool IsSuitableFor(int requiredCapacity, SessionType sessionType)
        {
            return Capacity >= requiredCapacity;
        }

        public override string ToString()
        {
            string projectorStatus = HasProjector ? "Yes" : "No";
            return $"[{RoomCode}]  {GetRoomType()} | Building: {Building} | Capacity: {Capacity} | Projector: {projectorStatus}";
        }
    }
}