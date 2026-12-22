using System.Windows;
using HotelReservation.BackOffice.Views;

namespace HotelReservation.BackOffice;

public partial class MainWindow : Window
{
    private bool _isLoggingOut;

public MainWindow()
    {
        InitializeComponent();
        LblUserNom.Text = AppServices.CurrentEmploye?.NomComplet ?? "Administrateur";
        LblUserRole.Text = AppServices.CurrentEmploye?.ObtenirRole() ?? "Admin";
        LblDateJour.Text = DateTime.Now.ToString("dddd dd MMMM yyyy");

Closed += (_, _) =>
        {
            if (!_isLoggingOut)
                Application.Current.Shutdown();
        };

NavigateTo("Tableau de bord", new DashboardView());
        _ = RefreshAlertsBadgeAsync();
    }

public async Task RefreshAlertsBadgeAsync()
    {
        try
        {
            await using var ctx = AppServices.CreateDbContext();
            var stats = await AppServices.CreateDataService(ctx).GetDashboardStatsAsync();
            BtnNavAlertes.Content = stats.AlertesNonLues > 0
                ? $"🔔  Alertes ({stats.AlertesNonLues})"
                : "🔔  Alertes";
        }
        catch
        {

}
    }

private void NavigateTo(string titre, object view)
    {
        LblTitrePage.Text = titre;
        MainContent.Content = view;
        _ = RefreshAlertsBadgeAsync();
    }

private void NavDashboard_Click(object sender, RoutedEventArgs e) => NavigateTo("Tableau de bord", new DashboardView());
    private void NavReservations_Click(object sender, RoutedEventArgs e) => NavigateTo("Gestion des Réservations", new ReservationsView());
    private void NavChambres_Click(object sender, RoutedEventArgs e) => NavigateTo("Chambres & Disponibilités", new ChambresView());
    private void NavTypesChambres_Click(object sender, RoutedEventArgs e) => NavigateTo("Types de Chambres, Tarifs & Images", new TypesChambresView());
    private void NavClients_Click(object sender, RoutedEventArgs e) => NavigateTo("Gestion des Clients", new ClientsView());
    private void NavPaiements_Click(object sender, RoutedEventArgs e) => NavigateTo("Gestion des Paiements", new PaiementsView());
    private void NavEmployes_Click(object sender, RoutedEventArgs e) => NavigateTo("Gestion des Employés / Utilisateurs", new EmployesView());
    private void NavAlertes_Click(object sender, RoutedEventArgs e) => NavigateTo("Centre d'Alertes", new AlertesView());
    private void NavImportExport_Click(object sender, RoutedEventArgs e) => NavigateTo("Exportation & Importation (Excel / CSV)", new ImportExportView());
    private void NavSmtp_Click(object sender, RoutedEventArgs e) => new SmtpSettingsWindow { Owner = this }.ShowDialog();
    private void NavLogs_Click(object sender, RoutedEventArgs e) => NavigateTo("Consultation des Fichiers Logs", new LogsView());

private void BtnDeconnexion_Click(object sender, RoutedEventArgs e)
    {
        _isLoggingOut = true;
        AppServices.CurrentEmploye = null;
        var login = new LoginWindow();
        login.Show();
        Close();
    }
}
