using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;

namespace HotelReservation.BackOffice.Views;

public partial class EmployesView : UserControl
{
    private int _page = 1;
    private int _totalPages = 1;
    private Employe? _selected;

public EmployesView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

private async Task LoadDataAsync()
    {
        var roleTag = (CmbRoleFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        RoleEmploye? roleFilter = Enum.TryParse<RoleEmploye>(roleTag, out var r) ? r : null;
        var sortBy = (CmbSort.SelectedItem as ComboBoxItem)?.Tag?.ToString();

await using var ctx = AppServices.CreateDbContext();
        var data = AppServices.CreateDataService(ctx);
        var result = await data.GetEmployesPagedAsync(new QueryParameters
        {
            SearchTerm = TxtSearch.Text,
            SortBy = sortBy,
            SortDescending = ChkDesc.IsChecked == true,
            PageNumber = _page,
            PageSize = 10
        }, roleFilter);

_totalPages = Math.Max(1, result.TotalPages);
        GridEmployes.ItemsSource = result.Items;
        LblPage.Text = $"Page {result.PageNumber} / {_totalPages} ({result.TotalCount})";
    }

private async void BtnSearch_Click(object sender, RoutedEventArgs e)
    {
        _page = 1;
        await LoadDataAsync();
    }

private async void BtnPrev_Click(object sender, RoutedEventArgs e)
    {
        if (_page > 1) { _page--; await LoadDataAsync(); }
    }

private async void BtnNext_Click(object sender, RoutedEventArgs e)
    {
        if (_page < _totalPages) { _page++; await LoadDataAsync(); }
    }

private void GridEmployes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GridEmployes.SelectedItem is not Employe emp) return;
        _selected = emp;
        LblFormTitle.Text = $"Modifier : {emp.NomComplet}";
        TxtMatricule.Text = emp.Matricule;
        TxtNom.Text = emp.Nom;
        TxtPrenom.Text = emp.Prenom;
        TxtEmail.Text = emp.Email;
        TxtTelephone.Text = emp.Telephone;
        TxtPoste.Text = emp.Poste;
        CmbRole.SelectedIndex = emp.Role == RoleEmploye.Admin ? 1 : 0;
        TxtSalaire.Text = emp.Salaire.ToString("F2");
        ChkActif.IsChecked = emp.EstActif;
        TxtPassword.Clear();
    }

private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _selected = null;
        GridEmployes.SelectedItem = null;
        LblFormTitle.Text = "Nouvel Employé";
        TxtMatricule.Clear();
        TxtNom.Clear();
        TxtPrenom.Clear();
        TxtEmail.Clear();
        TxtTelephone.Clear();
        TxtPoste.Text = "Réceptionniste";
        TxtSalaire.Text = "6500";
        TxtPassword.Clear();
        ChkActif.IsChecked = true;
    }

private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!decimal.TryParse(TxtSalaire.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var salaire))
                throw new HotelException("Salaire invalide.");

var role = CmbRole.SelectedIndex == 1 ? RoleEmploye.Admin : RoleEmploye.Receptionniste;

await using var ctx = AppServices.CreateDbContext();
            var auth = AppServices.CreateAuthService(ctx);

if (_selected == null)
            {
                if (string.IsNullOrWhiteSpace(TxtPassword.Password))
                    throw new HotelException("Le mot de passe est obligatoire pour un nouvel employé.");

var emp = new Employe(TxtNom.Text, TxtPrenom.Text, TxtEmail.Text, TxtTelephone.Text,
                    TxtMatricule.Text.Trim(), TxtPoste.Text.Trim(), role, salaire)
                {
                    EstActif = ChkActif.IsChecked == true,
                    MotDePasseHash = auth.HashPassword(TxtPassword.Password)
                };
                await ctx.Employes.AddAsync(emp);
                await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("EmployesView", $"Employé créé : {emp.Email}");
            }
            else
            {
                var emp = await ctx.Employes.FindAsync(_selected.Id) ?? throw new HotelException("Employé introuvable.");
                emp.Matricule = TxtMatricule.Text.Trim();
                emp.Nom = TxtNom.Text;
                emp.Prenom = TxtPrenom.Text;
                emp.Email = TxtEmail.Text;
                emp.Telephone = TxtTelephone.Text;
                emp.Poste = TxtPoste.Text.Trim();
                emp.Role = role;
                emp.Salaire = salaire;
                emp.EstActif = ChkActif.IsChecked == true;
                if (!string.IsNullOrWhiteSpace(TxtPassword.Password))
                    emp.MotDePasseHash = auth.HashPassword(TxtPassword.Password);

await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("EmployesView", $"Employé modifié : {emp.Email}");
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
        if (AppServices.CurrentEmploye?.Id == _selected.Id)
        {
            MessageBox.Show("Vous ne pouvez pas supprimer votre propre compte connecté.", "Interdit", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (MessageBox.Show($"Supprimer l'employé {_selected.NomComplet} ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

await using var ctx = AppServices.CreateDbContext();
        var emp = await ctx.Employes.FindAsync(_selected.Id);
        if (emp != null)
        {
            ctx.Employes.Remove(emp);
            await ctx.SaveChangesAsync();
            await AppServices.Logger.LogInfoAsync("EmployesView", $"Employé supprimé : {emp.Email}");
        }
        BtnNew_Click(sender, e);
        await LoadDataAsync();
    }
}
