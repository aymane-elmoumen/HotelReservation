using System.Windows;

namespace HotelReservation.BackOffice;

public partial class LoginWindow : Window
{
    private bool _loggedIn;

public LoginWindow()
    {
        InitializeComponent();
        TxtPassword.Password = "Admin123!";
        Closed += (_, _) =>
        {
            if (!_loggedIn)
                Application.Current.Shutdown();
        };
    }

private async void BtnConnexion_Click(object sender, RoutedEventArgs e)
    {
        LblErreur.Visibility = Visibility.Collapsed;
        BtnConnexion.IsEnabled = false;

try
        {
            await using var ctx = AppServices.CreateDbContext();
            var auth = AppServices.CreateAuthService(ctx);
            if (!await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(ctx.Employes))
            {
                await HotelReservation.Data.DbInitializer.EnsureCreatedAndSeedAsync(ctx, auth.HashPassword);
            }
            var employe = await auth.AuthenticateEmployeAsync(TxtEmail.Text, TxtPassword.Password);

if (employe == null)
            {
                LblErreur.Text = "Identifiants invalides ou compte employé désactivé.";
                LblErreur.Visibility = Visibility.Visible;
                return;
            }

_loggedIn = true;
            AppServices.CurrentEmploye = employe;
            var main = new MainWindow();
            main.Show();
            Close();
        }
        catch (Exception ex)
        {
            LblErreur.Text = $"Erreur : {ex.Message}";
            LblErreur.Visibility = Visibility.Visible;
        }
        finally
        {
            BtnConnexion.IsEnabled = true;
        }
    }
}
