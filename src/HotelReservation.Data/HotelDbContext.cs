using HotelReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Data;

public class HotelDbContext : DbContext
{
    public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
    {
    }

public DbSet<Employe> Employes => Set<Employe>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<TypeChambre> TypesChambres => Set<TypeChambre>();
    public DbSet<ImageChambre> ImagesChambres => Set<ImageChambre>();
    public DbSet<Chambre> Chambres => Set<Chambre>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Paiement> Paiements => Set<Paiement>();
    public DbSet<Alerte> Alertes => Set<Alerte>();

protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

modelBuilder.Entity<Employe>(entity =>
        {
            entity.ToTable("employes");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Nom).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Prenom).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(191).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Telephone).HasMaxLength(30);
            entity.Property(e => e.Matricule).HasMaxLength(40).IsRequired();
            entity.HasIndex(e => e.Matricule).IsUnique();
            entity.Property(e => e.Poste).HasMaxLength(100);
            entity.Property(e => e.MotDePasseHash).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Salaire).HasPrecision(10, 2);
            entity.Ignore(e => e.NomComplet);
        });

modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("clients");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nom).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Prenom).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(191).IsRequired();
            entity.HasIndex(c => c.Email).IsUnique();
            entity.Property(c => c.Telephone).HasMaxLength(30);
            entity.Property(c => c.Adresse).HasMaxLength(255);
            entity.Property(c => c.NumeroPieceIdentite).HasMaxLength(50);
            entity.Property(c => c.MotDePasseHash).HasMaxLength(255);
            entity.Ignore(c => c.NomComplet);
        });

modelBuilder.Entity<TypeChambre>(entity =>
        {
            entity.ToTable("types_chambres");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Nom).HasMaxLength(120).IsRequired();
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.Property(t => t.Equipements).HasMaxLength(500);
            entity.Property(t => t.TarifParNuit).HasPrecision(10, 2);
        });

modelBuilder.Entity<ImageChambre>(entity =>
        {
            entity.ToTable("images_chambres");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.CheminFichier).HasMaxLength(500).IsRequired();
            entity.Property(i => i.Legende).HasMaxLength(200);
            entity.HasOne(i => i.TypeChambre)
                  .WithMany(t => t.Images)
                  .HasForeignKey(i => i.TypeChambreId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

modelBuilder.Entity<Chambre>(entity =>
        {
            entity.ToTable("chambres");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Numero).HasMaxLength(20).IsRequired();
            entity.HasIndex(c => c.Numero).IsUnique();
            entity.HasOne(c => c.TypeChambre)
                  .WithMany(t => t.Chambres)
                  .HasForeignKey(c => c.TypeChambreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("reservations");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Reference).HasMaxLength(50).IsRequired();
            entity.HasIndex(r => r.Reference).IsUnique();
            entity.Property(r => r.MontantTotal).HasPrecision(10, 2);
            entity.Property(r => r.Commentaires).HasMaxLength(500);
            entity.Property(r => r.CodeQrTexte).HasMaxLength(500);
            entity.Ignore(r => r.MontantPaye);
            entity.Ignore(r => r.ResteAPayer);

entity.HasOne(r => r.Client)
                  .WithMany(c => c.Reservations)
                  .HasForeignKey(r => r.ClientId)
                  .OnDelete(DeleteBehavior.Restrict);

entity.HasOne(r => r.Chambre)
                  .WithMany(c => c.Reservations)
                  .HasForeignKey(r => r.ChambreId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

modelBuilder.Entity<Paiement>(entity =>
        {
            entity.ToTable("paiements");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Montant).HasPrecision(10, 2);
            entity.Property(p => p.ReferenceTransaction).HasMaxLength(80);
            entity.Property(p => p.Notes).HasMaxLength(300);

entity.HasOne(p => p.Reservation)
                  .WithMany(r => r.Paiements)
                  .HasForeignKey(p => p.ReservationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

modelBuilder.Entity<Alerte>(entity =>
        {
            entity.ToTable("alertes");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Titre).HasMaxLength(150).IsRequired();
            entity.Property(a => a.Message).HasMaxLength(500).IsRequired();
        });
    }

public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<EntiteBase>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.DateModification = now;
            }
            else if (entry.State == EntityState.Added && entry.Entity.DateCreation == default)
            {
                entry.Entity.DateCreation = now;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
