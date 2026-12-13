using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models;

public class Alerte : EntiteBase
{
    public string Titre { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NiveauAlerte Niveau { get; set; } = NiveauAlerte.Info;
    public bool EstLue { get; set; }
    public int? ReservationId { get; set; }
    public int? ChambreId { get; set; }

public override string ObtenirResume() => $"[{Niveau}] {Titre} - {Message}";
}
