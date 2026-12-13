using HotelReservation.Core.Interfaces;
using HotelReservation.Data;
using HotelReservation.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? HotelDbContextFactory.DefaultMySqlConnectionString;

builder.Services.AddDbContext<HotelDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddScoped<HotelDataService>();
builder.Services.AddSingleton<ILoggerService>(_ => new FileLoggerService());
builder.Services.AddSingleton<IQrCodeService, QrCodeService>();
builder.Services.AddSingleton<IPdfService, PdfReservationService>();

var emailSection = builder.Configuration.GetSection("EmailSettings");
var emailSettings = new EmailSettings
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
builder.Services.AddSingleton(emailSettings);
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerService>();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<HotelDbContext>();
        var auth = scope.ServiceProvider.GetRequiredService<IAuthService>();
        await DbInitializer.EnsureCreatedAndSeedAsync(db, auth.HashPassword);
        await logger.LogInfoAsync("FrontOffice", "Application ASP.NET Core MVC démarrée et base MySQL initialisée.");
    }
    catch (Exception ex)
    {
        await logger.LogErrorAsync("FrontOffice", "MySQL indisponible au démarrage FrontOffice", ex);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(AppPaths.ImagesDir),
    RequestPath = "/shared-images"
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
