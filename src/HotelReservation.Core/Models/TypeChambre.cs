using HotelReservation.Core.Common;
using HotelReservation.Core.Interfaces;

namespace HotelReservation.Core.Models;

public class TypeChambre : EntiteBase, IAffichable
{
    private decimal _tarifParNuit;
    private int _capaciteMax = 2;

public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double SurfaceM2 { get; set; } = 25;
    public string Equipements { get; set; } = "Wi-Fi, Climatisation, TV";

public decimal TarifParNuit
    {
        get => _tarifParNuit;
        set
        {
            if (value < 0)
                throw new HotelException("Le tarif par nuit ne peut pas être négatif.");
            _tarifParNuit = value;
        }
    }

public int CapaciteMax
    {
        get => _capaciteMax;
        set
        {
            if (value <= 0)
                throw new HotelException("La capacité maximale doit être supérieure à 0.");
            _capaciteMax = value;
        }
    }

public ICollection<ImageChambre> Images { get; set; } = new List<ImageChambre>();
    public ICollection<Chambre> Chambres { get; set; } = new List<Chambre>();

public string Afficher() => $"{Nom} - {TarifParNuit:N2} MAD/nuit ({CapaciteMax} pers.)";

public override string ObtenirResume() => Afficher();

public override bool EstValide() => !string.IsNullOrWhiteSpace(Nom) && TarifParNuit >= 0 && CapaciteMax > 0;
}
