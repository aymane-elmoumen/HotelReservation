using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface IPdfService
{
    byte[] GenerateReservationVoucherPdf(Reservation reservation, byte[] qrCodePng);
    Task<string> SaveReservationVoucherPdfAsync(Reservation reservation, byte[] qrCodePng, string outputDirectory);
}
