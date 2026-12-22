using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data;
using HotelReservation.Services;
using Microsoft.Extensions.Configuration;

namespace HotelReservation.BackOffice;

public static class AppServices
{
    public static string ConnectionString { get; private set; } = HotelDbContextFactory.DefaultMySqlConnectionString;
    public static EmailSettings EmailConfig { get; private set; } = new();
    public static ILoggerService Logger { get; private set; } = new FileLoggerService();
    public static IQrCodeService QrCodeService { get; } = new QrCodeService();
    public static IPdfService PdfService { get; } = new PdfReservationService();
    public static Employe? CurrentEmploye { get; set; }

    public static void Initialize()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();

        var conn = config.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(conn))
            ConnectionString = conn;

        var emailSection = config.GetSection("EmailSettings");
        if (emailSection.Exists())
        {
            EmailConfig = new EmailSettings
            {
                SmtpHost = emailSection["SmtpHost"] ?? string.Empty,
                SmtpPort = int.TryParse(emailSection["SmtpPort"], out var port) ? port : 587,
                EnableSsl = !bool.TryParse(emailSection["EnableSsl"], out var ssl) || ssl,
                Username = emailSection["Username"] ?? string.Empty,
                Password = emailSection["Password"] ?? string.Empty,
                FromEmail = emailSection["FromEmail"] ?? "noreply@hotel-atlas.ma",
                FromName = emailSection["FromName"] ?? "Hôtel Atlas Royal",
                UseLocalOutboxFallback = !bool.TryParse(emailSection["UseLocalOutboxFallback"], out var fb) || fb
            };
        }

        Logger = new FileLoggerService();
    }

    public static void SaveEmailSettings(EmailSettings updated)
    {
        EmailConfig = updated;

        var targets = new List<string>
        {
            Path.Combine(AppContext.BaseDirectory, "appsettings.json")
        };

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            var bo = Path.Combine(dir.FullName, "src", "HotelReservation.BackOffice", "appsettings.json");
            var fo = Path.Combine(dir.FullName, "src", "HotelReservation.FrontOffice", "appsettings.json");
            if (File.Exists(bo)) targets.Add(bo);
            if (File.Exists(fo)) targets.Add(fo);
            dir = dir.Parent;
        }

        foreach (var path in targets.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                var root = File.Exists(path)
                    ? JsonNode.Parse(File.ReadAllText(path))?.AsObject() ?? new JsonObject()
                    : new JsonObject();

                root["EmailSettings"] = JsonSerializer.SerializeToNode(updated);
                File.WriteAllText(path, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // Ignore read-only or inaccessible copies
            }
        }
    }

    public static HotelDbContext CreateDbContext() => HotelDbContextFactory.Create(ConnectionString);
    public static HotelDataService CreateDataService(HotelDbContext ctx) => new(ctx);
    public static IAuthService CreateAuthService(HotelDbContext ctx) => new AuthService(ctx, Logger);
    public static IEmailService CreateEmailService() => new EmailService(EmailConfig, Logger);
    public static EmailService CreateConcreteEmailService() => new(EmailConfig, Logger);
    public static IExcelCsvService CreateExcelCsvService(HotelDbContext ctx) => new ExcelCsvService(ctx, CreateAuthService(ctx), Logger);
    public static AlerteService CreateAlerteService(HotelDbContext ctx) => new(ctx);
}
