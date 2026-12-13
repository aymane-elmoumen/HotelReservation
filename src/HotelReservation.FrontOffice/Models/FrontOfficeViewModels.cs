using System.ComponentModel.DataAnnotations;
using HotelReservation.Core.Common;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;

namespace HotelReservation.FrontOffice.Models;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Nom { get; set; } = string.Empty;

[Required(ErrorMessage = "Le prénom est obligatoire.")]
    public string Prenom { get; set; } = string.Empty;

[Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "Format email invalide.")]
    public string Email { get; set; } = string.Empty;

[Required(ErrorMessage = "Le téléphone est obligatoire.")]
    public string Telephone { get; set; } = string.Empty;

public string Adresse { get; set; } = string.Empty;
    public string NumeroPieceIdentite { get; set; } = string.Empty;

[Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [MinLength(6, ErrorMessage = "Minimum 6 caractères.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

[Required(ErrorMessage = "Confirmez le mot de passe.")]
    [Compare(nameof(Password), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginViewModel
{
    [Required(ErrorMessage = "Email requis.")]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

[Required(ErrorMessage = "Mot de passe requis.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

public string? ReturnUrl { get; set; }
}

public class ChambresSearchViewModel
{
    public DateTime DateArrivee { get; set; } = DateTime.Today.AddDays(1);
    public DateTime DateDepart { get; set; } = DateTime.Today.AddDays(3);
    public int NombrePersonnes { get; set; } = 2;
    public int? TypeChambreId { get; set; }
    public string? SearchTerm { get; set; }
    public string? SortBy { get; set; } = "tarif";
    public bool SortDescending { get; set; }
    public int PageNumber { get; set; } = 1;

public PagedResult<Chambre> Resultats { get; set; } = new();
    public List<TypeChambre> TypesChambres { get; set; } = new();
}

public class ReserverViewModel
{
    public int ChambreId { get; set; }
    public Chambre? Chambre { get; set; }

[Required]
    [DataType(DataType.Date)]
    public DateTime DateArrivee { get; set; } = DateTime.Today.AddDays(1);

[Required]
    [DataType(DataType.Date)]
    public DateTime DateDepart { get; set; } = DateTime.Today.AddDays(3);

[Range(1, 10)]
    public int NombrePersonnes { get; set; } = 2;

public string Commentaires { get; set; } = string.Empty;
    public ModePaiement ModePaiement { get; set; } = ModePaiement.CarteBancaire;
    public bool PayerEnLigneMaintenant { get; set; } = true;
}

public class ReservationConfirmationViewModel
{
    public Reservation Reservation { get; set; } = null!;
    public string QrCodeBase64 { get; set; } = string.Empty;
}

public class MesReservationsViewModel
{
    public string? SearchTerm { get; set; }
    public StatutReservation? StatutFilter { get; set; }
    public string? SortBy { get; set; } = "date";
    public bool SortDescending { get; set; } = true;
    public PagedResult<Reservation> Resultats { get; set; } = new();
}
