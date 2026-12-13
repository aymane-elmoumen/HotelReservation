namespace HotelReservation.Core.Models;

public class ImageChambre : EntiteBase
{
    public int TypeChambreId { get; set; }
    public TypeChambre? TypeChambre { get; set; }

public string CheminFichier { get; set; } = string.Empty;
    public string Legende { get; set; } = string.Empty;
    public bool EstPrincipale { get; set; }

public override string ObtenirResume() => string.IsNullOrWhiteSpace(Legende) ? CheminFichier : Legende;
}
