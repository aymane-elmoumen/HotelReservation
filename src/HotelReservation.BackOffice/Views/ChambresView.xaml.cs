using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BackOffice.Views;

public partial class ChambresView : UserControl
{
    private int _page = 1;
    private int _totalPages = 1;
    private Chambre? _selected;

public ChambresView()
    {
        InitializeComponent();
        DpArrivee.SelectedDate = DateTime.Today;
        DpDepart.SelectedDate = DateTime.Today.AddDays(2);
        Loaded += async (_, _) =>
        {
            await LoadTypesAsync();
            await LoadDataAsync();
        };
    }

private async Task LoadTypesAsync()
    {
        await using var ctx = AppServices.CreateDbContext();
        CmbType.ItemsSource = await ctx.TypesChambres.OrderBy(t => t.Nom).ToListAsync();
        if (CmbType.Items.Count > 0) CmbType.SelectedIndex = 0;
    }

private async Task LoadDataAsync()
    {
        var statutTag = (CmbStatutFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        StatutChambre? statutFilter = Enum.TryParse<StatutChambre>(statutTag, out var st) ? st : null;
        var sortBy = (CmbSort.SelectedItem as ComboBoxItem)?.Tag?.ToString();

await using var ctx = AppServices.CreateDbContext();
        var result = await AppServices.CreateDataService(ctx).GetChambresPagedAsync(new QueryParameters
        {
            SearchTerm = TxtSearch.Text,
            SortBy = sortBy,
            PageNumber = _page,
            PageSize = 10
        }, statutFilter);

_totalPages = Math.Max(1, result.TotalPages);
        GridChambres.ItemsSource = result.Items;
        LblPage.Text = $"Page {result.PageNumber} / {_totalPages} ({result.TotalCount})";
    }

private async void BtnSearch_Click(object sender, RoutedEventArgs e) { _page = 1; await LoadDataAsync(); }
    private async void BtnPrev_Click(object sender, RoutedEventArgs e) { if (_page > 1) { _page--; await LoadDataAsync(); } }
    private async void BtnNext_Click(object sender, RoutedEventArgs e) { if (_page < _totalPages) { _page++; await LoadDataAsync(); } }

private async void BtnCheckDispo_Click(object sender, RoutedEventArgs e)
    {
        if (DpArrivee.SelectedDate == null || DpDepart.SelectedDate == null || DpDepart.SelectedDate <= DpArrivee.SelectedDate)
        {
            MessageBox.Show("Veuillez sélectionner une plage de dates valide.", "Dates", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        await using var ctx = AppServices.CreateDbContext();
        var libres = await AppServices.CreateDataService(ctx).GetChambresDisponiblesAsync(DpArrivee.SelectedDate.Value, DpDepart.SelectedDate.Value);
        GridChambres.ItemsSource = libres;
        LblPage.Text = $"{libres.Count} chambre(s) libre(s)";
    }

private async void BtnResetDispo_Click(object sender, RoutedEventArgs e) => await LoadDataAsync();

private void GridChambres_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GridChambres.SelectedItem is not Chambre ch) return;
        _selected = ch;
        LblFormTitle.Text = $"Modifier Chambre {ch.Numero}";
        TxtNumero.Text = ch.Numero;
        TxtEtage.Text = ch.Etage.ToString();
        CmbType.SelectedValue = ch.TypeChambreId;
        CmbStatut.SelectedIndex = (int)ch.Statut - 1;
        ChkActive.IsChecked = ch.EstActive;
    }

private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _selected = null;
        GridChambres.SelectedItem = null;
        LblFormTitle.Text = "Nouvelle Chambre";
        TxtNumero.Clear();
        TxtEtage.Text = "1";
        CmbStatut.SelectedIndex = 0;
        ChkActive.IsChecked = true;
    }

private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (CmbType.SelectedValue is not int typeId)
                throw new HotelException("Veuillez choisir un type de chambre.");
            int.TryParse(TxtEtage.Text, out var etage);
            var statut = (StatutChambre)(CmbStatut.SelectedIndex + 1);

await using var ctx = AppServices.CreateDbContext();
            if (_selected == null)
            {
                var ch = new Chambre
                {
                    Numero = TxtNumero.Text.Trim(),
                    Etage = etage,
                    TypeChambreId = typeId,
                    Statut = statut,
                    EstActive = ChkActive.IsChecked == true
                };
                if (!ch.EstValide()) throw new HotelException("Numéro de chambre obligatoire.");
                await ctx.Chambres.AddAsync(ch);
            }
            else
            {
                var ch = await ctx.Chambres.FindAsync(_selected.Id) ?? throw new HotelException("Chambre introuvable.");
                ch.Numero = TxtNumero.Text.Trim();
                ch.Etage = etage;
                ch.TypeChambreId = typeId;
                ch.Statut = statut;
                ch.EstActive = ChkActive.IsChecked == true;
            }

await ctx.SaveChangesAsync();
            await AppServices.Logger.LogInfoAsync("ChambresView", $"Chambre enregistrée : {TxtNumero.Text}");
            BtnNew_Click(sender, e);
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
        if (MessageBox.Show($"Supprimer la chambre {_selected.Numero} ?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

try
        {
            await using var ctx = AppServices.CreateDbContext();
            var ch = await ctx.Chambres.FindAsync(_selected.Id);
            if (ch != null)
            {
                ctx.Chambres.Remove(ch);
                await ctx.SaveChangesAsync();
            }
            BtnNew_Click(sender, e);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de supprimer cette chambre : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
