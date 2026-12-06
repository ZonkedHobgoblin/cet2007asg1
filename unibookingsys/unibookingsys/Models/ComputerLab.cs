using System.Text.Json.Serialization;
using unibookingsys.Enums;

namespace unibookingsys.Models
{
    public class ComputerLab : Room
    {
        public int WorkstationCount { get; private set; }

        [JsonConstructor]
        public ComputerLab(
            string roomCode,
            string building,
            int capacity,
            bool hasProjector,
            int workstationCount)
            : base(roomCode, building, capacity, hasProjector)
        {
            if (workstationCount < 0)
                throw new ArgumentException("Workstation count cannot be negative.", nameof(workstationCount));

            WorkstationCount = workstationCount;
        }

        public override string GetRoomType() => "Computer Lab";
        public override bool IsSuitableFor(int requiredCapacity, SessionType sessionType)
        {
            if (!base.IsSuitableFor(requiredCapacity, sessionType))
                return false;

            return sessionType == SessionType.LAB && WorkstationCount >= requiredCapacity;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Workstations: {WorkstationCount}";
        }


    }
}