using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;

namespace HotelReservation.Core.Models;

public class Paiement : EntiteBase, IAffichable
{
    private decimal _montant;

public int ReservationId { get; set; }
    public Reservation? Reservation { get; set; }

public decimal Montant
    {
        get => _montant;
        set
        {
            if (value <= 0)
                throw new HotelException("Le montant du paiement doit être strictement positif.");
            _montant = value;
        }
    }

public DateTime DatePaiement { get; set; } = DateTime.UtcNow;
    public ModePaiement Mode { get; set; } = ModePaiement.CarteBancaire;
    public StatutPaiement Statut { get; set; } = StatutPaiement.Paye;
    public string ReferenceTransaction { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

public string Afficher() => $"{ReferenceTransaction} | {Montant:N2} MAD ({Mode}) [{Statut}]";

public override string ObtenirResume() => Afficher();

public override bool EstValide() => ReservationId > 0 && Montant > 0;
}
