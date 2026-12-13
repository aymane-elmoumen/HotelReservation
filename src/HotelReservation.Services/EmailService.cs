using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace HotelReservation.Services;

public class EmailSettings
{
    public string SmtpHost { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public bool EnableSsl { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FromEmail { get; set; } = "noreply@hotel-atlas.ma";
    public string FromName { get; set; } = "Hôtel Atlas Royal";
    public bool UseLocalOutboxFallback { get; set; } = true;
}

public sealed class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILoggerService _logger;
    private readonly string _outboxDir;

public EmailService(EmailSettings settings, ILoggerService logger, string? outboxDir = null)
    {
        _settings = settings;
        _logger = logger;
        _outboxDir = string.IsNullOrWhiteSpace(outboxDir) ? AppPaths.OutboxDir : outboxDir;
        Directory.CreateDirectory(_outboxDir);
    }

public async Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlBody,
        byte[]? attachmentBytes = null,
        string? attachmentFileName = null)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;

var builder = new BodyBuilder { HtmlBody = htmlBody };
        if (attachmentBytes != null && !string.IsNullOrWhiteSpace(attachmentFileName))
        {
            builder.Attachments.Add(attachmentFileName, attachmentBytes, new ContentType("application", "pdf"));
        }
        message.Body = builder.ToMessageBody();

if (!string.IsNullOrWhiteSpace(_settings.SmtpHost))
        {
            try
            {
                using var client = new SmtpClient();
                var socketOption = _settings.EnableSsl ? SecureSocketOptions.StartTlsWhenAvailable : SecureSocketOptions.None;
                await client.ConnectAsync(_settings.SmtpHost, _settings.SmtpPort, socketOption);
                if (!string.IsNullOrWhiteSpace(_settings.Username))
                    await client.AuthenticateAsync(_settings.Username, _settings.Password);

await client.SendAsync(message);
                await client.DisconnectAsync(true);
                await _logger.LogInfoAsync("EmailService", $"Email SMTP envoyé à {toEmail} : {subject}");
                return;
            }
            catch (Exception ex)
            {
                await _logger.LogWarningAsync("EmailService", $"Échec SMTP ({ex.Message}). Bascule vers la boîte locale.");
                if (!_settings.UseLocalOutboxFallback)
                    throw;
            }
        }

var safeFile = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.eml";
        var fullPath = Path.Combine(_outboxDir, safeFile);
        await message.WriteToAsync(fullPath);
        await _logger.LogInfoAsync("EmailService", $"Email enregistré dans outbox locale ({safeFile}) pour {toEmail} : {subject}");
    }

public async Task SendReservationConfirmationAsync(Reservation reservation, byte[]? pdfVoucher = null)
    {
        if (reservation.Client == null || string.IsNullOrWhiteSpace(reservation.Client.Email))
            return;

var subject = $"Confirmation de votre réservation {reservation.Reference} - Hôtel Atlas Royal";
        var body = $@"
            <div style='font-family:Segoe UI,Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #e2e8f0;padding:24px;border-radius:8px;'>
                <h2 style='color:#1e3a8a;'>Confirmation de Réservation</h2>
                <p>Bonjour <strong>{reservation.Client.NomComplet}</strong>,</p>
                <p>Nous avons bien enregistré votre réservation à l'Hôtel Atlas Royal.</p>
                <ul>
                    <li><strong>Référence :</strong> {reservation.Reference}</li>
                    <li><strong>Chambre :</strong> N° {reservation.Chambre?.Numero ?? "-"} ({reservation.Chambre?.TypeChambre?.Nom ?? "-"})</li>
                    <li><strong>Arrivée :</strong> {reservation.DateArrivee:dd/MM/yyyy}</li>
                    <li><strong>Départ :</strong> {reservation.DateDepart:dd/MM/yyyy}</li>
                    <li><strong>Montant Total :</strong> {reservation.MontantTotal:N2} MAD</li>
                    <li><strong>Statut :</strong> {reservation.Statut}</li>
                </ul>
                <p>Vous trouverez ci-joint (ou depuis votre espace client) votre bon de réservation PDF contenant votre QR Code.</p>
                <p style='color:#64748b;font-size:12px;'>Cordialement,<br/>L'équipe Hôtel Atlas Royal</p>
            </div>";

await SendEmailAsync(
            reservation.Client.Email,
            subject,
            body,
            pdfVoucher,
            pdfVoucher != null ? $"Bon_{reservation.Reference}.pdf" : null);
    }

public async Task SendReservationStatusNotificationAsync(Reservation reservation, string titreNotification)
    {
        if (reservation.Client == null || string.IsNullOrWhiteSpace(reservation.Client.Email))
            return;

var subject = $"{titreNotification} — Réservation {reservation.Reference}";
        var body = $@"
            <div style='font-family:Segoe UI,Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #e2e8f0;padding:24px;border-radius:8px;'>
                <h2 style='color:#0f766e;'>{titreNotification}</h2>
                <p>Bonjour <strong>{reservation.Client.NomComplet}</strong>,</p>
                <p>Le statut de votre réservation <strong>{reservation.Reference}</strong> est désormais : <strong>{reservation.Statut}</strong>.</p>
                <p>Chambre : N° {reservation.Chambre?.Numero ?? "-"} | Séjour du {reservation.DateArrivee:dd/MM/yyyy} au {reservation.DateDepart:dd/MM/yyyy}.</p>
                <p style='color:#64748b;font-size:12px;'>Hôtel Atlas Royal</p>
            </div>";

await SendEmailAsync(reservation.Client.Email, subject, body);
    }
}
