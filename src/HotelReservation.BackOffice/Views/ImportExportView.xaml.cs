using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace HotelReservation.BackOffice.Views;

public partial class ImportExportView : UserControl
{
    public ImportExportView()
    {
        InitializeComponent();
    }

private async void BtnExportClientsXlsx_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"clients_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Clients.OrderBy(c => c.Nom).ToListAsync();
        await AppServices.CreateExcelCsvService(ctx).ExportClientsToExcelAsync(list, dlg.FileName);
        TxtRapport.Text = $"Export Excel Clients terminé ({list.Count} lignes) :\n{dlg.FileName}";
    }

private async void BtnExportClientsCsv_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"clients_{DateTime.Now:yyyyMMdd}.csv" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Clients.OrderBy(c => c.Nom).ToListAsync();
        await AppServices.CreateExcelCsvService(ctx).ExportClientsToCsvAsync(list, dlg.FileName);
        TxtRapport.Text = $"Export CSV Clients terminé ({list.Count} lignes) :\n{dlg.FileName}";
    }

private async void BtnExportResXlsx_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"reservations_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Reservations.Include(r => r.Client).Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre).Include(r => r.Paiements).ToListAsync();
        await AppServices.CreateExcelCsvService(ctx).ExportReservationsToExcelAsync(list, dlg.FileName);
        TxtRapport.Text = $"Export Excel Réservations terminé ({list.Count} lignes) :\n{dlg.FileName}";
    }

private async void BtnExportResCsv_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"reservations_{DateTime.Now:yyyyMMdd}.csv" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Reservations.Include(r => r.Client).Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre).Include(r => r.Paiements).ToListAsync();
        await AppServices.CreateExcelCsvService(ctx).ExportReservationsToCsvAsync(list, dlg.FileName);
        TxtRapport.Text = $"Export CSV Réservations terminé ({list.Count} lignes) :\n{dlg.FileName}";
    }

private async void BtnExportChambresXlsx_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"chambres_{DateTime.Now:yyyyMMdd}.xlsx" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Chambres.Include(c => c.TypeChambre).OrderBy(c => c.Numero).ToListAsync();
        await AppServices.CreateExcelCsvService(ctx).ExportChambresToExcelAsync(list, dlg.FileName);
        TxtRapport.Text = $"Export Excel Chambres terminé ({list.Count} lignes) :\n{dlg.FileName}";
    }

private async void BtnExportChambresCsv_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog { Filter = "CSV|*.csv", FileName = $"chambres_{DateTime.Now:yyyyMMdd}.csv" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Chambres.Include(c => c.TypeChambre).OrderBy(c => c.Numero).ToListAsync();
        await AppServices.CreateExcelCsvService(ctx).ExportChambresToCsvAsync(list, dlg.FileName);
        TxtRapport.Text = $"Export CSV Chambres terminé ({list.Count} lignes) :\n{dlg.FileName}";
    }

private async void BtnImportClientsXlsx_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "Excel|*.xlsx" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var res = await AppServices.CreateExcelCsvService(ctx).ImportClientsFromExcelAsync(dlg.FileName);
        TxtRapport.Text = $"Import Excel : {res.ImportedCount} importé(s), {res.SkippedCount} ignoré(s).\n" + string.Join("\n", res.Messages);
    }

private async void BtnImportClientsCsv_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog { Filter = "CSV|*.csv" };
        if (dlg.ShowDialog() != true) return;
        await using var ctx = AppServices.CreateDbContext();
        var res = await AppServices.CreateExcelCsvService(ctx).ImportClientsFromCsvAsync(dlg.FileName);
        TxtRapport.Text = $"Import CSV : {res.ImportedCount} importé(s), {res.SkippedCount} ignoré(s).\n" + string.Join("\n", res.Messages);
    }
}
