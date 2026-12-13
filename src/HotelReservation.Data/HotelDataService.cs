using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Data;

public class HotelDataService
{
    private readonly HotelDbContext _context;

public HotelDataService(HotelDbContext context)
    {
        _context = context;
    }

public async Task<bool> IsChambreDisponibleAsync(
        int chambreId,
        DateTime dateArrivee,
        DateTime dateDepart,
        int? excludeReservationId = null)
    {
        var chambre = await _context.Chambres.FirstOrDefaultAsync(c => c.Id == chambreId);
        if (chambre == null || !chambre.EstActive || chambre.Statut == StatutChambre.Maintenance)
            return false;

var start = dateArrivee.Date;
        var end = dateDepart.Date;

var hasOverlap = await _context.Reservations.AnyAsync(r =>
            r.ChambreId == chambreId
            && r.Id != (excludeReservationId ?? 0)
            && r.Statut != StatutReservation.Annulee
            && r.Statut != StatutReservation.Terminee
            && r.DateArrivee < end
            && r.DateDepart > start);

return !hasOverlap;
    }

public async Task<List<Chambre>> GetChambresDisponiblesAsync(
        DateTime dateArrivee,
        DateTime dateDepart,
        int? typeChambreId = null,
        int nombrePersonnes = 1)
    {
        var start = dateArrivee.Date;
        var end = dateDepart.Date;

var occupiedRoomIds = await _context.Reservations
            .Where(r => r.Statut != StatutReservation.Annulee
                     && r.Statut != StatutReservation.Terminee
                     && r.DateArrivee < end
                     && r.DateDepart > start)
            .Select(r => r.ChambreId)
            .Distinct()
            .ToListAsync();

var query = _context.Chambres
            .Include(c => c.TypeChambre)
            .ThenInclude(t => t!.Images)
            .Where(c => c.EstActive
                     && c.Statut != StatutChambre.Maintenance
                     && !occupiedRoomIds.Contains(c.Id)
                     && c.TypeChambre != null
                     && c.TypeChambre.CapaciteMax >= nombrePersonnes);

if (typeChambreId.HasValue && typeChambreId.Value > 0)
            query = query.Where(c => c.TypeChambreId == typeChambreId.Value);

return await query.OrderBy(c => c.TypeChambre!.TarifParNuit).ThenBy(c => c.Numero).ToListAsync();
    }

public async Task<PagedResult<Employe>> GetEmployesPagedAsync(
        QueryParameters queryParams,
        RoleEmploye? roleFilter = null)
    {
        var query = _context.Employes.AsNoTracking().AsQueryable();

if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var term = queryParams.SearchTerm.Trim().ToLower();
            query = query.Where(e =>
                e.Nom.ToLower().Contains(term) ||
                e.Prenom.ToLower().Contains(term) ||
                e.Email.ToLower().Contains(term) ||
                e.Matricule.ToLower().Contains(term) ||
                e.Poste.ToLower().Contains(term));
        }

if (roleFilter.HasValue)
            query = query.Where(e => e.Role == roleFilter.Value);

query = (queryParams.SortBy?.ToLowerInvariant()) switch
        {
            "nom" => queryParams.SortDescending ? query.OrderByDescending(e => e.Nom) : query.OrderBy(e => e.Nom),
            "salaire" => queryParams.SortDescending ? query.OrderByDescending(e => e.Salaire) : query.OrderBy(e => e.Salaire),
            "matricule" => queryParams.SortDescending ? query.OrderByDescending(e => e.Matricule) : query.OrderBy(e => e.Matricule),
            _ => queryParams.SortDescending ? query.OrderByDescending(e => e.Id) : query.OrderBy(e => e.Id)
        };

return await query.ToPagedResultAsync(queryParams.PageNumber, queryParams.PageSize);
    }

public async Task<PagedResult<Client>> GetClientsPagedAsync(QueryParameters queryParams)
    {
        var query = _context.Clients.AsNoTracking().AsQueryable();

if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var term = queryParams.SearchTerm.Trim().ToLower();
            query = query.Where(c =>
                c.Nom.ToLower().Contains(term) ||
                c.Prenom.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                c.Telephone.ToLower().Contains(term) ||
                c.NumeroPieceIdentite.ToLower().Contains(term));
        }

