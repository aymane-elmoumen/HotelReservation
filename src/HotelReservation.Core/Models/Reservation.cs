using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;

namespace HotelReservation.Core.Models;

public class Reservation : EntiteBase, IAffichable
{
    private decimal _montantTotal;

public string Reference { get; set; } = string.Empty;
    public int ClientId { get; set; }
    public Client? Client { get; set; }

public int ChambreId { get; set; }
    public Chambre? Chambre { get; set; }

public DateTime DateArrivee { get; set; }
    public DateTime DateDepart { get; set; }
    public int NombrePersonnes { get; set; } = 1;

public decimal MontantTotal
    {
        get => _montantTotal;
        set
        {
            if (value < 0)
                throw new HotelException("Le montant total ne peut pas être négatif.");
            _montantTotal = value;
        }
    }

public StatutReservation Statut { get; set; } = StatutReservation.EnAttente;
    public string Commentaires { get; set; } = string.Empty;
    public string CodeQrTexte { get; set; } = string.Empty;

public ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();

public int CalculerNombreNuits()
    {
        var nuits = (DateDepart.Date - DateArrivee.Date).Days;
        return nuits > 0 ? nuits : 1;
    }

public decimal MontantPaye => Paiements
        .Where(p => p.Statut == StatutPaiement.Paye)
        .Sum(p => p.Montant);

public decimal ResteAPayer => Math.Max(0, MontantTotal - MontantPaye);

public string Afficher() => $"{Reference} | {Client?.NomComplet ?? "Client"} | Ch.{Chambre?.Numero ?? "?"} | {DateArrivee:dd/MM/yyyy} -> {DateDepart:dd/MM/yyyy} [{Statut}]";

public override string ObtenirResume() => Afficher();

public override bool EstValide()
    {
        return ClientId > 0
               && ChambreId > 0
               && DateDepart.Date > DateArrivee.Date
               && NombrePersonnes > 0;
    }
}
