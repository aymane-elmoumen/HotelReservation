using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Services;

public sealed class AlerteService
{
    private readonly HotelDbContext _context;

public AlerteService(HotelDbContext context)
    {
        _context = context;
    }

public async Task<int> SynchroniserAlertesAutomatiquesAsync()
    {
        var today = DateTime.Today;
        int ajoutes = 0;

var arrivees = await _context.Reservations
            .Include(r => r.Client)
            .Where(r => r.DateArrivee.Date == today
                     && (r.Statut == StatutReservation.Confirmee || r.Statut == StatutReservation.EnAttente))
            .ToListAsync();

foreach (var res in arrivees)
        {
            var titre = $"Arrivée aujourd'hui : {res.Reference}";
            bool exists = await _context.Alertes.AnyAsync(a => a.ReservationId == res.Id && a.Titre == titre && !a.EstLue);
            if (!exists)
            {
                await _context.Alertes.AddAsync(new Alerte
                {
                    Titre = titre,
                    Message = $"Le client {res.Client?.NomComplet} est attendu aujourd'hui.",
                    Niveau = NiveauAlerte.Info,
                    ReservationId = res.Id
                });
                ajoutes++;
            }
        }

var maint = await _context.Chambres
            .Where(c => c.Statut == StatutChambre.Maintenance)
            .ToListAsync();

foreach (var ch in maint)
        {
            var titre = $"Chambre {ch.Numero} en maintenance";
            bool exists = await _context.Alertes.AnyAsync(a => a.ChambreId == ch.Id && a.Titre == titre && !a.EstLue);
            if (!exists)
            {
                await _context.Alertes.AddAsync(new Alerte
                {
                    Titre = titre,
                    Message = $"La chambre {ch.Numero} (étage {ch.Etage}) est indisponible pour maintenance.",
                    Niveau = NiveauAlerte.Critique,
                    ChambreId = ch.Id
                });
                ajoutes++;
            }
        }

var reservations = await _context.Reservations
            .Include(r => r.Paiements)
            .Where(r => r.Statut == StatutReservation.EnCours || r.Statut == StatutReservation.Confirmee)
            .ToListAsync();

foreach (var res in reservations.Where(r => r.ResteAPayer > 0 && r.DateArrivee.Date <= today))
        {
            var titre = $"Solde à encaisser : {res.Reference}";
            bool exists = await _context.Alertes.AnyAsync(a => a.ReservationId == res.Id && a.Titre == titre && !a.EstLue);
            if (!exists)
            {
                await _context.Alertes.AddAsync(new Alerte
                {
                    Titre = titre,
                    Message = $"Reste à payer : {res.ResteAPayer:N2} MAD pour la réservation {res.Reference}.",
                    Niveau = NiveauAlerte.Avertissement,
                    ReservationId = res.Id
                });
                ajoutes++;
            }
        }

if (ajoutes > 0)
            await _context.SaveChangesAsync();

return ajoutes;
    }
}
