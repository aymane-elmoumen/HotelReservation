using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface IQrCodeService
{
    string BuildReservationQrPayload(Reservation reservation);
    byte[] GenerateQrCodePng(string content, int pixelsPerModule = 10);
}
