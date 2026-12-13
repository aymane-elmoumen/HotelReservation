using HotelReservation.Core.Common;
using HotelReservation.Core.Interfaces;

namespace HotelReservation.Core.Models;

public abstract class Personne : EntiteBase, IAffichable
{

private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _email = string.Empty;

protected string _telephone = string.Empty;

private static int _nombreTotalPersonnes;
    public static int NombreTotalPersonnes => _nombreTotalPersonnes;

public string Nom
    {
        get => _nom;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new HotelException("Le nom est obligatoire.");
            _nom = value.Trim();
        }
    }

public string Prenom
    {
        get => _prenom;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new HotelException("Le prénom est obligatoire.");
            _prenom = value.Trim();
        }
    }

public string Email
    {
        get => _email;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new HotelException("L'adresse email est invalide.");
            _email = value.Trim().ToLowerInvariant();
        }
    }

public string Telephone
    {
        get => _telephone;
        set => _telephone = value?.Trim() ?? string.Empty;
    }

public string MotDePasseHash { get; set; } = string.Empty;

public string NomComplet => $"{Prenom} {Nom}".Trim();

protected Personne()
    {
        _nombreTotalPersonnes++;
    }

protected Personne(string nom, string prenom, string email, string telephone) : this()
    {
        Nom = nom;
        Prenom = prenom;
        Email = email;
        Telephone = telephone;
    }

protected Personne(Personne autre) : this()
    {
        if (autre == null) throw new ArgumentNullException(nameof(autre));
        _nom = autre._nom;
        _prenom = autre._prenom;
        _email = autre._email;
        _telephone = autre._telephone;
        MotDePasseHash = autre.MotDePasseHash;
    }

public abstract string ObtenirRole();

public virtual string Afficher()
    {
        return $"{NomComplet} [{ObtenirRole()}] - {Email}";
    }

public override string ObtenirResume()
    {
        return Afficher();
    }

public override bool EstValide()
    {
        return !string.IsNullOrWhiteSpace(Nom)
               && !string.IsNullOrWhiteSpace(Prenom)
               && !string.IsNullOrWhiteSpace(Email);
    }

public override string ToString()
    {
        return ObtenirResume();
    }

public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
            return false;

var autre = (Personne)obj;
        if (Id > 0 && autre.Id > 0)
            return Id == autre.Id;

return string.Equals(Email, autre.Email, StringComparison.OrdinalIgnoreCase);
    }

public override int GetHashCode()
    {
        return Id > 0 ? Id.GetHashCode() : Email.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }
}
