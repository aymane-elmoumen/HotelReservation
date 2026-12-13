using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace HotelReservation.Data;

public static class DbInitializer
{
    public static async Task EnsureCreatedAndSeedAsync(
        HotelDbContext context,
        Func<string, string> hashPassword,
        string? imagesDirectory = null)
    {
        await context.Database.EnsureCreatedAsync();

if (!await context.Employes.AnyAsync())
        {
            var employes = new List<Employe>
            {
                new("AIT ELMOUMEN", "Aymane", "admin@hotel.ma", "0600000001", "EMP-001", "Directeur / Admin", RoleEmploye.Admin, 12000m)
                {
                    MotDePasseHash = hashPassword("Admin123!"),
                    EstActif = true
                },
                new("CHAROUQ", "Rihab", "reception@hotel.ma", "0600000002", "EMP-002", "Chef Réception", RoleEmploye.Receptionniste, 7500m)
                {
                    MotDePasseHash = hashPassword("Recep123!"),
                    EstActif = true
                },
                new("OURHANIM", "Ibrahim", "ibrahim@hotel.ma", "0600000003", "EMP-003", "Réceptionniste", RoleEmploye.Receptionniste, 6800m)
                {
                    MotDePasseHash = hashPassword("Recep123!"),
                    EstActif = true
                },
                new("LAKNIFLI", "Khalil", "khalil@hotel.ma", "0600000004", "EMP-004", "Gestionnaire Réservations", RoleEmploye.Admin, 9500m)
                {
                    MotDePasseHash = hashPassword("Admin123!"),
                    EstActif = true
                }
            };
            await context.Employes.AddRangeAsync(employes);
            await context.SaveChangesAsync();
        }

if (!await context.TypesChambres.AnyAsync())
        {
            var types = new List<TypeChambre>
            {
                new()
                {
                    Nom = "Chambre Standard",
                    Description = "Chambre confortable idéale pour les voyages d'affaires ou courts séjours avec vue sur jardin.",
                    TarifParNuit = 550m,
                    CapaciteMax = 2,
                    SurfaceM2 = 22,
                    Equipements = "Wi-Fi Haut Débit, Climatisation, TV 43\", Douche italienne"
                },
                new()
                {
                    Nom = "Chambre Supérieure",
                    Description = "Chambre spacieuse avec balcon privé, coin bureau et literie King Size.",
                    TarifParNuit = 850m,
                    CapaciteMax = 3,
                    SurfaceM2 = 32,
                    Equipements = "Wi-Fi, Climatisation, Balcon, Minibar, Coffre-fort, TV 50\""
                },
                new()
                {
                    Nom = "Suite Junior",
                    Description = "Suite élégante dotée d'un salon séparé et d'une vue panoramique sur la piscine.",
                    TarifParNuit = 1400m,
                    CapaciteMax = 4,
                    SurfaceM2 = 48,
                    Equipements = "Salon privé, Vue piscine, Baignoire & Douche, Machine à café, Petit-déjeuner inclus"
                },
                new()
                {
                    Nom = "Suite Royale",
                    Description = "Notre suite la plus prestigieuse avec terrasse panoramique et services VIP.",
                    TarifParNuit = 2400m,
                    CapaciteMax = 5,
                    SurfaceM2 = 75,
                    Equipements = "Terrasse panoramique, Jacuzzi, Majordome, Petit-déjeuner & Spa inclus"
                }
            };
            await context.TypesChambres.AddRangeAsync(types);
            await context.SaveChangesAsync();

var chambres = new List<Chambre>
            {
                new() { Numero = "101", Etage = 1, TypeChambreId = types[0].Id, Statut = StatutChambre.Disponible },
                new() { Numero = "102", Etage = 1, TypeChambreId = types[0].Id, Statut = StatutChambre.Occupee },
                new() { Numero = "103", Etage = 1, TypeChambreId = types[0].Id, Statut = StatutChambre.Disponible },
                new() { Numero = "201", Etage = 2, TypeChambreId = types[1].Id, Statut = StatutChambre.Disponible },
                new() { Numero = "202", Etage = 2, TypeChambreId = types[1].Id, Statut = StatutChambre.Occupee },
                new() { Numero = "203", Etage = 2, TypeChambreId = types[1].Id, Statut = StatutChambre.Maintenance },
                new() { Numero = "301", Etage = 3, TypeChambreId = types[2].Id, Statut = StatutChambre.Disponible },
                new() { Numero = "302", Etage = 3, TypeChambreId = types[2].Id, Statut = StatutChambre.Disponible },
                new() { Numero = "401", Etage = 4, TypeChambreId = types[3].Id, Statut = StatutChambre.Disponible }
            };
            await context.Chambres.AddRangeAsync(chambres);
            await context.SaveChangesAsync();
        }

if (!await context.Clients.AnyAsync())
        {
            var clients = new List<Client>
            {
                new("Benali", "Sara", "client@hotel.ma", "0611223344", "15 Avenue Mohammed V, Rabat", "AB123456")
                {
                    MotDePasseHash = hashPassword("Client123!"),
                    PointsFidelite = 120
                },
                new("El Amrani", "Youssef", "youssef.amrani@mail.com", "0622334455", "42 Boulevard Zerktouni, Casablanca", "CD789012")
                {
                    MotDePasseHash = hashPassword("Client123!"),
                    PointsFidelite = 80
                },
                new("Tazi", "Salma", "salma.tazi@mail.com", "0633445566", "8 Rue de la Liberté, Marrakech", "EF345678")
                {
                    MotDePasseHash = hashPassword("Client123!"),
                    PointsFidelite = 40
                }
            };
            await context.Clients.AddRangeAsync(clients);
            await context.SaveChangesAsync();
        }

if (!await context.Reservations.AnyAsync())
        {
            var clients = await context.Clients.OrderBy(c => c.Id).ToListAsync();
            var chambres = await context.Chambres.Include(c => c.TypeChambre).OrderBy(c => c.Id).ToListAsync();
            var today = DateTime.Today;

if (clients.Count >= 3 && chambres.Count >= 5)
            {
                var r1 = new Reservation
                {
                    Reference = $"RES-{today:yyyy}-0001",
                    ClientId = clients[0].Id,
                    ChambreId = chambres[1].Id,
                    DateArrivee = today,
                    DateDepart = today.AddDays(3),
                    NombrePersonnes = 2,
                    MontantTotal = 3 * (chambres[1].TypeChambre?.TarifParNuit ?? 550m),
                    Statut = StatutReservation.EnCours,
                    Commentaires = "Arrivée prévue à 14h00.",
                    CodeQrTexte = $"HOTEL|RES-{today:yyyy}-0001|{clients[0].Email}"
                };

var r2 = new Reservation
                {
                    Reference = $"RES-{today:yyyy}-0002",
                    ClientId = clients[1].Id,
                    ChambreId = chambres[4].Id,
                    DateArrivee = today.AddDays(-1),
                    DateDepart = today.AddDays(2),
                    NombrePersonnes = 2,
                    MontantTotal = 3 * (chambres[4].TypeChambre?.TarifParNuit ?? 850m),
                    Statut = StatutReservation.Confirmee,
                    Commentaires = "Lit bébé demandé.",
                    CodeQrTexte = $"HOTEL|RES-{today:yyyy}-0002|{clients[1].Email}"
                };

var r3 = new Reservation
                {
                    Reference = $"RES-{today:yyyy}-0003",
                    ClientId = clients[2].Id,
                    ChambreId = chambres[6].Id,
                    DateArrivee = today.AddDays(2),
                    DateDepart = today.AddDays(5),
                    NombrePersonnes = 3,
                    MontantTotal = 3 * (chambres[6].TypeChambre?.TarifParNuit ?? 1400m),
                    Statut = StatutReservation.EnAttente,
                    Commentaires = "Paiement à l'arrivée.",
                    CodeQrTexte = $"HOTEL|RES-{today:yyyy}-0003|{clients[2].Email}"
                };

await context.Reservations.AddRangeAsync(r1, r2, r3);
                await context.SaveChangesAsync();

await context.Paiements.AddRangeAsync(
                    new Paiement
                    {
                        ReservationId = r1.Id,
                        Montant = r1.MontantTotal,
                        Mode = ModePaiement.CarteBancaire,
                        Statut = StatutPaiement.Paye,
                        ReferenceTransaction = "TXN-10001",
                        Notes = "Paiement intégral en ligne"
                    },
                    new Paiement
                    {
                        ReservationId = r2.Id,
                        Montant = 1000m,
                        Mode = ModePaiement.Virement,
                        Statut = StatutPaiement.Paye,
                        ReferenceTransaction = "TXN-10002",
                        Notes = "Acompte versé"
                    }
                );

await context.Alertes.AddRangeAsync(
                    new Alerte
                    {
                        Titre = "Arrivée prévue aujourd'hui",
                        Message = $"Le client {clients[0].NomComplet} arrive aujourd'hui (Réf: {r1.Reference}).",
                        Niveau = NiveauAlerte.Info,
                        ReservationId = r1.Id
                    },
                    new Alerte
                    {
                        Titre = "Solde impayé",
                        Message = $"La réservation {r2.Reference} présente un reste à payer.",
                        Niveau = NiveauAlerte.Avertissement,
                        ReservationId = r2.Id
                    },
                    new Alerte
                    {
                        Titre = "Chambre en maintenance",
                        Message = "La chambre 203 est actuellement marquée en maintenance.",
                        Niveau = NiveauAlerte.Critique,
                        ChambreId = chambres[5].Id
                    }
                );

await context.SaveChangesAsync();
            }
        }
    }
}
