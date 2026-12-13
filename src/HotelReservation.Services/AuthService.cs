using System.Security.Cryptography;
using HotelReservation.Core.Common;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Services;

public sealed class AuthService : IAuthService
{
    private readonly HotelDbContext _context;
    private readonly ILoggerService _logger;

public AuthService(HotelDbContext context, ILoggerService logger)
    {
        _context = context;
        _logger = logger;
    }

public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new HotelException("Le mot de passe ne peut pas être vide.");

byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

public bool VerifyPassword(string password, string storedHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
            return false;

var parts = storedHash.Split('.');
        if (parts.Length != 2)
            return false;

try
        {
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }

public async Task<Employe?> AuthenticateEmployeAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

var normalized = email.Trim().ToLowerInvariant();
        var employe = await _context.Employes
            .FirstOrDefaultAsync(e => e.Email == normalized && e.EstActif);

if (employe == null || !VerifyPassword(password, employe.MotDePasseHash))
        {
            await _logger.LogWarningAsync("AuthBackOffice", $"Échec de connexion employé pour {normalized}");
            return null;
        }

await _logger.LogInfoAsync("AuthBackOffice", $"Connexion réussie de {employe.NomComplet} ({employe.Role})");
        return employe;
    }

public async Task<Client?> AuthenticateClientAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

var normalized = email.Trim().ToLowerInvariant();
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == normalized);

if (client == null || !VerifyPassword(password, client.MotDePasseHash))
        {
            await _logger.LogWarningAsync("AuthFrontOffice", $"Échec de connexion client pour {normalized}");
            return null;
        }

await _logger.LogInfoAsync("AuthFrontOffice", $"Connexion client réussie : {client.NomComplet}");
        return client;
    }

public async Task<Client> RegisterClientAsync(
        string nom,
        string prenom,
        string email,
        string telephone,
        string adresse,
        string numeroPiece,
        string password)
    {
        var normalized = email.Trim().ToLowerInvariant();
        if (await _context.Clients.AnyAsync(c => c.Email == normalized))
            throw new HotelException("Un compte client existe déjà avec cet email.");

var client = new Client(nom, prenom, normalized, telephone, adresse, numeroPiece)
        {
            MotDePasseHash = HashPassword(password)
        };

await _context.Clients.AddAsync(client);
        await _context.SaveChangesAsync();
        await _logger.LogInfoAsync("AuthFrontOffice", $"Nouveau compte client créé : {client.Email}");
        return client;
    }
}
