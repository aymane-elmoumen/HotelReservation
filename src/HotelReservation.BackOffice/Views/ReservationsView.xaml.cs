using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Services;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.BackOffice.Views;

public partial class ReservationsView : UserControl
{
    private int _page = 1;
    private int _totalPages = 1;
    private Reservation? _selected;

public ReservationsView()
    {
        InitializeComponent();
        DpArrivee.SelectedDate = DateTime.Today;
        DpDepart.SelectedDate = DateTime.Today.AddDays(2);
        Loaded += async (_, _) =>
        {
            await LoadCombosAsync();
            await LoadDataAsync();
        };
    }

private async Task LoadCombosAsync()
    {
        await using var ctx = AppServices.CreateDbContext();
        CmbClient.ItemsSource = await ctx.Clients.OrderBy(c => c.Nom).ToListAsync();
        CmbChambre.ItemsSource = await ctx.Chambres.Include(c => c.TypeChambre).OrderBy(c => c.Numero).ToListAsync();
        if (CmbClient.Items.Count > 0) CmbClient.SelectedIndex = 0;
        if (CmbChambre.Items.Count > 0) CmbChambre.SelectedIndex = 0;
    }

private async Task LoadDataAsync()
    {
        try
        {
            var statutTag = (CmbStatutFilter.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            StatutReservation? statutFilter = Enum.TryParse<StatutReservation>(statutTag, out var st) ? st : null;
            var sortBy = (CmbSort.SelectedItem as ComboBoxItem)?.Tag?.ToString();

await using var ctx = AppServices.CreateDbContext();
            var result = await AppServices.CreateDataService(ctx).GetReservationsPagedAsync(new QueryParameters
            {
                SearchTerm = TxtSearch.Text,
                SortBy = sortBy,
                SortDescending = ChkDesc.IsChecked == true,
                PageNumber = _page,
                PageSize = 10
            }, statutFilter);

_totalPages = Math.Max(1, result.TotalPages);
            GridReservations.ItemsSource = result.Items;
            LblPage.Text = $"Page {result.PageNumber} / {_totalPages} ({result.TotalCount})";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur chargement réservations : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

private async void BtnSearch_Click(object sender, RoutedEventArgs e) { _page = 1; await LoadDataAsync(); }
    private async void BtnPrev_Click(object sender, RoutedEventArgs e) { if (_page > 1) { _page--; await LoadDataAsync(); } }
    private async void BtnNext_Click(object sender, RoutedEventArgs e) { if (_page < _totalPages) { _page++; await LoadDataAsync(); } }

private void GridReservations_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GridReservations.SelectedItem is not Reservation res) return;
        _selected = res;
        LblFormTitle.Text = $"Réservation {res.Reference}";
        CmbClient.SelectedValue = res.ClientId;
        CmbChambre.SelectedValue = res.ChambreId;
        DpArrivee.SelectedDate = res.DateArrivee;
        DpDepart.SelectedDate = res.DateDepart;
        TxtPersonnes.Text = res.NombrePersonnes.ToString();
        CmbStatut.SelectedIndex = (int)res.Statut - 1;
        TxtCommentaires.Text = res.Commentaires;

var payload = string.IsNullOrWhiteSpace(res.CodeQrTexte)
            ? AppServices.QrCodeService.BuildReservationQrPayload(res)
            : res.CodeQrTexte;
        ShowQrPreview(AppServices.QrCodeService.GenerateQrCodePng(payload, 8));
    }

private void ShowQrPreview(byte[] pngBytes)
    {
        using var ms = new MemoryStream(pngBytes);
        var bmp = new BitmapImage();
        bmp.BeginInit();
        bmp.CacheOption = BitmapCacheOption.OnLoad;
        bmp.StreamSource = ms;
        bmp.EndInit();
        ImgQrPreview.Source = bmp;
    }

private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        _selected = null;
        GridReservations.SelectedItem = null;
        LblFormTitle.Text = "Nouvelle Réservation";
        DpArrivee.SelectedDate = DateTime.Today;
        DpDepart.SelectedDate = DateTime.Today.AddDays(2);
        TxtPersonnes.Text = "2";
        CmbStatut.SelectedIndex = 1;
        TxtCommentaires.Clear();
        ImgQrPreview.Source = null;
    }

private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (CmbClient.SelectedValue is not int clientId || CmbChambre.SelectedValue is not int chambreId)
                throw new HotelException("Client et chambre requis.");
            if (DpArrivee.SelectedDate == null || DpDepart.SelectedDate == null || DpDepart.SelectedDate <= DpArrivee.SelectedDate)
                throw new HotelException("La date de départ doit être postérieure à l'arrivée.");

int.TryParse(TxtPersonnes.Text, out var nbPers);
            var statut = (StatutReservation)(CmbStatut.SelectedIndex + 1);

await using var ctx = AppServices.CreateDbContext();
            var data = AppServices.CreateDataService(ctx);

if (!await data.IsChambreDisponibleAsync(chambreId, DpArrivee.SelectedDate.Value, DpDepart.SelectedDate.Value, _selected?.Id))
                throw new HotelException("Cette chambre n'est pas disponible sur les dates sélectionnées.");

var chambre = await ctx.Chambres.Include(c => c.TypeChambre).FirstAsync(c => c.Id == chambreId);
            var client = await ctx.Clients.FirstAsync(c => c.Id == clientId);
            int nuits = Math.Max(1, (DpDepart.SelectedDate.Value.Date - DpArrivee.SelectedDate.Value.Date).Days);
            decimal total = nuits * (chambre.TypeChambre?.TarifParNuit ?? 0m);

if (_selected == null)
            {
                var reference = await data.GenerateNextReservationReferenceAsync();
                var res = new Reservation
                {
                    Reference = reference,
                    ClientId = clientId,
                    ChambreId = chambreId,
                    DateArrivee = DpArrivee.SelectedDate.Value.Date,
                    DateDepart = DpDepart.SelectedDate.Value.Date,
                    NombrePersonnes = nbPers > 0 ? nbPers : 1,
                    MontantTotal = total,
                    Statut = statut,
                    Commentaires = TxtCommentaires.Text.Trim()
                };
                res.Client = client;
                res.Chambre = chambre;
                res.CodeQrTexte = AppServices.QrCodeService.BuildReservationQrPayload(res);
                res.Client = null;
                res.Chambre = null;

await ctx.Reservations.AddAsync(res);
                await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("ReservationsView", $"Réservation créée : {reference}");
            }
            else
            {
                var res = await ctx.Reservations.FindAsync(_selected.Id) ?? throw new HotelException("Réservation introuvable.");
                res.ClientId = clientId;
                res.ChambreId = chambreId;
                res.DateArrivee = DpArrivee.SelectedDate.Value.Date;
                res.DateDepart = DpDepart.SelectedDate.Value.Date;
                res.NombrePersonnes = nbPers > 0 ? nbPers : 1;
                res.MontantTotal = total;
                res.Statut = statut;
                res.Commentaires = TxtCommentaires.Text.Trim();
                await ctx.SaveChangesAsync();
                await AppServices.Logger.LogInfoAsync("ReservationsView", $"Réservation modifiée : {res.Reference}");
            }

BtnNew_Click(sender, e);
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

private async void BtnGeneratePdf_Click(object sender, RoutedEventArgs e)
    {
        if (_selected == null) { MessageBox.Show("Sélectionnez une réservation.", "Info"); return; }

await using var ctx = AppServices.CreateDbContext();
        var fullRes = await ctx.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre)
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == _selected.Id);

