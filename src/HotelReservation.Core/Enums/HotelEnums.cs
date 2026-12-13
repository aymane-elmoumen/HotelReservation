namespace HotelReservation.Core.Enums;

public enum RoleEmploye
{
    Admin = 1,
    Receptionniste = 2
}

public enum StatutChambre
{
    Disponible = 1,
    Occupee = 2,
    Maintenance = 3
}

public enum StatutReservation
{
    EnAttente = 1,
    Confirmee = 2,
    EnCours = 3,
    Terminee = 4,
    Annulee = 5
}

public enum ModePaiement
{
    CarteBancaire = 1,
    Especes = 2,
    Virement = 3
}

public enum StatutPaiement
{
    EnAttente = 1,
    Paye = 2,
    Rembourse = 3
}

public enum NiveauAlerte
{
    Info = 1,
    Avertissement = 2,
    Critique = 3
}
