namespace HotelReservation.Services;

public static class AppPaths
{
    public static string GetSharedDataRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var candidate = Path.Combine(dir.FullName, "shared", "data");
            if (Directory.Exists(candidate))
                return candidate;

if (File.Exists(Path.Combine(dir.FullName, "HotelReservation.slnx"))
                || File.Exists(Path.Combine(dir.FullName, "HotelReservation.sln")))
            {
                Directory.CreateDirectory(candidate);
                return candidate;
            }

dir = dir.Parent;
        }

var fallback = Path.Combine(AppContext.BaseDirectory, "shared", "data");
        Directory.CreateDirectory(fallback);
        return fallback;
    }

public static string ImagesDir => EnsureSubDir("images");
    public static string PdfsDir => EnsureSubDir("pdfs");
    public static string LogsDir => EnsureSubDir("logs");
    public static string OutboxDir => EnsureSubDir("outbox");

private static string EnsureSubDir(string name)
    {
        var path = Path.Combine(GetSharedDataRoot(), name);
        Directory.CreateDirectory(path);
        return path;
    }
}
