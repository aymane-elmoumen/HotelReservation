using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BackOffice.Views;

public partial class PaiementsView : UserControl
{
    private int _page = 1;
    private int _totalPages = 1;
    private Paiement? _selected;

public PaiementsView()
    {
        InitializeComponent();
        Loaded += async (_, _) =>
        {
            await LoadReservationsAsync();
            await LoadDataAsync();
        };
    }

private async Task LoadReservationsAsync()
    {
        await using var ctx = AppServices.CreateDbContext();
        CmbReservation.ItemsSource = await ctx.Reservations.OrderByDescending(r => r.Id).ToListAsync();
        if (CmbReservation.Items.Count > 0) CmbReservation.SelectedIndex = 0;
    }

private async Task LoadDataAsync()
    {
        var statutTag = (CmbStatutFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        StatutPaiement? statutFilter = Enum.TryParse<StatutPaiement>(statutTag, out var st) ? st : null;
        var sortBy = (CmbSort.SelectedItem as ComboBoxItem)?.Tag?.ToString();

await using var ctx = AppServices.CreateDbContext();
        var result = await AppServices.CreateDataService(ctx).GetPaiementsPagedAsync(new QueryParameters
        {
            SearchTerm = TxtSearch.Text,
            SortBy = sortBy,
            SortDescending = true,
            PageNumber = _page,
            PageSize = 10
        }, statutFilter);

_totalPages = Math.Max(1, result.TotalPages);
        GridPaiements.ItemsSource = result.Items;
        LblPage.Text = $"Page {result.PageNumber} / {_totalPages} ({result.TotalCount})";
    }

private async void BtnSearch_Click(object sender, RoutedEventArgs e) { _page = 1; await LoadDataAsync(); }
    private async void BtnPrev_Click(object sender, RoutedEventArgs e) { if (_page > 1) { _page--; await LoadDataAsync(); } }
    private async void BtnNext_Click(object sender, RoutedEventArgs e) { if (_page < _totalPages) { _page++; await LoadDataAsync(); } }

private void GridPaiements_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _selected = GridPaiements.SelectedItem as Paiement;
    }

private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (CmbReservation.SelectedValue is not int resId)
                throw new HotelException("Veuillez choisir une réservation.");
            if (!decimal.TryParse(TxtMontant.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var montant))
                throw new HotelException("Montant invalide.");

var mode = (ModePaiement)(CmbMode.SelectedIndex + 1);
            var statut = (StatutPaiement)(CmbStatut.SelectedIndex + 1);

await using var ctx = AppServices.CreateDbContext();
            var paiement = new Paiement
            {
                ReservationId = resId,
                Montant = montant,
                Mode = mode,
                Statut = statut,
                ReferenceTransaction = $"TXN-{DateTime.UtcNow:yyyyMMddHHmmss}",
                Notes = TxtNotes.Text.Trim()
            };

await ctx.Paiements.AddAsync(paiement);
            await ctx.SaveChangesAsync();
            await AppServices.Logger.LogInfoAsync("PaiementsView", $"Paiement enregistré : {paiement.ReferenceTransaction} ({montant:N2} MAD)");
            TxtNotes.Clear();
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

private async void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected == null) return;
        if (MessageBox.Show($"Supprimer le paiement {_selected.ReferenceTransaction} ?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

await using var ctx = AppServices.CreateDbContext();
        var p = await ctx.Paiements.FindAsync(_selected.Id);
        if (p != null)
        {
            ctx.Paiements.Remove(p);
            await ctx.SaveChangesAsync();
        }
        await LoadDataAsync();
    }
}
