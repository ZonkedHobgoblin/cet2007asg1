using unibookingsys.Models;
using unibookingsys.Enums;

namespace unibookingsys.Services
{
    public class RoomQueryService
    {
        public List<Room> SearchByCode(List<Room> rooms, string code)
        {
            List<Room> results = new List<Room>();
            if (string.IsNullOrWhiteSpace(code))
                return results;

            string query = code.Trim();
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].RoomCode.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(rooms[i]);
                }
            }
            return results;
        }

        public List<Room> SearchByBuilding(List<Room> rooms, string building)
        {
            List<Room> results = new List<Room>();
            if (string.IsNullOrWhiteSpace(building))
                return results;

            string query = building.Trim();
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].Building.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(rooms[i]);
                }
            }
            return results;
        }

        public List<Room> SearchByMinCapacity(List<Room> rooms, int minCapacity)
        {
            List<Room> results = new List<Room>();
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].Capacity >= minCapacity)
                {
                    results.Add(rooms[i]);
                }
            }
            return results;
        }

        public List<Room> SortRooms(List<Room> rooms, RoomSortCriteria criteria, bool ascending)
        {
            List<Room> sorted = new List<Room>(rooms);
            for (int i = 1; i < sorted.Count; i++)
            {
                Room current = sorted[i];
                int j = i - 1;

                while ( (j >= 0 && ShouldShift(sorted[j], current, criteria, ascending)))
                {
                    sorted[j + 1] = sorted[j];
                    j--;
                }
                sorted[j + 1] = current;
            }
            return sorted;
        }

        private bool ShouldShift(Room left, Room right, RoomSortCriteria criteria, bool ascending)
        {
            int comparison = CompareRooms(left, right, criteria);
            return ascending ? comparison > 0 : comparison < 0;
        }

        private int CompareRooms(Room a, Room b, RoomSortCriteria criteria)
        {
            return criteria switch
            {
                RoomSortCriteria.BY_CODE => string.Compare(a.RoomCode, b.RoomCode, StringComparison.OrdinalIgnoreCase),
                RoomSortCriteria.BY_BUILDING => string.Compare(a.Building, b.Building, StringComparison.OrdinalIgnoreCase),
                RoomSortCriteria.BY_CAPACITY => a.Capacity.CompareTo(b.Capacity),
                _ => 0
            };
        }
    }
}