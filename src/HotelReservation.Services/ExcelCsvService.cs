using System.Text;
using ClosedXML.Excel;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Services;

public sealed class ExcelCsvService : IExcelCsvService
{
    private readonly HotelDbContext _context;
    private readonly IAuthService _authService;
    private readonly ILoggerService _logger;

public ExcelCsvService(HotelDbContext context, IAuthService authService, ILoggerService logger)
    {
        _context = context;
        _authService = authService;
        _logger = logger;
    }

public async Task ExportClientsToCsvAsync(IEnumerable<Client> clients, string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Nom;Prenom;Email;Telephone;Adresse;PieceIdentite;PointsFidelite");
        foreach (var c in clients)
        {
            sb.AppendLine($"{c.Id};{EscapeCsv(c.Nom)};{EscapeCsv(c.Prenom)};{EscapeCsv(c.Email)};{EscapeCsv(c.Telephone)};{EscapeCsv(c.Adresse)};{EscapeCsv(c.NumeroPieceIdentite)};{c.PointsFidelite}");
        }
        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(true));
        await _logger.LogInfoAsync("ExcelCsvService", $"Export CSV clients -> {filePath}");
    }

public Task ExportClientsToExcelAsync(IEnumerable<Client> clients, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Clients");
        var headers = new[] { "Id", "Nom", "Prenom", "Email", "Telephone", "Adresse", "PieceIdentite", "PointsFidelite" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
        }

int row = 2;
        foreach (var c in clients)
        {
            ws.Cell(row, 1).Value = c.Id;
            ws.Cell(row, 2).Value = c.Nom;
            ws.Cell(row, 3).Value = c.Prenom;
            ws.Cell(row, 4).Value = c.Email;
            ws.Cell(row, 5).Value = c.Telephone;
            ws.Cell(row, 6).Value = c.Adresse;
            ws.Cell(row, 7).Value = c.NumeroPieceIdentite;
            ws.Cell(row, 8).Value = c.PointsFidelite;
            row++;
        }
        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
        return _logger.LogInfoAsync("ExcelCsvService", $"Export Excel clients -> {filePath}");
    }

public async Task ExportReservationsToCsvAsync(IEnumerable<Reservation> reservations, string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Reference;Client;Email;Chambre;TypeChambre;DateArrivee;DateDepart;Personnes;MontantTotal;MontantPaye;Statut");
        foreach (var r in reservations)
        {
            sb.AppendLine($"{EscapeCsv(r.Reference)};{EscapeCsv(r.Client?.NomComplet ?? "")};{EscapeCsv(r.Client?.Email ?? "")};{EscapeCsv(r.Chambre?.Numero ?? "")};{EscapeCsv(r.Chambre?.TypeChambre?.Nom ?? "")};{r.DateArrivee:yyyy-MM-dd};{r.DateDepart:yyyy-MM-dd};{r.NombrePersonnes};{r.MontantTotal:F2};{r.MontantPaye:F2};{r.Statut}");
        }
        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(true));
        await _logger.LogInfoAsync("ExcelCsvService", $"Export CSV réservations -> {filePath}");
    }

public Task ExportReservationsToExcelAsync(IEnumerable<Reservation> reservations, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Réservations");
        var headers = new[] { "Référence", "Client", "Email", "Chambre", "Type", "Arrivée", "Départ", "Personnes", "Montant Total", "Payé", "Statut" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
        }

int row = 2;
        foreach (var r in reservations)
        {
            ws.Cell(row, 1).Value = r.Reference;
            ws.Cell(row, 2).Value = r.Client?.NomComplet ?? "";
            ws.Cell(row, 3).Value = r.Client?.Email ?? "";
            ws.Cell(row, 4).Value = r.Chambre?.Numero ?? "";
            ws.Cell(row, 5).Value = r.Chambre?.TypeChambre?.Nom ?? "";
            ws.Cell(row, 6).Value = r.DateArrivee.ToString("yyyy-MM-dd");
            ws.Cell(row, 7).Value = r.DateDepart.ToString("yyyy-MM-dd");
            ws.Cell(row, 8).Value = r.NombrePersonnes;
            ws.Cell(row, 9).Value = r.MontantTotal;
            ws.Cell(row, 10).Value = r.MontantPaye;
            ws.Cell(row, 11).Value = r.Statut.ToString();
            row++;
        }
        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
        return _logger.LogInfoAsync("ExcelCsvService", $"Export Excel réservations -> {filePath}");
    }

public async Task ExportChambresToCsvAsync(IEnumerable<Chambre> chambres, string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id;Numero;Etage;TypeChambre;TarifParNuit;Statut;EstActive");
        foreach (var ch in chambres)
        {
            sb.AppendLine($"{ch.Id};{EscapeCsv(ch.Numero)};{ch.Etage};{EscapeCsv(ch.TypeChambre?.Nom ?? "")};{ch.TypeChambre?.TarifParNuit ?? 0:F2};{ch.Statut};{ch.EstActive}");
        }
        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(true));
        await _logger.LogInfoAsync("ExcelCsvService", $"Export CSV chambres -> {filePath}");
    }

