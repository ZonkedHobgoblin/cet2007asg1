using unibookingsys.Models;

namespace unibookingsys.Interfaces
{
    public interface ILogService
    {
        void LogInfo(string message);
        void LongWarning(string message);
        void LogError(string message);
    }
}