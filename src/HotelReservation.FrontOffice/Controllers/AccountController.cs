using System.Security.Claims;
using HotelReservation.Core.Common;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public class AccountController : Controller
{
    private readonly IAuthService _authService;

public AccountController(IAuthService authService)
    {
        _authService = authService;
    }

[HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

var client = await _authService.AuthenticateClientAsync(model.Email, model.Password);
        if (client == null)
        {
            ModelState.AddModelError("", "Email ou mot de passe incorrect.");
            return View(model);
        }

await SignInClientAsync(client);

if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

return RedirectToAction("Index", "Chambres");
    }

[HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

try
        {
            var client = await _authService.RegisterClientAsync(
                model.Nom,
                model.Prenom,
                model.Email,
                model.Telephone,
                model.Adresse,
                model.NumeroPieceIdentite,
                model.Password);

await SignInClientAsync(client);
            TempData["Success"] = $"Bienvenue {client.NomComplet} ! Votre compte a été créé avec succès.";
            return RedirectToAction("Index", "Chambres");
        }
        catch (HotelException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(model);
        }
    }

[HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

private async Task SignInClientAsync(Client client)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, client.Id.ToString()),
            new(ClaimTypes.Name, client.NomComplet),
            new(ClaimTypes.Email, client.Email),
            new(ClaimTypes.Role, "Client")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
    }
}
