using ClosedXML.Excel;
using oxandoGeraetePool.Models;
using System.Globalization;

namespace oxandoGeraetePool.Services
{
    public class ExcelImporter
    {
        private readonly DatabaseService _database;

        public ExcelImporter(DatabaseService database)
        {
            _database = database;
        }

        public async Task<int> ImportFromExcelAsync(string excelFilePath)
        {
            if (!File.Exists(excelFilePath))
                throw new FileNotFoundException("Excel-Datei wurde nicht gefunden.", excelFilePath);

            int importCount = 0;

            using var workbook = new XLWorkbook(excelFilePath);
            var worksheet = workbook.Worksheet(1);

            var usedRange = worksheet.RangeUsed();
            if (usedRange == null)
                return 0;

            var rows = usedRange.RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                try
                {
                    var g = new Geraet
                    {
                        Kunde = row.Cell(2).GetString(),
                        GeraetName = row.Cell(3).GetString(),
                        Hersteller = row.Cell(4).GetString(),
                        Modell = row.Cell(5).GetString(),
                        GeraetNr = row.Cell(6).GetString(),
                        Kommentar = row.Cell(8).GetString(),
                        WoAktuell = row.Cell(9).GetString(),
                        ExBesitzer = row.Cell(11).GetString(),
                        IsIntern = false
                    };

                    g.Geliefert = ParseExcelDate(row.Cell(7));
                    g.Abholdatum = ParseExcelDate(row.Cell(10));
                    g.AnKundeZurueckgeschickt = ParseExcelDate(row.Cell(12));

                    await _database.AddGeraetAsync(g);
                    importCount++;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Fehler in Zeile {row.RowNumber()}: {ex.Message}");
                }
            }

            return importCount;
        }

        private DateTime ParseExcelDate(IXLCell cell)
        {
            try
            {
                if (cell.DataType == XLDataType.DateTime)
                    return cell.GetDateTime();

                string value = cell.GetString();
                if (string.IsNullOrWhiteSpace(value))
                    return DateTime.MinValue;

                string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };

                if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture,
                                            DateTimeStyles.None, out DateTime result))
                    return result;

                if (DateTime.TryParse(value, out result))
                    return result;

                return DateTime.MinValue;
            }
            catch
            {
                return DateTime.MinValue;
            }
        }
    }
}
