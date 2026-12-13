using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models;

public class Employe : Personne
{
    private decimal _salaire;

public string Matricule { get; set; } = string.Empty;
    public string Poste { get; set; } = "Réceptionniste";
    public RoleEmploye Role { get; set; } = RoleEmploye.Receptionniste;
    public bool EstActif { get; set; } = true;

public decimal Salaire
    {
        get => _salaire;
        set
        {
            if (value < 0)
                throw new HotelException("Le salaire ne peut pas être négatif.");
            _salaire = value;
        }
    }

public Employe()
    {
    }

public Employe(string nom, string prenom, string email, string telephone, string matricule, string poste, RoleEmploye role, decimal salaire)
        : base(nom, prenom, email, telephone)
    {
        Matricule = matricule;
        Poste = poste;
        Role = role;
        Salaire = salaire;
    }

public override string ObtenirRole() => Role == RoleEmploye.Admin ? "Administrateur" : "Employé";

public override string Afficher()
    {
        return $"{base.Afficher()} | Matricule: {Matricule} | Poste: {Poste}";
    }
}
