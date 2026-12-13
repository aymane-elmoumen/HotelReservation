namespace HotelReservation.Core.Models;

public class Client : Personne
{
    public string Adresse { get; set; } = string.Empty;
    public string NumeroPieceIdentite { get; set; } = string.Empty;
    public int PointsFidelite { get; set; }

public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

public Client()
    {
    }

public Client(string nom, string prenom, string email, string telephone, string adresse = "", string numeroPiece = "")
        : base(nom, prenom, email, telephone)
    {
        Adresse = adresse;
        NumeroPieceIdentite = numeroPiece;
    }

public Client(Client autre) : base(autre)
    {
        Adresse = autre.Adresse;
        NumeroPieceIdentite = autre.NumeroPieceIdentite;
        PointsFidelite = autre.PointsFidelite;
    }

public override string ObtenirRole() => "Client";

public override string Afficher()
    {
        return $"{base.Afficher()} | Pièce: {NumeroPieceIdentite} | Fidélité: {PointsFidelite} pts";
    }

public void AjouterPointsFidelite(int points)
    {
        if (points > 0)
            PointsFidelite += points;
    }
}
