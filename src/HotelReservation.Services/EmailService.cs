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

public sealed record EmailSendResult(bool SentViaSmtp, string? OutboxFilePath = null, string? SmtpError = null);

public sealed class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILoggerService _logger;
    private readonly string _outboxDir;

    public bool IsSmtpConfigured => !string.IsNullOrWhiteSpace(_settings.SmtpHost);
    public EmailSendResult? LastResult { get; private set; }

    public EmailService(EmailSettings settings, ILoggerService logger, string? outboxDir = null)
    {
        _settings = settings;
        _logger = logger;
        _outboxDir = string.IsNullOrWhiteSpace(outboxDir) ? AppPaths.OutboxDir : outboxDir;
        Directory.CreateDirectory(_outboxDir);
    }

    public Task SendEmailAsync(
        string toEmail,
        string subject,
        string htmlBody,
        byte[]? attachmentBytes = null,
        string? attachmentFileName = null)
        => SendEmailDetailedAsync(toEmail, subject, htmlBody, attachmentBytes, attachmentFileName);

    public async Task<EmailSendResult> SendEmailDetailedAsync(
        string toEmail,
        string subject,
        string htmlBody,
        byte[]? attachmentBytes = null,
        string? attachmentFileName = null)
    {
        var effectiveFromEmail = !string.IsNullOrWhiteSpace(_settings.FromEmail)
            && !(_settings.FromEmail == "noreply@hotel-atlas.ma" && _settings.Username.Contains('@'))
            ? _settings.FromEmail.Trim()
            : (_settings.Username.Contains('@') ? _settings.Username.Trim() : "noreply@hotel-atlas.ma");

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, effectiveFromEmail));
        message.To.Add(MailboxAddress.Parse(toEmail.Trim()));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = htmlBody };
        if (attachmentBytes != null && !string.IsNullOrWhiteSpace(attachmentFileName))
        {
            builder.Attachments.Add(attachmentFileName, attachmentBytes, new ContentType("application", "pdf"));
        }
        message.Body = builder.ToMessageBody();

        string? smtpError = null;
        if (!string.IsNullOrWhiteSpace(_settings.SmtpHost))
        {
            try
            {
                using var client = new SmtpClient { Timeout = 15000 };
                var socketOption = _settings.EnableSsl ? SecureSocketOptions.Auto : SecureSocketOptions.None;
                await client.ConnectAsync(_settings.SmtpHost.Trim(), _settings.SmtpPort, socketOption);
                if (!string.IsNullOrWhiteSpace(_settings.Username))
                    await client.AuthenticateAsync(_settings.Username.Trim(), _settings.Password);

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
                await _logger.LogInfoAsync("EmailService", $"Email SMTP envoyé à {toEmail} : {subject}");
                LastResult = new EmailSendResult(true);
                return LastResult;
            }
            catch (Exception ex)
            {
                smtpError = ex.Message;
                await _logger.LogWarningAsync("EmailService", $"Échec SMTP ({ex.Message}). Bascule vers la boîte locale.");
                if (!_settings.UseLocalOutboxFallback)
                    throw;
            }
        }

        var safeFile = $"{DateTime.Now:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.eml";
        var fullPath = Path.Combine(_outboxDir, safeFile);
        await message.WriteToAsync(fullPath);
        await _logger.LogInfoAsync("EmailService", $"Email enregistré dans outbox locale ({safeFile}) pour {toEmail} : {subject}");
        LastResult = new EmailSendResult(false, fullPath, smtpError);
        return LastResult;
    }

    public async Task SendReservationConfirmationAsync(Reservation reservation, byte[]? pdfVoucher = null)
    {
        if (reservation.Client == null || string.IsNullOrWhiteSpace(reservation.Client.Email))
            return;

        var subject = $"Confirmation de votre réservation {reservation.Reference} - Hôtel Atlas Royal";
        var body = $@"
            <div style='font-family:Poppins,Segoe UI,Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #e7e2d8;padding:28px;border-radius:12px;background:#ffffff;'>
                <div style='border-bottom:2px solid #7C6A46;padding-bottom:14px;margin-bottom:20px;'>
                    <h2 style='color:#7C6A46;margin:0;'>Hôtel Atlas Royal — Confirmation</h2>
                </div>
                <p style='color:#1a1a1a;'>Bonjour <strong>{reservation.Client.NomComplet}</strong>,</p>
                <p style='color:#4b5563;'>Nous avons le plaisir de confirmer votre réservation.</p>
                <div style='background:#faf8f5;border-radius:8px;padding:16px;margin:16px 0;'>
                    <ul style='list-style:none;padding:0;margin:0;line-height:1.8;color:#1a1a1a;'>
                        <li><strong>Référence :</strong> {reservation.Reference}</li>
                        <li><strong>Chambre :</strong> N° {reservation.Chambre?.Numero ?? "-"} ({reservation.Chambre?.TypeChambre?.Nom ?? "-"})</li>
                        <li><strong>Arrivée :</strong> {reservation.DateArrivee:dd/MM/yyyy}</li>
                        <li><strong>Départ :</strong> {reservation.DateDepart:dd/MM/yyyy}</li>
                        <li><strong>Montant Total :</strong> <span style='color:#7C6A46;font-weight:bold;'>{reservation.MontantTotal:N2} MAD</span></li>
                        <li><strong>Statut :</strong> {reservation.Statut}</li>
                    </ul>
                </div>
                <p style='color:#4b5563;'>Vous trouverez ci-joint (ou depuis votre espace client) votre bon de réservation PDF contenant votre QR Code d'arrivée.</p>
                <p style='color:#9ca3af;font-size:12px;margin-top:24px;'>Cordialement,<br/>L'équipe Hôtel Atlas Royal</p>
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
            <div style='font-family:Poppins,Segoe UI,Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #e7e2d8;padding:28px;border-radius:12px;background:#ffffff;'>
                <div style='border-bottom:2px solid #7C6A46;padding-bottom:14px;margin-bottom:20px;'>
                    <h2 style='color:#0f9d8a;margin:0;'>{titreNotification}</h2>
                </div>
                <p style='color:#1a1a1a;'>Bonjour <strong>{reservation.Client.NomComplet}</strong>,</p>
                <p style='color:#4b5563;'>Le statut de votre réservation <strong>{reservation.Reference}</strong> est désormais : <strong>{reservation.Statut}</strong>.</p>
                <p style='color:#4b5563;'>Chambre : N° {reservation.Chambre?.Numero ?? "-"} | Séjour du {reservation.DateArrivee:dd/MM/yyyy} au {reservation.DateDepart:dd/MM/yyyy}.</p>
                <p style='color:#9ca3af;font-size:12px;margin-top:24px;'>Hôtel Atlas Royal</p>
            </div>";

        await SendEmailAsync(reservation.Client.Email, subject, body);
    }
}
