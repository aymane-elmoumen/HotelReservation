using System.Security.Claims;
using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.FrontOffice.Controllers;

[Authorize(Roles = "Client")]
public class ReservationsController : Controller
{
    private readonly HotelDbContext _context;
    private readonly HotelDataService _dataService;
    private readonly IQrCodeService _qrCodeService;
    private readonly IPdfService _pdfService;
    private readonly IEmailService _emailService;
    private readonly ILoggerService _logger;

public ReservationsController(
        HotelDbContext context,
        HotelDataService dataService,
        IQrCodeService qrCodeService,
        IPdfService pdfService,
        IEmailService emailService,
        ILoggerService logger)
    {
        _context = context;
        _dataService = dataService;
        _qrCodeService = qrCodeService;
        _pdfService = pdfService;
        _emailService = emailService;
        _logger = logger;
    }

private int GetCurrentClientId()
    {
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out var id) ? id : 0;
    }

[HttpGet]
    public async Task<IActionResult> Reserver(int chambreId, DateTime? arrivee, DateTime? depart, int personnes = 2)
    {
        var chambre = await _context.Chambres
            .Include(c => c.TypeChambre)
            .FirstOrDefaultAsync(c => c.Id == chambreId && c.EstActive);

if (chambre == null) return NotFound();

var d1 = arrivee?.Date ?? DateTime.Today.AddDays(1);
        var d2 = depart?.Date ?? d1.AddDays(2);
        if (d2 <= d1) d2 = d1.AddDays(1);

return View(new ReserverViewModel
        {
            ChambreId = chambreId,
            Chambre = chambre,
            DateArrivee = d1,
            DateDepart = d2,
            NombrePersonnes = Math.Min(personnes, chambre.TypeChambre?.CapaciteMax ?? 2)
        });
    }

[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reserver(ReserverViewModel model)
    {
        var chambre = await _context.Chambres
            .Include(c => c.TypeChambre)
            .FirstOrDefaultAsync(c => c.Id == model.ChambreId && c.EstActive);

if (chambre == null) return NotFound();
        model.Chambre = chambre;

if (model.DateDepart.Date <= model.DateArrivee.Date)
        {
            ModelState.AddModelError("", "La date de départ doit être postérieure à la date d'arrivée.");
            return View(model);
        }

if (chambre.TypeChambre != null && model.NombrePersonnes > chambre.TypeChambre.CapaciteMax)
        {
            ModelState.AddModelError("", $"La capacité maximale de cette chambre est de {chambre.TypeChambre.CapaciteMax} personne(s).");
            return View(model);
        }

if (!await _dataService.IsChambreDisponibleAsync(chambre.Id, model.DateArrivee, model.DateDepart))
        {
            ModelState.AddModelError("", "Désolé, cette chambre n'est plus disponible sur ces dates.");
            return View(model);
        }

var clientId = GetCurrentClientId();
        var client = await _context.Clients.FindAsync(clientId);
        if (client == null) return Challenge();

int nuits = Math.Max(1, (model.DateDepart.Date - model.DateArrivee.Date).Days);
        decimal total = nuits * (chambre.TypeChambre?.TarifParNuit ?? 0m);
        string reference = await _dataService.GenerateNextReservationReferenceAsync();

var reservation = new Reservation
        {
            Reference = reference,
            ClientId = client.Id,
            ChambreId = chambre.Id,
            DateArrivee = model.DateArrivee.Date,
            DateDepart = model.DateDepart.Date,
            NombrePersonnes = model.NombrePersonnes,
            MontantTotal = total,
            Statut = model.PayerEnLigneMaintenant ? StatutReservation.Confirmee : StatutReservation.EnAttente,
            Commentaires = model.Commentaires?.Trim() ?? string.Empty
        };

reservation.Client = client;
        reservation.Chambre = chambre;
        reservation.CodeQrTexte = _qrCodeService.BuildReservationQrPayload(reservation);
        reservation.Client = null;
        reservation.Chambre = null;

await _context.Reservations.AddAsync(reservation);
        await _context.SaveChangesAsync();

if (model.PayerEnLigneMaintenant)
        {
            await _context.Paiements.AddAsync(new Paiement
            {
                ReservationId = reservation.Id,
                Montant = total,
                Mode = model.ModePaiement,
                Statut = StatutPaiement.Paye,
                ReferenceTransaction = $"WEB-{DateTime.UtcNow:yyyyMMddHHmmss}",
                Notes = "Paiement en ligne Front-Office"
            });
            client.AjouterPointsFidelite(nuits * 10);
        }

await _context.Alertes.AddAsync(new Alerte
        {
            Titre = $"Nouvelle réservation web : {reference}",
            Message = $"{client.NomComplet} a réservé la chambre {chambre.Numero} du {reservation.DateArrivee:dd/MM} au {reservation.DateDepart:dd/MM}.",
            Niveau = NiveauAlerte.Info,
            ReservationId = reservation.Id
        });

await _context.SaveChangesAsync();
        await _logger.LogInfoAsync("FrontOffice", $"Nouvelle réservation {reference} créée par {client.Email}");

var fullReservation = await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre)
            .Include(r => r.Paiements)
            .FirstAsync(r => r.Id == reservation.Id);

var qrPng = _qrCodeService.GenerateQrCodePng(fullReservation.CodeQrTexte, 10);
        var pdfBytes = _pdfService.GenerateReservationVoucherPdf(fullReservation, qrPng);
        await _emailService.SendReservationConfirmationAsync(fullReservation, pdfBytes);

return RedirectToAction(nameof(Confirmation), new { id = reservation.Id });
    }

