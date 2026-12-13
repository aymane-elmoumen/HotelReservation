using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace HotelReservation.BackOffice.Views;

public partial class LogsView : UserControl
{
    public LogsView()
    {
        InitializeComponent();
        LblPath.Text = AppServices.Logger.GetLogsDirectory();
        Loaded += async (_, _) => await LoadAsync();
    }

private async Task LoadAsync()
    {
        LstLogs.ItemsSource = await AppServices.Logger.ReadRecentLogsAsync(300);
    }

private async void BtnRefresh_Click(object sender, RoutedEventArgs e) => await LoadAsync();

private void BtnOpenFolder_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo(AppServices.Logger.GetLogsDirectory()) { UseShellExecute = true });
    }
}
