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
            _jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        }
    }
}