public async Task<IActionResult> Confirmation(int id)
    {
        var clientId = GetCurrentClientId();
        var res = await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre)
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == id && r.ClientId == clientId);

if (res == null) return NotFound();

var payload = string.IsNullOrWhiteSpace(res.CodeQrTexte)
            ? _qrCodeService.BuildReservationQrPayload(res)
            : res.CodeQrTexte;
        var qrBytes = _qrCodeService.GenerateQrCodePng(payload, 8);

return View(new ReservationConfirmationViewModel
        {
            Reservation = res,
            QrCodeBase64 = Convert.ToBase64String(qrBytes)
        });
    }

public async Task<IActionResult> MesReservations(string? searchTerm, StatutReservation? statutFilter, string? sortBy = "date", bool sortDescending = true, int pageNumber = 1)
    {
        var clientId = GetCurrentClientId();
        var result = await _dataService.GetReservationsPagedAsync(new QueryParameters
        {
            SearchTerm = searchTerm,
            SortBy = sortBy,
            SortDescending = sortDescending,
            PageNumber = pageNumber,
            PageSize = 8
        }, statutFilter, clientId);

return View(new MesReservationsViewModel
        {
            SearchTerm = searchTerm,
            StatutFilter = statutFilter,
            SortBy = sortBy,
            SortDescending = sortDescending,
            Resultats = result
        });
    }

public async Task<IActionResult> DownloadPdf(int id)
    {
        var clientId = GetCurrentClientId();
        var res = await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre).ThenInclude(c => c!.TypeChambre)
            .Include(r => r.Paiements)
            .FirstOrDefaultAsync(r => r.Id == id && r.ClientId == clientId);

if (res == null) return NotFound();

var payload = string.IsNullOrWhiteSpace(res.CodeQrTexte)
            ? _qrCodeService.BuildReservationQrPayload(res)
            : res.CodeQrTexte;
        var qrBytes = _qrCodeService.GenerateQrCodePng(payload, 10);
        var pdfBytes = _pdfService.GenerateReservationVoucherPdf(res, qrBytes);

return File(pdfBytes, "application/pdf", $"Bon_{res.Reference}.pdf");
    }

[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var clientId = GetCurrentClientId();
        var res = await _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre)
            .FirstOrDefaultAsync(r => r.Id == id && r.ClientId == clientId);

if (res == null) return NotFound();
        if (res.Statut == StatutReservation.EnAttente || res.Statut == StatutReservation.Confirmee)
        {
            res.Statut = StatutReservation.Annulee;
            await _context.SaveChangesAsync();
            await _emailService.SendReservationStatusNotificationAsync(res, "Annulation de réservation");
            await _logger.LogInfoAsync("FrontOffice", $"Réservation {res.Reference} annulée par le client.");
            TempData["Success"] = $"La réservation {res.Reference} a été annulée.";
        }
        return RedirectToAction(nameof(MesReservations));
    }
}
