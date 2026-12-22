using System.Windows;
using HotelReservation.Services;

namespace HotelReservation.BackOffice.Views;

public partial class SmtpSettingsWindow : Window
{
    public SmtpSettingsWindow()
    {
        InitializeComponent();
        var cfg = AppServices.EmailConfig;
        TxtHost.Text = cfg.SmtpHost;
        TxtPort.Text = cfg.SmtpPort.ToString();
        TxtUsername.Text = cfg.Username;
        TxtPassword.Password = cfg.Password;
        TxtFromEmail.Text = cfg.FromEmail;
        TxtFromName.Text = cfg.FromName;
        ChkSsl.IsChecked = cfg.EnableSsl;
        ChkFallback.IsChecked = cfg.UseLocalOutboxFallback;
        TxtTestEmail.Text = !string.IsNullOrWhiteSpace(cfg.Username) ? cfg.Username : "khalillaknifli2006@gmail.com";
    }

    private void PresetGmail_Click(object sender, RoutedEventArgs e)
    {
        TxtHost.Text = "smtp.gmail.com";
        TxtPort.Text = "587";
        ChkSsl.IsChecked = true;
    }

    private void PresetOutlook_Click(object sender, RoutedEventArgs e)
    {
        TxtHost.Text = "smtp.office365.com";
        TxtPort.Text = "587";
        ChkSsl.IsChecked = true;
    }

    private void PresetMailtrap_Click(object sender, RoutedEventArgs e)
    {
        TxtHost.Text = "sandbox.smtp.mailtrap.io";
        TxtPort.Text = "587";
        ChkSsl.IsChecked = true;
    }

    private void PresetBrevo_Click(object sender, RoutedEventArgs e)
    {
        TxtHost.Text = "smtp-relay.brevo.com";
        TxtPort.Text = "587";
        ChkSsl.IsChecked = true;
    }

    private EmailSettings BuildSettings(bool forceNoFallback = false)
    {
        return new EmailSettings
        {
            SmtpHost = TxtHost.Text.Trim(),
            SmtpPort = int.TryParse(TxtPort.Text.Trim(), out var p) ? p : 587,
            EnableSsl = ChkSsl.IsChecked == true,
            Username = TxtUsername.Text.Trim(),
            Password = TxtPassword.Password,
            FromEmail = string.IsNullOrWhiteSpace(TxtFromEmail.Text) ? TxtUsername.Text.Trim() : TxtFromEmail.Text.Trim(),
            FromName = string.IsNullOrWhiteSpace(TxtFromName.Text) ? "Hôtel Atlas Royal" : TxtFromName.Text.Trim(),
            UseLocalOutboxFallback = !forceNoFallback && ChkFallback.IsChecked == true
        };
    }

    private async void BtnTest_Click(object sender, RoutedEventArgs e)
    {
        var to = TxtTestEmail.Text.Trim();
        if (string.IsNullOrWhiteSpace(to) || !to.Contains('@'))
        {
            MessageBox.Show("Veuillez saisir une adresse email destinataire valide.", "Test SMTP", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var settings = BuildSettings(forceNoFallback: true);
        if (string.IsNullOrWhiteSpace(settings.SmtpHost))
        {
            MessageBox.Show("Veuillez renseigner le serveur SMTP (ex: smtp.gmail.com).", "Test SMTP", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        BtnTest.IsEnabled = false;
        BtnTest.Content = "Envoi...";
        try
        {
            var svc = new EmailService(settings, AppServices.Logger);
            await svc.SendEmailAsync(
                to,
                "Test SMTP — Hôtel Atlas Royal",
                "<p>Bonjour,</p><p>Votre configuration SMTP fonctionne correctement !</p><p><strong>Hôtel Atlas Royal</strong></p>");
            MessageBox.Show($"Email de test envoyé avec succès à {to} !", "Succès SMTP", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Échec du test SMTP :\n{ex.Message}", "Erreur SMTP", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            BtnTest.IsEnabled = true;
            BtnTest.Content = "Tester l'envoi";
        }
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        var settings = BuildSettings();
        AppServices.SaveEmailSettings(settings);
        MessageBox.Show("Paramètres SMTP enregistrés (BackOffice & FrontOffice).", "Configuration enregistrée", MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
        Close();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
