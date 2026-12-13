using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HotelReservation.Data;

public class HotelDbContextFactory : IDesignTimeDbContextFactory<HotelDbContext>
{
    public const string DefaultMySqlConnectionString =
        "Server=127.0.0.1;Port=3306;Database=hotelreservation;User=root;Password=;";

public HotelDbContext CreateDbContext(string[] args)
    {
        return Create(DefaultMySqlConnectionString);
    }

public static HotelDbContext Create(string connectionString)
    {
        var optionsBuilder = new DbContextOptionsBuilder<HotelDbContext>();
        optionsBuilder.UseMySQL(connectionString);
        return new HotelDbContext(optionsBuilder.Options);
    }
}
