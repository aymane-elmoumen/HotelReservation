using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data;
using HotelReservation.Services;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Tests;

public class HotelTests
{
    private static HotelDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<HotelDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new HotelDbContext(options);
    }

[Fact]
    public void PooHeritageEtPolymorphisme_FonctionneConformementAuCours()
    {
        Personne client = new Client("Benali", "Sara", "sara@mail.com", "0600112233", "Rabat", "CIN1");
        Personne employe = new Employe("Ait", "Aymane", "aymane@hotel.ma", "0600445566", "EMP1", "Admin", RoleEmploye.Admin, 10000m);

Assert.Equal("Client", client.ObtenirRole());
        Assert.Equal("Administrateur", employe.ObtenirRole());

IAffichable[] affichables = { client, employe };
        Assert.Contains("Sara Benali", affichables[0].Afficher());
        Assert.Contains("EMP1", affichables[1].Afficher());

var copie = new Client((Client)client);
        Assert.Equal(client, copie);

Assert.Throws<HotelException>(() => ((Employe)employe).Salaire = -500m);
    }

[Fact]
    public async Task AuthAndAvailabilityAndPagination_WorkCorrectly()
    {
        await using var ctx = CreateInMemoryContext();
        var tempLogDir = Path.Combine(Path.GetTempPath(), "HotelLogs_" + Guid.NewGuid().ToString("N"));
        var logger = new FileLoggerService(tempLogDir);
        var auth = new AuthService(ctx, logger);

await DbInitializer.EnsureCreatedAndSeedAsync(ctx, auth.HashPassword);

var admin = await auth.AuthenticateEmployeAsync("admin@hotel.ma", "Admin123!");
        Assert.NotNull(admin);
        Assert.Equal(RoleEmploye.Admin, admin!.Role);

var client = await auth.AuthenticateClientAsync("client@hotel.ma", "Client123!");
        Assert.NotNull(client);

var data = new HotelDataService(ctx);
        var paged = await data.GetChambresPagedAsync(new QueryParameters { PageNumber = 1, PageSize = 5 });
        Assert.Equal(5, paged.Items.Count);
        Assert.True(paged.TotalCount >= 9);

var today = DateTime.Today;
        var res = await ctx.Reservations.FirstAsync();
        bool dispoPendantResa = await data.IsChambreDisponibleAsync(res.ChambreId, res.DateArrivee, res.DateDepart);
        Assert.False(dispoPendantResa);

bool dispoApresResa = await data.IsChambreDisponibleAsync(res.ChambreId, res.DateDepart.AddDays(1), res.DateDepart.AddDays(3));
        Assert.True(dispoApresResa);

Directory.Delete(tempLogDir, true);
    }

[Fact]
    public async Task QrCode_Pdf_Email_ExcelCsv_And_Logger_WorkEndToEnd()
    {
        await using var ctx = CreateInMemoryContext();
        var tempRoot = Path.Combine(Path.GetTempPath(), "HotelTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

try
        {
            var logger = new FileLoggerService(Path.Combine(tempRoot, "logs"));
            var auth = new AuthService(ctx, logger);
            await DbInitializer.EnsureCreatedAndSeedAsync(ctx, auth.HashPassword);

var res = await ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre)
                .Include(r => r.Paiements)
                .FirstAsync();

var qrService = new QrCodeService();
            var payload = qrService.BuildReservationQrPayload(res);
            var qrBytes = qrService.GenerateQrCodePng(payload);
            Assert.True(qrBytes.Length > 100);

var pdfService = new PdfReservationService();
            var pdfBytes = pdfService.GenerateReservationVoucherPdf(res, qrBytes);
            Assert.True(pdfBytes.Length > 1000);
            Assert.Equal((byte)'%', pdfBytes[0]);
            Assert.Equal((byte)'P', pdfBytes[1]);
            Assert.Equal((byte)'D', pdfBytes[2]);
            Assert.Equal((byte)'F', pdfBytes[3]);

var outbox = Path.Combine(tempRoot, "outbox");
            var emailService = new EmailService(new EmailSettings { UseLocalOutboxFallback = true }, logger, outbox);
            await emailService.SendReservationConfirmationAsync(res, pdfBytes);
            Assert.Single(Directory.GetFiles(outbox, "*.eml"));

var excelCsv = new ExcelCsvService(ctx, auth, logger);
            var clients = await ctx.Clients.ToListAsync();
            var xlsxPath = Path.Combine(tempRoot, "clients.xlsx");
            var csvPath = Path.Combine(tempRoot, "clients.csv");

await excelCsv.ExportClientsToExcelAsync(clients, xlsxPath);
            await excelCsv.ExportClientsToCsvAsync(clients, csvPath);
            Assert.True(File.Exists(xlsxPath));
            Assert.True(File.Exists(csvPath));

var importTestCsv = Path.Combine(tempRoot, "new_clients.csv");
            await File.WriteAllTextAsync(importTestCsv, "Nom;Prenom;Email;Telephone;Adresse;PieceIdentite\nIdrissi;Nadia;nadia.idrissi@mail.com;0699887766;Fes;GH998877\n");
            var importRes = await excelCsv.ImportClientsFromCsvAsync(importTestCsv);
            Assert.Equal(1, importRes.ImportedCount);

var logs = await logger.ReadRecentLogsAsync();
            Assert.NotEmpty(logs);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
                Directory.Delete(tempRoot, true);
        }
    }
}
