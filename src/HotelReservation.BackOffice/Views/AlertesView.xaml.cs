using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BackOffice.Views;

public partial class AlertesView : UserControl
{
    public AlertesView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

private async Task LoadAsync()
    {
        await using var ctx = AppServices.CreateDbContext();
        GridAlertes.ItemsSource = await ctx.Alertes
            .OrderBy(a => a.EstLue)
            .ThenByDescending(a => a.DateCreation)
            .ToListAsync();
    }

private async void BtnSync_Click(object sender, RoutedEventArgs e)
    {
        await using var ctx = AppServices.CreateDbContext();
        int nb = await AppServices.CreateAlerteService(ctx).SynchroniserAlertesAutomatiquesAsync();
        await LoadAsync();
        MessageBox.Show($"{nb} nouvelle(s) alerte(s) générée(s).", "Synchronisation", MessageBoxButton.OK, MessageBoxImage.Information);
    }

private async void BtnMarkRead_Click(object sender, RoutedEventArgs e)
    {
        if (GridAlertes.SelectedItem is not Alerte alerte) return;
        await using var ctx = AppServices.CreateDbContext();
        var entity = await ctx.Alertes.FindAsync(alerte.Id);
        if (entity != null) { entity.EstLue = true; await ctx.SaveChangesAsync(); }
        await LoadAsync();
    }

private async void BtnMarkAllRead_Click(object sender, RoutedEventArgs e)
    {
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.Alertes.Where(a => !a.EstLue).ToListAsync();
        foreach (var a in list) a.EstLue = true;
        await ctx.SaveChangesAsync();
        await LoadAsync();
    }

private async void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (GridAlertes.SelectedItem is not Alerte alerte) return;
        await using var ctx = AppServices.CreateDbContext();
        var entity = await ctx.Alertes.FindAsync(alerte.Id);
        if (entity != null) { ctx.Alertes.Remove(entity); await ctx.SaveChangesAsync(); }
        await LoadAsync();
    }
}
