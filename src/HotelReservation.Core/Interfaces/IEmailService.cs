using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody, byte[]? attachmentBytes = null, string? attachmentFileName = null);
    Task SendReservationConfirmationAsync(Reservation reservation, byte[]? pdfVoucher = null);
    Task SendReservationStatusNotificationAsync(Reservation reservation, string titreNotification);
}
