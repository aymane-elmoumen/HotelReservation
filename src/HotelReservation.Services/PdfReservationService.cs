using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HotelReservation.Services;

public sealed class PdfReservationService : IPdfService
{
    static PdfReservationService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

public byte[] GenerateReservationVoucherPdf(Reservation reservation, byte[] qrCodePng)
    {
        var nuits = reservation.CalculerNombreNuits();
        var clientNom = reservation.Client?.NomComplet ?? $"Client #{reservation.ClientId}";
        var clientEmail = reservation.Client?.Email ?? "-";
        var clientTel = reservation.Client?.Telephone ?? "-";
        var clientCin = reservation.Client?.NumeroPieceIdentite ?? "-";
        var chambreNum = reservation.Chambre?.Numero ?? $"#{reservation.ChambreId}";
        var typeNom = reservation.Chambre?.TypeChambre?.Nom ?? "Standard";
        var tarifNuit = reservation.Chambre?.TypeChambre?.TarifParNuit ?? 0m;

var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken3));

page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("HÔTEL ATLAS ROYAL").FontSize(22).Bold().FontColor(Colors.Blue.Darken3);
                        col.Item().Text("Avenue Mohammed VI • Service Réservations").FontSize(10).FontColor(Colors.Grey.Medium);
                        col.Item().Text("Tél : +212 5 22 00 00 00 • contact@hotel-atlas.ma").FontSize(9).FontColor(Colors.Grey.Medium);
                    });

row.ConstantItem(180).AlignRight().Column(col =>
                    {
                        col.Item().Text("BON DE RÉSERVATION").FontSize(14).Bold().FontColor(Colors.Teal.Darken2);
                        col.Item().Text($"Réf : {reservation.Reference}").FontSize(12).Bold();
                        col.Item().Text($"Émis le : {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9).FontColor(Colors.Grey.Medium);
                    });
                });

page.Content().PaddingVertical(20).Column(col =>
                {
                    col.Spacing(14);

col.Item().LineHorizontal(1).LineColor(Colors.Blue.Lighten3);

col.Item().Row(row =>
                    {
                        row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                        {
                            c.Spacing(4);
                            c.Item().Text("INFORMATIONS CLIENT").Bold().FontColor(Colors.Blue.Darken2);
                            c.Item().Text($"Nom complet : {clientNom}");
                            c.Item().Text($"Email : {clientEmail}");
                            c.Item().Text($"Téléphone : {clientTel}");
                            c.Item().Text($"Pièce d'identité : {clientCin}");
                        });

row.ConstantItem(16);

row.RelativeItem().Border(1).BorderColor(Colors.Grey.Lighten2).Padding(12).Column(c =>
                        {
                            c.Spacing(4);
                            c.Item().Text("DÉTAILS DU SÉJOUR").Bold().FontColor(Colors.Blue.Darken2);
                            c.Item().Text($"Chambre : N° {chambreNum} ({typeNom})");
                            c.Item().Text($"Arrivée : {reservation.DateArrivee:dd/MM/yyyy}");
                            c.Item().Text($"Départ : {reservation.DateDepart:dd/MM/yyyy}");
                            c.Item().Text($"Durée : {nuits} nuit(s) • {reservation.NombrePersonnes} pers.");
                            c.Item().Text($"Statut : {reservation.Statut}").Bold();
                        });
                    });

col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(1);
                        });

table.Header(header =>
                        {
                            header.Cell().Background(Colors.Blue.Darken3).Padding(8).Text("Désignation").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(8).AlignRight().Text("Nuits").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(8).AlignRight().Text("Tarif/Nuit").FontColor(Colors.White).Bold();
                            header.Cell().Background(Colors.Blue.Darken3).Padding(8).AlignRight().Text("Total").FontColor(Colors.White).Bold();
                        });

table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Text($"Hébergement — {typeNom} (Chambre {chambreNum})");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"{nuits}");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"{tarifNuit:N2} MAD");
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(8).AlignRight().Text($"{reservation.MontantTotal:N2} MAD").Bold();
                    });

col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Spacing(5);
                            c.Item().Text("RÉCAPITULATIF FINANCIER").Bold().FontColor(Colors.Blue.Darken2);
                            c.Item().Text($"Montant total : {reservation.MontantTotal:N2} MAD").Bold();
                            c.Item().Text($"Montant payé : {reservation.MontantPaye:N2} MAD");
                            c.Item().Text($"Reste à payer : {reservation.ResteAPayer:N2} MAD")
                                .FontColor(reservation.ResteAPayer > 0 ? Colors.Red.Darken1 : Colors.Green.Darken2)
                                .Bold();

if (!string.IsNullOrWhiteSpace(reservation.Commentaires))
                            {
                                c.Item().PaddingTop(8).Text($"Remarques : {reservation.Commentaires}").Italic().FontSize(10);
                            }
                        });

row.ConstantItem(150).Border(1).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(qrCol =>
                        {
                            qrCol.Item().AlignCenter().Width(115).Height(115).Image(qrCodePng);
                            qrCol.Item().PaddingTop(4).AlignCenter().Text("Scanner à la réception").FontSize(8).FontColor(Colors.Grey.Medium);
                        });
                    });
                });

page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Merci d'avoir choisi l'Hôtel Atlas Royal • Présentez ce bon avec votre QR Code à votre arrivée.").FontSize(9).FontColor(Colors.Grey.Medium);
                });
            });
        });

return document.GeneratePdf();
    }

public async Task<string> SaveReservationVoucherPdfAsync(Reservation reservation, byte[] qrCodePng, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        var fileName = $"Bon_{reservation.Reference}.pdf";
        var fullPath = Path.Combine(outputDirectory, fileName);
        var bytes = GenerateReservationVoucherPdf(reservation, qrCodePng);
        await File.WriteAllBytesAsync(fullPath, bytes);
        return fullPath;
    }
}
