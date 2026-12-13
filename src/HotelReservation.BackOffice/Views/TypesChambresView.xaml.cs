using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using HotelReservation.Core.Common;
using HotelReservation.Core.Models;
using HotelReservation.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace HotelReservation.BackOffice.Views;

public partial class TypesChambresView : UserControl
{
    private TypeChambre? _selected;

public TypesChambresView()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadDataAsync();
    }

private async Task LoadDataAsync()
    {
        await using var ctx = AppServices.CreateDbContext();
        var list = await ctx.TypesChambres.Include(t => t.Images).OrderBy(t => t.TarifParNuit).ToListAsync();
        GridTypes.ItemsSource = list;

if (_selected != null)
        {
            var refreshed = list.FirstOrDefault(t => t.Id == _selected.Id);
            LstImages.ItemsSource = refreshed?.Images.ToList() ?? new List<ImageChambre>();
        }
        else
        {
            LstImages.ItemsSource = null;
            ImgPreview.Source = null;
        }
    }

private async void BtnRefresh_Click(object sender, RoutedEventArgs e) => await LoadDataAsync();

private void GridTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GridTypes.SelectedItem is not TypeChambre t) return;
        _selected = t;
        LblFormTitle.Text = $"Modifier : {t.Nom}";
        TxtNom.Text = t.Nom;
        TxtTarif.Text = t.TarifParNuit.ToString("F2");
        TxtCapacite.Text = t.CapaciteMax.ToString();
        TxtSurface.Text = t.SurfaceM2.ToString("F1");
        TxtEquipements.Text = t.Equipements;
        TxtDescription.Text = t.Description;
        LstImages.ItemsSource = t.Images.ToList();
        ImgPreview.Source = null;
    }

private void LstImages_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (LstImages.SelectedItem is not ImageChambre img) { ImgPreview.Source = null; return; }
        var fullPath = Path.Combine(AppPaths.ImagesDir, img.CheminFichier);
        if (!File.Exists(fullPath)) { ImgPreview.Source = null; return; }

var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.UriSource = new Uri(fullPath);
        bmp.EndInit();
        ImgPreview.Source = bmp;
    }

private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _selected = null;
        GridTypes.SelectedItem = null;
        LblFormTitle.Text = "Nouveau Type de Chambre";
        TxtNom.Clear();
        TxtTarif.Text = "600";
        TxtCapacite.Text = "2";
        TxtSurface.Text = "25";
        TxtEquipements.Clear();
        TxtDescription.Clear();
        LstImages.ItemsSource = null;
        ImgPreview.Source = null;
    }

private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!decimal.TryParse(TxtTarif.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var tarif))
                throw new HotelException("Tarif invalide.");
            int.TryParse(TxtCapacite.Text, out var cap);
            double.TryParse(TxtSurface.Text.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var surf);

await using var ctx = AppServices.CreateDbContext();
            if (_selected == null)
            {
                var type = new TypeChambre
                {
                    Nom = TxtNom.Text.Trim(),
                    TarifParNuit = tarif,
                    CapaciteMax = cap > 0 ? cap : 2,
                    SurfaceM2 = surf > 0 ? surf : 25,
                    Equipements = TxtEquipements.Text.Trim(),
                    Description = TxtDescription.Text.Trim()
                };
                if (!type.EstValide()) throw new HotelException("Veuillez renseigner un nom et un tarif valides.");
                await ctx.TypesChambres.AddAsync(type);
            }
            else
            {
                var type = await ctx.TypesChambres.FindAsync(_selected.Id) ?? throw new HotelException("Type introuvable.");
                type.Nom = TxtNom.Text.Trim();
                type.TarifParNuit = tarif;
                type.CapaciteMax = cap > 0 ? cap : 2;
                type.SurfaceM2 = surf > 0 ? surf : 25;
                type.Equipements = TxtEquipements.Text.Trim();
                type.Description = TxtDescription.Text.Trim();
            }

await ctx.SaveChangesAsync();
            await AppServices.Logger.LogInfoAsync("TypesChambresView", $"Type de chambre enregistré : {TxtNom.Text}");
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
        if (MessageBox.Show($"Supprimer le type '{_selected.Nom}' ?", "Confirmation", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            return;

try
        {
            await using var ctx = AppServices.CreateDbContext();
            var t = await ctx.TypesChambres.FindAsync(_selected.Id);
            if (t != null)
            {
                ctx.TypesChambres.Remove(t);
                await ctx.SaveChangesAsync();
            }
            BtnNew_Click(sender, e);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Impossible de supprimer ce type (des chambres y sont liées) : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

private async void BtnAddImage_Click(object sender, RoutedEventArgs e)
    {
        if (_selected == null)
        {
            MessageBox.Show("Sélectionnez d'abord un type de chambre.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

var dlg = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.webp" };
        if (dlg.ShowDialog() != true) return;

var ext = Path.GetExtension(dlg.FileName);
        var destName = $"type_{_selected.Id}_{Guid.NewGuid():N}{ext}";
        var destPath = Path.Combine(AppPaths.ImagesDir, destName);
        File.Copy(dlg.FileName, destPath, true);

await using var ctx = AppServices.CreateDbContext();
        await ctx.ImagesChambres.AddAsync(new ImageChambre
        {
            TypeChambreId = _selected.Id,
            CheminFichier = destName,
            Legende = _selected.Nom,
            EstPrincipale = !_selected.Images.Any()
        });
        await ctx.SaveChangesAsync();
        await LoadDataAsync();
    }

private async void BtnDeleteImage_Click(object sender, RoutedEventArgs e)
    {
        if (LstImages.SelectedItem is not ImageChambre img) return;
        await using var ctx = AppServices.CreateDbContext();
        var entity = await ctx.ImagesChambres.FindAsync(img.Id);
        if (entity != null)
        {
            ctx.ImagesChambres.Remove(entity);
            await ctx.SaveChangesAsync();
        }
        await LoadDataAsync();
    }
}