public Task ExportChambresToExcelAsync(IEnumerable<Chambre> chambres, string filePath)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Chambres");
        var headers = new[] { "Id", "Numéro", "Étage", "Type", "Tarif/Nuit", "Statut", "Active" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
            ws.Cell(1, i + 1).Style.Font.Bold = true;
        }

int row = 2;
        foreach (var ch in chambres)
        {
            ws.Cell(row, 1).Value = ch.Id;
            ws.Cell(row, 2).Value = ch.Numero;
            ws.Cell(row, 3).Value = ch.Etage;
            ws.Cell(row, 4).Value = ch.TypeChambre?.Nom ?? "";
            ws.Cell(row, 5).Value = ch.TypeChambre?.TarifParNuit ?? 0m;
            ws.Cell(row, 6).Value = ch.Statut.ToString();
            ws.Cell(row, 7).Value = ch.EstActive ? "Oui" : "Non";
            row++;
        }
        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
        return _logger.LogInfoAsync("ExcelCsvService", $"Export Excel chambres -> {filePath}");
    }

public async Task<ImportResult> ImportClientsFromCsvAsync(string filePath)
    {
        var result = new ImportResult();
        var lines = await File.ReadAllLinesAsync(filePath, Encoding.UTF8);
        if (lines.Length <= 1)
        {
            result.Messages.Add("Le fichier CSV est vide ou ne contient que l'en-tête.");
            return result;
        }

char sep = lines[0].Contains(';') ? ';' : ',';
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

var cols = line.Split(sep);

int offset = (cols.Length >= 7 && int.TryParse(cols[0].Trim(), out _)) ? 1 : 0;
            if (cols.Length < offset + 3)
            {
                result.SkippedCount++;
                result.Messages.Add($"Ligne {i + 1} ignorée : colonnes insuffisantes.");
                continue;
            }

var nom = cols[offset].Trim();
            var prenom = cols[offset + 1].Trim();
            var email = cols[offset + 2].Trim().ToLowerInvariant();
            var tel = cols.Length > offset + 3 ? cols[offset + 3].Trim() : "";
            var adr = cols.Length > offset + 4 ? cols[offset + 4].Trim() : "";
            var cin = cols.Length > offset + 5 ? cols[offset + 5].Trim() : "";

await TryAddImportedClientAsync(nom, prenom, email, tel, adr, cin, i + 1, result);
        }

await _context.SaveChangesAsync();
        await _logger.LogInfoAsync("ExcelCsvService", $"Import CSV clients : {result.ImportedCount} importés, {result.SkippedCount} ignorés.");
        return result;
    }

public async Task<ImportResult> ImportClientsFromExcelAsync(string filePath)
    {
        var result = new ImportResult();
        using var wb = new XLWorkbook(filePath);
        var ws = wb.Worksheets.First();
        var lastRow = ws.LastRowUsed()?.RowNumber() ?? 1;

var firstHeader = ws.Cell(1, 1).GetString().Trim().ToLowerInvariant();
        int colOffset = firstHeader == "id" ? 1 : 0;

for (int r = 2; r <= lastRow; r++)
        {
            var nom = ws.Cell(r, 1 + colOffset).GetString().Trim();
            var prenom = ws.Cell(r, 2 + colOffset).GetString().Trim();
            var email = ws.Cell(r, 3 + colOffset).GetString().Trim().ToLowerInvariant();
            var tel = ws.Cell(r, 4 + colOffset).GetString().Trim();
            var adr = ws.Cell(r, 5 + colOffset).GetString().Trim();
            var cin = ws.Cell(r, 6 + colOffset).GetString().Trim();

if (string.IsNullOrWhiteSpace(nom) && string.IsNullOrWhiteSpace(email))
                continue;

await TryAddImportedClientAsync(nom, prenom, email, tel, adr, cin, r, result);
        }

await _context.SaveChangesAsync();
        await _logger.LogInfoAsync("ExcelCsvService", $"Import Excel clients : {result.ImportedCount} importés, {result.SkippedCount} ignorés.");
        return result;
    }

private async Task TryAddImportedClientAsync(
        string nom, string prenom, string email, string tel, string adr, string cin, int lineNum, ImportResult result)
    {
        try
        {
            if (await _context.Clients.AnyAsync(c => c.Email == email))
            {
                result.SkippedCount++;
                result.Messages.Add($"Ligne {lineNum} : email '{email}' déjà existant.");
                return;
            }

var client = new Client(nom, prenom, email, tel, adr, cin)
            {
                MotDePasseHash = _authService.HashPassword("Client123!")
            };
            await _context.Clients.AddAsync(client);
            result.ImportedCount++;
        }
        catch (Exception ex)
        {
            result.SkippedCount++;
            result.Messages.Add($"Ligne {lineNum} erreur : {ex.Message}");
        }
    }

private static string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.Replace(";", ",").Replace("\r", " ").Replace("\n", " ");
    }
}
