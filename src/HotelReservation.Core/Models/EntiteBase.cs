using HotelReservation.Core.Interfaces;

namespace HotelReservation.Core.Models;

public abstract class EntiteBase : IValidable
{
    public int Id { get; set; }
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
    public DateTime? DateModification { get; set; }

public abstract string ObtenirResume();

public virtual bool EstValide()
    {
        return Id >= 0;
    }
}