query = (queryParams.SortBy?.ToLowerInvariant()) switch
        {
            "nom" => queryParams.SortDescending ? query.OrderByDescending(c => c.Nom) : query.OrderBy(c => c.Nom),
            "fidelite" => queryParams.SortDescending ? query.OrderByDescending(c => c.PointsFidelite) : query.OrderBy(c => c.PointsFidelite),
            "email" => queryParams.SortDescending ? query.OrderByDescending(c => c.Email) : query.OrderBy(c => c.Email),
            _ => queryParams.SortDescending ? query.OrderByDescending(c => c.Id) : query.OrderBy(c => c.Id)
        };

return await query.ToPagedResultAsync(queryParams.PageNumber, queryParams.PageSize);
    }

public async Task<PagedResult<Chambre>> GetChambresPagedAsync(
        QueryParameters queryParams,
        StatutChambre? statutFilter = null,
        int? typeChambreId = null)
    {
        var query = _context.Chambres
            .Include(c => c.TypeChambre)
            .AsNoTracking()
            .AsQueryable();

if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var term = queryParams.SearchTerm.Trim().ToLower();
            query = query.Where(c =>
                c.Numero.ToLower().Contains(term) ||
                (c.TypeChambre != null && c.TypeChambre.Nom.ToLower().Contains(term)));
        }

if (statutFilter.HasValue)
            query = query.Where(c => c.Statut == statutFilter.Value);

if (typeChambreId.HasValue && typeChambreId.Value > 0)
            query = query.Where(c => c.TypeChambreId == typeChambreId.Value);

query = (queryParams.SortBy?.ToLowerInvariant()) switch
        {
            "numero" => queryParams.SortDescending ? query.OrderByDescending(c => c.Numero) : query.OrderBy(c => c.Numero),
            "etage" => queryParams.SortDescending ? query.OrderByDescending(c => c.Etage) : query.OrderBy(c => c.Etage),
            "tarif" => queryParams.SortDescending
                ? query.OrderByDescending(c => c.TypeChambre != null ? c.TypeChambre.TarifParNuit : 0)
                : query.OrderBy(c => c.TypeChambre != null ? c.TypeChambre.TarifParNuit : 0),
            _ => query.OrderBy(c => c.Numero)
        };

return await query.ToPagedResultAsync(queryParams.PageNumber, queryParams.PageSize);
    }

public async Task<PagedResult<Reservation>> GetReservationsPagedAsync(
        QueryParameters queryParams,
        StatutReservation? statutFilter = null,
        int? clientIdFilter = null)
    {
        var query = _context.Reservations
            .Include(r => r.Client)
            .Include(r => r.Chambre)
                .ThenInclude(c => c!.TypeChambre)
            .Include(r => r.Paiements)
            .AsSplitQuery()
            .AsNoTracking()
            .AsQueryable();

if (clientIdFilter.HasValue)
            query = query.Where(r => r.ClientId == clientIdFilter.Value);

if (statutFilter.HasValue)
            query = query.Where(r => r.Statut == statutFilter.Value);

if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var term = queryParams.SearchTerm.Trim().ToLower();
            query = query.Where(r =>
                r.Reference.ToLower().Contains(term) ||
                (r.Client != null && (r.Client.Nom.ToLower().Contains(term) || r.Client.Prenom.ToLower().Contains(term) || r.Client.Email.ToLower().Contains(term))) ||
                (r.Chambre != null && r.Chambre.Numero.ToLower().Contains(term)));
        }

query = (queryParams.SortBy?.ToLowerInvariant()) switch
        {
            "date" => queryParams.SortDescending ? query.OrderByDescending(r => r.DateArrivee) : query.OrderBy(r => r.DateArrivee),
            "montant" => queryParams.SortDescending ? query.OrderByDescending(r => r.MontantTotal) : query.OrderBy(r => r.MontantTotal),
            "reference" => queryParams.SortDescending ? query.OrderByDescending(r => r.Reference) : query.OrderBy(r => r.Reference),
            _ => queryParams.SortDescending ? query.OrderByDescending(r => r.Id) : query.OrderByDescending(r => r.DateCreation)
        };

