using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BackOffice.Views;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

private async Task LoadAsync()
    {
        try
        {
            await using var ctx = AppServices.CreateDbContext();
            var stats = await AppServices.CreateDataService(ctx).GetDashboardStatsAsync();

TxtOccupation.Text = $"{stats.TauxOccupationPourcent:N1} %";
            BarOccupation.Value = stats.TauxOccupationPourcent;
            TxtDetailChambres.Text = $"{stats.ChambresOccupees} occupées / {stats.TotalChambres} total ({stats.ChambresDisponibles} dispo, {stats.ChambresMaintenance} maint.)";

TxtCA.Text = $"{stats.ChiffreAffairesEncaisse:N2} MAD";
            TxtEnAttente.Text = $"Reste à encaisser : {stats.MontantEnAttente:N2} MAD";

TxtResActives.Text = $"{stats.ReservationsActives} / {stats.TotalReservations}";
            TxtArriveesDeparts.Text = $"Arrivées auj. : {stats.ArriveesAujourdhui} | Départs auj. : {stats.DepartsAujourdhui}";

TxtClients.Text = $"{stats.TotalClients} client(s)";
            TxtAlertes.Text = $"{stats.AlertesNonLues} alerte(s) non lue(s)";

GridTypesStats.ItemsSource = stats.RepartitionParType;
            GridAlertes.ItemsSource = await ctx.Alertes
                .OrderBy(a => a.EstLue)
                .ThenByDescending(a => a.DateCreation)
                .Take(10)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur chargement tableau de bord : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
    {
        await using var ctx = AppServices.CreateDbContext();
        await AppServices.CreateAlerteService(ctx).SynchroniserAlertesAutomatiquesAsync();
        await LoadAsync();
    }
}
