using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using oxandoGeraetePool.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace oxandoGeraetePool.Services
{
    public static class PdfService
    {
        public static async Task<string> GeneratePdfAsync(List<Geraet> geraete, string pdfPath = null)
        {
            // Set QuestPDF license
            QuestPDF.Settings.License = LicenseType.Community;

            // Default path if none provided
            if (string.IsNullOrEmpty(pdfPath))
                pdfPath = Path.Combine(FileSystem.AppDataDirectory, "geraete_export.pdf");

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    // Landscape A4
                    page.Size(PageSizes.A4);
                    page.Margin(15);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Header
                    page.Header()
                        .Text("oxando Geräte Pool Export")
                        .SemiBold()
                        .FontSize(14)
                        .AlignCenter();

                    // Table
                    page.Content()
                        .Table(table =>
                        {
                            // Column widths
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3); // Kunde
                                columns.RelativeColumn(3); // Gerät
                                columns.RelativeColumn(3); // Hersteller
                                columns.RelativeColumn(3); // Modell
                                columns.RelativeColumn(3); // Gerät Nr
                                columns.RelativeColumn(3); // Kommentar
                                columns.RelativeColumn(3); // Wo aktuell
                                columns.RelativeColumn(3); // Ex Besitzer
                            });

                            // Header row
                            table.Header(header =>
                            {
                                header.Cell().Element(c => CellStyle(c)).Text("Kunde").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Gerät").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Hersteller").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Modell").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Nr.").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Kommentar").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Wo aktuell").SemiBold();
                                header.Cell().Element(c => CellStyle(c)).Text("Ex Besitzer").SemiBold();
                            });

                            // Data rows
                            foreach (var g in geraete)
                            {
                                table.Cell().Element(c => CellStyle(c)).Text(g.Kunde);
                                table.Cell().Element(c => CellStyle(c)).Text(g.GeraetName);
                                table.Cell().Element(c => CellStyle(c)).Text(g.Hersteller);
                                table.Cell().Element(c => CellStyle(c)).Text(g.Modell);
                                table.Cell().Element(c => CellStyle(c)).Text(g.GeraetNr);
                                table.Cell().Element(c => CellStyle(c)).Text(g.Kommentar);
                                table.Cell().Element(c => CellStyle(c)).Text(g.WoAktuell);
                                table.Cell().Element(c => CellStyle(c)).Text(g.ExBesitzer);
                            }

                            // Cell styling
                            QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                            {
                                return container
                                    .Padding(5)
                                    .BorderBottom(1); // simple black line, no colors
                            }
                        });

                    // Footer
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Exportiert am: ").SemiBold();
                            x.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        });
                });
            });

            // Generate PDF
            await Task.Run(() => doc.GeneratePdf(pdfPath));

            return pdfPath;
        }
    }
}
