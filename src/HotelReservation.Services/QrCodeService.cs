using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using QRCoder;

namespace HotelReservation.Services;

public sealed class QrCodeService : IQrCodeService
{
    public string BuildReservationQrPayload(Reservation reservation)
    {
        return $"ATLAS-ROYAL|REF:{reservation.Reference}|CLIENT:{reservation.Client?.NomComplet ?? reservation.ClientId.ToString()}|CH:{reservation.Chambre?.Numero ?? reservation.ChambreId.ToString()}|DU:{reservation.DateArrivee:yyyy-MM-dd}|AU:{reservation.DateDepart:yyyy-MM-dd}|TOTAL:{reservation.MontantTotal:F2}MAD";
    }

public byte[] GenerateQrCodePng(string content, int pixelsPerModule = 10)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
        var pngQr = new PngByteQRCode(data);
        return pngQr.GetGraphic(pixelsPerModule);
    }
}
