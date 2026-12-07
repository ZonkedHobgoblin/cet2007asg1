using System.Text.Json;
using unibookingsys.Interfaces;
using unibookingsys.Models;

namespace unibookingsys.Services
{
    public class JsonDataRepository : IDataRepository
    {
        private readonly string _roomsFilePath;
        private readonly string _bookingsFilePath;
        private readonly ILogService _logService;
        private readonly JsonSerializerOptions _jsonOptions;

        public JsonDataRepository(string roomsFilePath, string bookingsFilePath, ILogService logService)
        {
            _roomsFilePath = roomsFilePath;
            _bookingsFilePath = bookingsFilePath;
            _logService = logService;
            _jsonOptions = new JsonSerializerOptions { WriteIndented = true, PropertyNameCaseInsensitive = true };
        }

        public List<Room> LoadRooms()
        {
            string roomFilePathFix = _roomsFilePath; // possibly stupid and pointless hack to fix var issue (not declared when its declared???)
            if (!File.Exists(_roomsFilePath))
            {
                _logService.LogError($"Rooms file not found: {_roomsFilePath}.");
                Console.WriteLine($"Warning: Rooms file not found at '{_roomsFilePath}");
                return new List<Room>();
            }

            try
            {
                string json = File.ReadAllText(roomFilePathFix); // <<< the var culprit in question
                List<Room>? _roomsFilePath = JsonSerializer.Deserialize<List<Room>>(json, _jsonOptions);
                List<Room> validRooms = _roomsFilePath ?? new List<Room>();

                _logService.LogInfo($"Loaded {validRooms.Count} room(s) from '{_roomsFilePath}'.");
                return validRooms;
            }
            catch (JsonException ex)
            {
                _logService.LogError($"JSON parsing error in '{_roomsFilePath}': {ex.Message}");
                Console.WriteLine("Error: Failed to parse rooms data. Please check the JSON file.");
                return new List<Room>();
            }
            catch (Exception ex) when (ex is IOException or ArgumentException)
            {
                _logService.LogError($"Failed to load rooms from '{_roomsFilePath}': {ex.Message}");
                Console.WriteLine("Error: Failed to load rooms data. Please check the file.");
                return new List<Room>();
            }
        }

        public List<Booking> LoadBookings()
        {
            if (!File.Exists(_bookingsFilePath))
            {
                _logService.LogWarning($"Bookings file not found: {_bookingsFilePath}.");
                return new List<Booking>();
            }

            try
            {
                string json = File.ReadAllText(_bookingsFilePath);
                List<Booking>? bookings = JsonSerializer.Deserialize<List<Booking>>(json, _jsonOptions);
                List<Booking> validBookings = bookings ?? new List<Booking>();

                _logService.LogInfo($"Loaded {validBookings.Count} booking(s) from '{_bookingsFilePath}'.");
                return validBookings;
            }

            catch (JsonException ex)
            {
                _logService.LogError($"JSON parsing error in '{_bookingsFilePath}': {ex.Message}");
                Console.WriteLine("Error: Unable to read bookings data. Please check the JSON file.");
                return new List<Booking>();
            }
            catch (Exception ex) when (ex is IOException or ArgumentException)
            {
                _logService.LogError($"Failed to load bookings from '{_bookingsFilePath}': {ex.Message}");
                Console.WriteLine("Error: Unable to read bookings data. Please check the file.");
                return new List<Booking>();
            }
        }

        public void SaveBookings(List<Booking> bookings)
        {
            try
            {
                string? directory = Path.GetDirectoryName(_bookingsFilePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string json = JsonSerializer.Serialize(bookings, _jsonOptions);
                File.WriteAllText(_bookingsFilePath, json);
                _logService.LogInfo($"Saved {bookings.Count} booking(s) to '{_bookingsFilePath}'.");
            }
            catch (IOException ex)
            {
                _logService.LogError($"Failed to save bookings to '{_bookingsFilePath}': {ex.Message}");
                throw new IOException("Could not save bookings to file.", ex);
            }
        }
    }
}