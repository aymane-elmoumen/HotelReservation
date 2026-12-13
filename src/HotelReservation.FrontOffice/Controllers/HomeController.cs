using System.Diagnostics;
using HotelReservation.Data;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.FrontOffice.Controllers;

public class HomeController : Controller
{
    private readonly HotelDbContext _context;

public HomeController(HotelDbContext context)
    {
        _context = context;
    }

public async Task<IActionResult> Index()
    {
        try
        {
            var types = await _context.TypesChambres
                .Include(t => t.Images)
                .OrderBy(t => t.TarifParNuit)
                .ToListAsync();
            return View(types);
        }
        catch (Exception ex)
        {
            ViewBag.DbError = $"Base MySQL non connectée : {ex.Message}";
            return View(new List<HotelReservation.Core.Models.TypeChambre>());
        }
    }

public IActionResult Privacy() => View();

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
