# Hôtel Atlas Royal — Gestion des Réservations d'Hôtel (.NET)

Application de gestion des réservations d'hôtel réalisée en C# / .NET dans le cadre du Mini Projet .NET (2026-2027).

## Équipe
- Aymane AIT ELMOUMEN
- Rihab CHAROUQ
- Ibrahim OURHANIM
- Khalil LAKNIFLI

## Architecture du projet

La solution `HotelReservation.slnx` est découpée en plusieurs projets :

- **`HotelReservation.Core`** : Modèles métier orientés objet (`EntiteBase`, `Personne`, `Client`, `Employe`, `TypeChambre`, `ImageChambre`, `Chambre`, `Reservation`, `Paiement`, `Alerte`), énumérations et interfaces.
- **`HotelReservation.Data`** : Couche d'accès aux données avec Entity Framework Core et MySQL (`HotelDbContext`, `DbInitializer`, `HotelDataService` pour les disponibilités, recherche, filtrage, tri et pagination).
- **`HotelReservation.Services`** : Services applicatifs (authentification PBKDF2, génération de QR Code avec `QRCoder`, édition de bons de réservation PDF avec `QuestPDF`, envoi d'emails asynchrone avec `MailKit`, import/export Excel `.xlsx` et CSV avec `ClosedXML`, journalisation dans des fichiers logs).
- **`HotelReservation.BackOffice`** : Application Desktop **WPF** destinée aux administrateurs et réceptionnistes.
- **`HotelReservation.FrontOffice`** : Application Web **ASP.NET Core MVC** destinée aux clients.
- **`HotelReservation.Tests`** : Tests unitaires et d'intégration (xUnit).

## Fonctionnalités principales

### Back-Office (WPF)
- Authentification des employés / administrateurs
- Tableau de bord (taux d'occupation, chiffre d'affaires, réservations actives, alertes)
- Gestion CRUD des employés, clients, types de chambres (tarifs et images), chambres et disponibilités
- Suivi des réservations (confirmation, check-in, check-out, annulation)
- Génération et aperçu du QR Code + édition PDF du bon de réservation
- Envoi de notifications par email de manière asynchrone
- Gestion des paiements et centre d'alertes
- Exportation et importation des données en Excel (`.xlsx`) et CSV (`.csv`)
- Recherche, filtrage, tri et pagination sur les listes
- Consultation des fichiers logs

### Front-Office (ASP.NET Core MVC)
- Catalogue des chambres avec recherche de disponibilité par dates, filtrage, tri et pagination
- Création de compte client et connexion sécurisée
- Réservation en ligne avec envoi de confirmation par email
- Espace client (*Mes Réservations*) avec affichage du QR Code et téléchargement du bon PDF

## Installation et lancement

### Prérequis
- .NET 10 SDK
- MySQL (via XAMPP ou MySQL Server)

### Configuration de la base de données
1. Démarrer le service **MySQL** (port `3306`) dans XAMPP.
2. Créer la base de données `hotelreservation` dans phpMyAdmin :
   ```sql
   CREATE DATABASE IF NOT EXISTS hotelreservation;
   ```
3. Vérifier la chaîne de connexion dans `src/HotelReservation.BackOffice/appsettings.json` et `src/HotelReservation.FrontOffice/appsettings.json` :
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=127.0.0.1;Port=3306;Database=hotelreservation;User=root;Password=;"
   }
   ```

### Exécution
Depuis le dossier `HotelReservation` :

```powershell
# Lancer le Back-Office (WPF)
dotnet run --project src/HotelReservation.BackOffice

# Lancer le Front-Office (ASP.NET Core MVC)
dotnet run --project src/HotelReservation.FrontOffice

# Exécuter les tests
dotnet test tests/HotelReservation.Tests
```

Les tables et un jeu de données initial sont créés automatiquement au premier démarrage.

## Comptes de test
- **Back-Office (Admin)** : `admin@hotel.ma` / `Admin123!`
- **Back-Office (Réception)** : `reception@hotel.ma` / `Recep123!`
- **Front-Office (Client)** : `client@hotel.ma` / `Client123!`
