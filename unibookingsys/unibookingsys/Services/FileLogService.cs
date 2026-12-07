using unibookingsys.Interfaces;

namespace unibookingsys.Services
{
    public class FileLogService : ILogService
    {
        private readonly string _logFilePath;

        public FileLogService(string logFilePath)
        {
            _logFilePath = logFilePath;
        }

        public void LogInfo(string message) => WriteEntry("INFO", message);
        public void LogWarning(string message) => WriteEntry("WARNING", message);
        public void LogError(string message) => WriteEntry("ERROR", message);

        private void WriteEntry(string level, string message)
        {
            try
            {
                string? directory = Path.GetDirectoryName(_logFilePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string line = $"[{DateTime.Now:dd-mm-yyyy HH:mm:ss}] [{level}] {message}{Environment.NewLine}";
                File.AppendAllText(_logFilePath, line);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"[Log Warning] Unable to write to the log file: {ex.Message}");
            }
        }
    }
}