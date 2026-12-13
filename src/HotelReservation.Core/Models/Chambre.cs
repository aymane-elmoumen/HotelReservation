using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;

namespace HotelReservation.Core.Models;

public class Chambre : EntiteBase, IAffichable
{
    public string Numero { get; set; } = string.Empty;
    public int Etage { get; set; } = 1;
    public int TypeChambreId { get; set; }
    public TypeChambre? TypeChambre { get; set; }
    public StatutChambre Statut { get; set; } = StatutChambre.Disponible;
    public bool EstActive { get; set; } = true;

public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

public string Afficher() => $"Chambre {Numero} (Étage {Etage}) - {TypeChambre?.Nom ?? "N/A"} [{Statut}]";

public override string ObtenirResume() => Afficher();

public override bool EstValide() => !string.IsNullOrWhiteSpace(Numero) && TypeChambreId > 0;
}
