namespace HotelReservation.Data;

public class DashboardStats
{
    public int TotalChambres { get; set; }
    public int ChambresDisponibles { get; set; }
    public int ChambresOccupees { get; set; }
    public int ChambresMaintenance { get; set; }
    public double TauxOccupationPourcent { get; set; }

public int TotalClients { get; set; }
    public int TotalReservations { get; set; }
    public int ReservationsActives { get; set; }
    public int ArriveesAujourdhui { get; set; }
    public int DepartsAujourdhui { get; set; }

public decimal ChiffreAffairesEncaisse { get; set; }
    public decimal MontantEnAttente { get; set; }
    public int AlertesNonLues { get; set; }

public List<TypeChambreStat> RepartitionParType { get; set; } = new();
}

public class TypeChambreStat
{
    public string NomType { get; set; } = string.Empty;
    public int NombreChambres { get; set; }
    public int NombreReservations { get; set; }
}
