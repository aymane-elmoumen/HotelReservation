using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Data;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.FrontOffice.Controllers;

public class ChambresController : Controller
{
    private readonly HotelDbContext _context;
    private readonly HotelDataService _dataService;

public ChambresController(HotelDbContext context, HotelDataService dataService)
    {
        _context = context;
        _dataService = dataService;
    }

public async Task<IActionResult> Index(ChambresSearchViewModel model)
    {
        if (model.DateDepart <= model.DateArrivee)
            model.DateDepart = model.DateArrivee.AddDays(1);
        if (model.PageNumber < 1) model.PageNumber = 1;

model.TypesChambres = await _context.TypesChambres.OrderBy(t => t.TarifParNuit).ToListAsync();

var disponibles = await _dataService.GetChambresDisponiblesAsync(
            model.DateArrivee,
            model.DateDepart,
            model.TypeChambreId,
            model.NombrePersonnes);

IEnumerable<Core.Models.Chambre> filtered = disponibles;
        if (!string.IsNullOrWhiteSpace(model.SearchTerm))
        {
            var term = model.SearchTerm.Trim().ToLowerInvariant();
            filtered = filtered.Where(c =>
                c.Numero.ToLowerInvariant().Contains(term) ||
                (c.TypeChambre?.Nom.ToLowerInvariant().Contains(term) ?? false) ||
                (c.TypeChambre?.Equipements.ToLowerInvariant().Contains(term) ?? false));
        }

filtered = (model.SortBy?.ToLowerInvariant()) switch
        {
            "numero" => model.SortDescending ? filtered.OrderByDescending(c => c.Numero) : filtered.OrderBy(c => c.Numero),
            "capacite" => model.SortDescending
                ? filtered.OrderByDescending(c => c.TypeChambre?.CapaciteMax ?? 0)
                : filtered.OrderBy(c => c.TypeChambre?.CapaciteMax ?? 0),
            _ => model.SortDescending
                ? filtered.OrderByDescending(c => c.TypeChambre?.TarifParNuit ?? 0)
                : filtered.OrderBy(c => c.TypeChambre?.TarifParNuit ?? 0)
        };

var allItems = filtered.ToList();
        const int pageSize = 6;
        model.Resultats = new PagedResult<Core.Models.Chambre>
        {
            TotalCount = allItems.Count,
            PageNumber = model.PageNumber,
            PageSize = pageSize,
            Items = allItems.Skip((model.PageNumber - 1) * pageSize).Take(pageSize).ToList()
        };

return View(model);
    }

public async Task<IActionResult> Details(int id, DateTime? arrivee, DateTime? depart)
    {
        var chambre = await _context.Chambres
            .Include(c => c.TypeChambre)
                .ThenInclude(t => t!.Images)
            .FirstOrDefaultAsync(c => c.Id == id && c.EstActive && c.Statut != StatutChambre.Maintenance);

if (chambre == null) return NotFound();

ViewBag.DateArrivee = (arrivee ?? DateTime.Today.AddDays(1)).ToString("yyyy-MM-dd");
        ViewBag.DateDepart = (depart ?? DateTime.Today.AddDays(3)).ToString("yyyy-MM-dd");
        return View(chambre);
    }
}