return await query.ToPagedResultAsync(queryParams.PageNumber, queryParams.PageSize);
    }

public async Task<PagedResult<Paiement>> GetPaiementsPagedAsync(
        QueryParameters queryParams,
        StatutPaiement? statutFilter = null,
        ModePaiement? modeFilter = null)
    {
        var query = _context.Paiements
            .Include(p => p.Reservation)
                .ThenInclude(r => r!.Client)
            .AsNoTracking()
            .AsQueryable();

if (statutFilter.HasValue)
            query = query.Where(p => p.Statut == statutFilter.Value);

if (modeFilter.HasValue)
            query = query.Where(p => p.Mode == modeFilter.Value);

if (!string.IsNullOrWhiteSpace(queryParams.SearchTerm))
        {
            var term = queryParams.SearchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.ReferenceTransaction.ToLower().Contains(term) ||
                (p.Reservation != null && p.Reservation.Reference.ToLower().Contains(term)));
        }

query = (queryParams.SortBy?.ToLowerInvariant()) switch
        {
            "montant" => queryParams.SortDescending ? query.OrderByDescending(p => p.Montant) : query.OrderBy(p => p.Montant),
            "date" => queryParams.SortDescending ? query.OrderByDescending(p => p.DatePaiement) : query.OrderBy(p => p.DatePaiement),
            _ => query.OrderByDescending(p => p.DatePaiement)
        };

return await query.ToPagedResultAsync(queryParams.PageNumber, queryParams.PageSize);
    }

public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var today = DateTime.Today;
        var chambres = await _context.Chambres.Include(c => c.TypeChambre).AsNoTracking().ToListAsync();
        var reservations = await _context.Reservations.Include(r => r.Paiements).AsNoTracking().ToListAsync();
        var types = await _context.TypesChambres.AsNoTracking().ToListAsync();

var totalChambres = chambres.Count;
        var dispo = chambres.Count(c => c.Statut == StatutChambre.Disponible);
        var occupee = chambres.Count(c => c.Statut == StatutChambre.Occupee);
        var maint = chambres.Count(c => c.Statut == StatutChambre.Maintenance);

var ca = await _context.Paiements
            .Where(p => p.Statut == StatutPaiement.Paye)
            .SumAsync(p => (decimal?)p.Montant) ?? 0m;

var totalAttendu = reservations
            .Where(r => r.Statut != StatutReservation.Annulee)
            .Sum(r => r.ResteAPayer);

var stats = new DashboardStats
        {
            TotalChambres = totalChambres,
            ChambresDisponibles = dispo,
            ChambresOccupees = occupee,
            ChambresMaintenance = maint,
            TauxOccupationPourcent = totalChambres == 0 ? 0 : Math.Round((double)occupee / totalChambres * 100, 1),
            TotalClients = await _context.Clients.CountAsync(),
            TotalReservations = reservations.Count,
            ReservationsActives = reservations.Count(r => r.Statut == StatutReservation.Confirmee || r.Statut == StatutReservation.EnCours),
            ArriveesAujourdhui = reservations.Count(r => r.DateArrivee.Date == today && r.Statut != StatutReservation.Annulee),
            DepartsAujourdhui = reservations.Count(r => r.DateDepart.Date == today && r.Statut != StatutReservation.Annulee),
            ChiffreAffairesEncaisse = ca,
            MontantEnAttente = totalAttendu,
            AlertesNonLues = await _context.Alertes.CountAsync(a => !a.EstLue)
        };

foreach (var type in types)
        {
            var roomIds = chambres.Where(c => c.TypeChambreId == type.Id).Select(c => c.Id).ToHashSet();
            stats.RepartitionParType.Add(new TypeChambreStat
            {
                NomType = type.Nom,
                NombreChambres = roomIds.Count,
                NombreReservations = reservations.Count(r => roomIds.Contains(r.ChambreId))
            });
        }

return stats;
    }

public async Task<string> GenerateNextReservationReferenceAsync()
    {
        var year = DateTime.UtcNow.Year;
        var count = await _context.Reservations.CountAsync() + 1;
        string reference;
        do
        {
            reference = $"RES-{year}-{count:D4}";
            count++;
        } while (await _context.Reservations.AnyAsync(r => r.Reference == reference));

return reference;
    }
}
