using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Common;
using HotelReservation.Core.Models;

namespace HotelReservation.BackOffice.Views;

public partial class ClientsView : UserControl
{
    private int _page = 1;
    private int _totalPages = 1;
    private Client? _selected;

public ClientsView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

private async Task LoadDataAsync()
    {
        var sortBy = (CmbSort.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        await using var ctx = AppServices.CreateDbContext();
        var result = await AppServices.CreateDataService(ctx).GetClientsPagedAsync(new QueryParameters
        {
            SearchTerm = TxtSearch.Text,
            SortBy = sortBy,
            SortDescending = ChkDesc.IsChecked == true,
            PageNumber = _page,
            PageSize = 10
        });

_totalPages = Math.Max(1, result.TotalPages);
        GridClients.ItemsSource = result.Items;
        LblPage.Text = $"Page {result.PageNumber} / {_totalPages} ({result.TotalCount})";
    }

private async void BtnSearch_Click(object sender, RoutedEventArgs e) { _page = 1; await LoadDataAsync(); }
    private async void BtnPrev_Click(object sender, RoutedEventArgs e) { if (_page > 1) { _page--; await LoadDataAsync(); } }
    private async void BtnNext_Click(object sender, RoutedEventArgs e) { if (_page < _totalPages) { _page++; await LoadDataAsync(); } }

private void GridClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GridClients.SelectedItem is not Client c) return;
        _selected = c;
        LblFormTitle.Text = $"Modifier : {c.NomComplet}";
        TxtNom.Text = c.Nom;
        TxtPrenom.Text = c.Prenom;
        TxtEmail.Text = c.Email;
        TxtTelephone.Text = c.Telephone;
        TxtAdresse.Text = c.Adresse;
        TxtPiece.Text = c.NumeroPieceIdentite;
        TxtPoints.Text = c.PointsFidelite.ToString();
        TxtPassword.Clear();
    }

private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _selected = null;
        GridClients.SelectedItem = null;
        LblFormTitle.Text = "Nouveau Client";
        TxtNom.Clear();
        TxtPrenom.Clear();
        TxtEmail.Clear();
        TxtTelephone.Clear();
        TxtAdresse.Clear();
        TxtPiece.Clear();
        TxtPoints.Text = "0";
        TxtPassword.Clear();
    }

private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            int.TryParse(TxtPoints.Text, out var points);
            await using var ctx = AppServices.CreateDbContext();
            var auth = AppServices.CreateAuthService(ctx);

if (_selected == null)
            {
                var pwd = string.IsNullOrWhiteSpace(TxtPassword.Password) ? "Client123!" : TxtPassword.Password;
                var client = new Client(TxtNom.Text, TxtPrenom.Text, TxtEmail.Text, TxtTelephone.Text, TxtAdresse.Text, TxtPiece.Text)
                {
                    PointsFidelite = points,
                    MotDePasseHash = auth.HashPassword(pwd)
                };
                await ctx.Clients.AddAsync(client);
                await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("ClientsView", $"Client créé : {client.Email}");
            }
            else
            {
                var client = await ctx.Clients.FindAsync(_selected.Id) ?? throw new HotelException("Client introuvable.");
                client.Nom = TxtNom.Text;
                client.Prenom = TxtPrenom.Text;
                client.Email = TxtEmail.Text;
                client.Telephone = TxtTelephone.Text;
                client.Adresse = TxtAdresse.Text;
                client.NumeroPieceIdentite = TxtPiece.Text;
                client.PointsFidelite = points;
                if (!string.IsNullOrWhiteSpace(TxtPassword.Password))
                    client.MotDePasseHash = auth.HashPassword(TxtPassword.Password);

await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("ClientsView", $"Client modifié : {client.Email}");
            }

BtnNew_Click(sender, e);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

private async void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_selected == null) return;
        if (MessageBox.Show($"Supprimer le client {_selected.NomComplet} ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

try
        {
            await using var ctx = AppServices.CreateDbContext();
            var client = await ctx.Clients.FindAsync(_selected.Id);
            if (client != null)
            {
                ctx.Clients.Remove(client);
                await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("ClientsView", $"Client supprimé : {client.Email}");
            }
            BtnNew_Click(sender, e);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de supprimer ce client (il possède probablement des réservations) : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
