using System.Text.Json.Serialization;
using unibookingsys.Enums;

namespace unibookingsys.Models
{
    public class SeminarRoom : Room
    {
        public bool HasWhiteboard { get; private set; }

        [JsonConstructor]
        public SeminarRoom(
            string roomCode,
            string building,
            int capacity,
            bool hasProjector,
            bool hasWhiteboard)
            : base(roomCode, building, capacity, hasWhiteboard)
        {
            HasWhiteboard = hasWhiteboard;
        }

        public override string GetRoomType() => "Seminar Room";
        public override bool IsSuitableFor(int requiredCapacity, SessionType sessionType)
        {
            if (!base.IsSuitableFor(requiredCapacity, sessionType))
                return false;

            return sessionType == SessionType.SEMINAR;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | HasWhiteboard: {(HasWhiteboard ? "Yes" : "No")}";
        }


    }
}