namespace HotelReservation.Core.Interfaces;

public interface ILoggerService
{
    Task LogInfoAsync(string source, string message);
    Task LogWarningAsync(string source, string message);
    Task LogErrorAsync(string source, string message, Exception? ex = null);
    Task<List<string>> ReadRecentLogsAsync(int maxLines = 200);
    string GetLogsDirectory();
}