if (fullRes == null) return;

var payload = string.IsNullOrWhiteSpace(fullRes.CodeQrTexte)
            ? AppServices.QrCodeService.BuildReservationQrPayload(fullRes)
            : fullRes.CodeQrTexte;
        var qrPng = AppServices.QrCodeService.GenerateQrCodePng(payload, 10);
        var pdfPath = await AppServices.PdfService.SaveReservationVoucherPdfAsync(fullRes, qrPng, AppPaths.PdfsDir);

await AppServices.Logger.LogInfoAsync("ReservationsView", $"Bon PDF généré : {pdfPath}");
        Process.Start(new ProcessStartInfo(pdfPath) { UseShellExecute = true });
    }

private async void BtnSendEmail_Click(object sender, RoutedEventArgs e)
    {
        if (_selected == null) { MessageBox.Show("Sélectionnez une réservation.", "Info"); return; }

try
        {
            await using var ctx = AppServices.CreateDbContext();
            var fullRes = await ctx.Reservations
                .Include(r => r.Client)
                .Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre)
                .Include(r => r.Paiements)
                .FirstOrDefaultAsync(r => r.Id == _selected.Id);

if (fullRes == null) return;

var qrPng = AppServices.QrCodeService.GenerateQrCodePng(
                AppServices.QrCodeService.BuildReservationQrPayload(fullRes), 10);
            var pdfBytes = AppServices.PdfService.GenerateReservationVoucherPdf(fullRes, qrPng);

            var emailService = AppServices.CreateConcreteEmailService();
            await emailService.SendReservationConfirmationAsync(fullRes, pdfBytes);

            if (emailService.LastResult?.SentViaSmtp == true)
            {
                MessageBox.Show($"Email envoyé avec succès à {fullRes.Client?.Email} via SMTP ({AppServices.EmailConfig.SmtpHost}) !", "Email envoyé", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (!emailService.IsSmtpConfigured)
            {
                var openSmtp = MessageBox.Show(
                    $"Aucun serveur SMTP n'est configuré.\nLe fichier .eml a été enregistré dans shared/data/outbox.\n\nVoulez-vous configurer le serveur SMTP maintenant ?",
                    "SMTP non configuré",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);
                if (openSmtp == MessageBoxResult.Yes)
                {
                    new SmtpSettingsWindow { Owner = Window.GetWindow(this) }.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show(
                    $"Échec de l'envoi SMTP ({emailService.LastResult?.SmtpError}).\nL'email a été sauvegardé localement dans shared/data/outbox.",
                    "Avertissement SMTP",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur envoi email : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

private async void BtnQuickConfirm_Click(object sender, RoutedEventArgs e) => await UpdateQuickStatusAsync(StatutReservation.Confirmee, StatutChambre.Disponible);
    private async void BtnQuickCheckIn_Click(object sender, RoutedEventArgs e) => await UpdateQuickStatusAsync(StatutReservation.EnCours, StatutChambre.Occupee);
    private async void BtnQuickCheckOut_Click(object sender, RoutedEventArgs e) => await UpdateQuickStatusAsync(StatutReservation.Terminee, StatutChambre.Disponible);

private async Task UpdateQuickStatusAsync(StatutReservation newStatut, StatutChambre newChambreStatut)
    {
        if (_selected == null) return;
        await using var ctx = AppServices.CreateDbContext();
        var res = await ctx.Reservations.Include(r => r.Client).Include(r => r.Chambre).FirstOrDefaultAsync(r => r.Id == _selected.Id);
        if (res == null) return;

res.Statut = newStatut;
        if (res.Chambre != null)
            res.Chambre.Statut = newChambreStatut;

await ctx.SaveChangesAsync();
        await AppServices.Logger.LogInfoAsync("ReservationsView", $"Statut réservation {res.Reference} -> {newStatut}");
        await AppServices.CreateEmailService().SendReservationStatusNotificationAsync(res, $"Mise à jour : {newStatut}");
        await LoadDataAsync();
    }
}
