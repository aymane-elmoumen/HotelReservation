using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string storedHash);
    Task<Employe?> AuthenticateEmployeAsync(string email, string password);
    Task<Client?> AuthenticateClientAsync(string email, string password);
    Task<Client> RegisterClientAsync(string nom, string prenom, string email, string telephone, string adresse, string numeroPiece, string password);
}
