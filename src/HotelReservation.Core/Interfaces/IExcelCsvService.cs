using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public class ImportResult
{
    public int ImportedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> Messages { get; set; } = new();
}

public interface IExcelCsvService
{
    Task ExportClientsToCsvAsync(IEnumerable<Client> clients, string filePath);
    Task ExportClientsToExcelAsync(IEnumerable<Client> clients, string filePath);

Task ExportReservationsToCsvAsync(IEnumerable<Reservation> reservations, string filePath);
    Task ExportReservationsToExcelAsync(IEnumerable<Reservation> reservations, string filePath);

Task ExportChambresToCsvAsync(IEnumerable<Chambre> chambres, string filePath);
    Task ExportChambresToExcelAsync(IEnumerable<Chambre> chambres, string filePath);

Task<ImportResult> ImportClientsFromCsvAsync(string filePath);
    Task<ImportResult> ImportClientsFromExcelAsync(string filePath);
}
