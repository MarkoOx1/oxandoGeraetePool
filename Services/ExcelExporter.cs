using ClosedXML.Excel;
using oxandoGeraetePool.Models;
using System.IO;
using System.Threading.Tasks;

namespace oxandoGeraetePool.Services
{
    public class ExcelExporter
    {
        private readonly DatabaseService _database;

        public ExcelExporter(DatabaseService database)
        {
            _database = database;
        }

        public async Task<string> ExportToExcelAsync(string exportFilePath = null)
        {
            if (string.IsNullOrWhiteSpace(exportFilePath))
            {
                string folder = FileSystem.AppDataDirectory;
                exportFilePath = Path.Combine(folder, $"GeraeteExport_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
            }

            var geraete = await _database.GetGeraeteAsync();
            if (geraete == null || geraete.Count == 0)
                throw new InvalidOperationException("Keine Geräte in der Datenbank gefunden.");

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Geraete");

            string[] headers =
            {
                "Id", "Kunde", "Gerät", "Hersteller", "Modell", "Gerätenummer",
                "Geliefert", "Zubehör (Kommentar)", "Kommentar2", "Wo aktuell",
                "Abholdatum", "Ex-Besitzer", "Zurückgeschickt", "Kategorie"
            };

            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Row(1).Style.Font.Bold = true;

            int row = 2;
            foreach (var g in geraete)
            {
                ws.Cell(row, 1).Value = g.IsIntern ? "Intern" : "Extern";
                ws.Cell(row, 2).Value = g.Id;
                ws.Cell(row, 3).Value = g.Kunde;
                ws.Cell(row, 4).Value = g.GeraetName;
                ws.Cell(row, 5).Value = g.Hersteller;
                ws.Cell(row, 6).Value = g.Modell;
                ws.Cell(row, 7).Value = g.GeraetNr;

                if (g.Geliefert > DateTime.MinValue)
                {
                    ws.Cell(row, 8).Value = g.Geliefert;
                    ws.Cell(row, 8).Style.DateFormat.Format = "dd.MM.yyyy";
                }

                ws.Cell(row, 9).Value = g.Kommentar;
                ws.Cell(row, 10).Value = g.Kommentar2;
                ws.Cell(row, 11).Value = g.WoAktuell;

                if (g.Abholdatum > DateTime.MinValue)
                {
                    ws.Cell(row, 12).Value = g.Abholdatum;
                    ws.Cell(row, 12).Style.DateFormat.Format = "dd.MM.yyyy";
                }

                ws.Cell(row, 13).Value = g.ExBesitzer;

                if (g.AnKundeZurueckgeschickt > DateTime.MinValue)
                {
                    ws.Cell(row, 14).Value = g.AnKundeZurueckgeschickt;
                    ws.Cell(row, 14).Style.DateFormat.Format = "dd.MM.yyyy";
                }

                row++;
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(exportFilePath);
            return exportFilePath;
        }
    }
}
