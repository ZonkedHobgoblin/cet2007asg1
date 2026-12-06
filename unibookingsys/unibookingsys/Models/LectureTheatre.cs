using System.Text.Json.Serialization;
using unibookingsys.Enums;

namespace unibookingsys.Models
{
    public class LectureTheatre : Room
    {
        public bool HasTieredSeating { get; private set; }
        public bool HasMicrophone { get; private set; }

        [JsonConstructor]
        public LectureTheatre(
            string roomCode,
            string building,
            int capacity,
            bool hasProjector,
            bool hasTieredSeating,
            bool hasMicrophone)
            : base(roomCode, building, capacity, hasProjector)
        {
            HasTieredSeating = hasTieredSeating;
            HasMicrophone = hasMicrophone;
        }

        public override string GetRoomType() => "Lecture Theatre";
        public override bool IsSuitableFor(int requiredCapacity, SessionType sessionType)
        {
            if (!base.IsSuitableFor(requiredCapacity, sessionType))
                return false;

            return (sessionType == SessionType.LECTURE || sessionType == SessionType.SEMINAR)
                && HasProjector;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | HasTieredSeating: {(HasTieredSeating ? "Yes" : "No")} | HasMicrophone: {(HasMicrophone ? "Yes" : "No")}";
        }


    }
}