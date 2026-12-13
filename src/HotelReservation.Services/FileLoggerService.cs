using System.Text;
using HotelReservation.Core.Interfaces;

namespace HotelReservation.Services;

public sealed class FileLoggerService : ILoggerService
{
    private readonly string _logsDirectory;
    private static readonly SemaphoreSlim _semaphore = new(1, 1);

public FileLoggerService(string? logsDirectory = null)
    {
        _logsDirectory = string.IsNullOrWhiteSpace(logsDirectory)
            ? AppPaths.LogsDir
            : logsDirectory;
        Directory.CreateDirectory(_logsDirectory);
    }

public string GetLogsDirectory() => _logsDirectory;

public Task LogInfoAsync(string source, string message)
        => WriteEntryAsync("INFO", source, message);

public Task LogWarningAsync(string source, string message)
        => WriteEntryAsync("WARN", source, message);

public Task LogErrorAsync(string source, string message, Exception? ex = null)
    {
        var fullMessage = ex == null ? message : $"{message} | Exception: {ex.GetType().Name}: {ex.Message}";
        return WriteEntryAsync("ERROR", source, fullMessage);
    }

private async Task WriteEntryAsync(string level, string source, string message)
    {
        var filePath = Path.Combine(_logsDirectory, $"hotel-{DateTime.Now:yyyy-MM-dd}.log");
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] [{source}] {message}{Environment.NewLine}";

await _semaphore.WaitAsync();
        try
        {
            await File.AppendAllTextAsync(filePath, line, Encoding.UTF8);
        }
        finally
        {
            _semaphore.Release();
        }
    }

public async Task<List<string>> ReadRecentLogsAsync(int maxLines = 200)
    {
        if (!Directory.Exists(_logsDirectory))
            return new List<string>();

var latestFile = Directory.GetFiles(_logsDirectory, "hotel-*.log")
            .OrderByDescending(f => f)
            .FirstOrDefault();

if (latestFile == null || !File.Exists(latestFile))
            return new List<string>();

await _semaphore.WaitAsync();
        try
        {
            var lines = await File.ReadAllLinesAsync(latestFile, Encoding.UTF8);
            return lines.TakeLast(maxLines).Reverse().ToList();
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
