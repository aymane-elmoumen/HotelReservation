using System.Windows;
using HotelReservation.Data;

namespace HotelReservation.BackOffice;

public partial class App : Application
{
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        AppServices.Initialize();

try
        {
            await using var ctx = AppServices.CreateDbContext();
            var auth = AppServices.CreateAuthService(ctx);
            await DbInitializer.EnsureCreatedAndSeedAsync(ctx, auth.HashPassword);
            await AppServices.CreateAlerteService(ctx).SynchroniserAlertesAutomatiquesAsync();
            await AppServices.Logger.LogInfoAsync("BackOffice", "Application WPF démarrée et base MySQL initialisée.");
        }
        catch (Exception ex)
        {
            await AppServices.Logger.LogErrorAsync("BackOffice", "Erreur connexion MySQL au démarrage", ex);
            MessageBox.Show(
                $"Impossible de se connecter à MySQL (base 'hotelreservation').\n\nVérifiez que XAMPP MySQL est démarré sur le port 3306 et que la base 'hotelreservation' existe.\n\nDétail : {ex.Message}",
                "Connexion MySQL requise",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

var login = new LoginWindow();
        login.Show();
    }
}
