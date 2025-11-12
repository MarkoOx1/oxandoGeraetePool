using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.ApplicationModel;
using oxandoGeraetePool.Models;
using oxandoGeraetePool.Services;
using oxandoGeraetePool.Views;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Storage;
using System.IO;
using System.Diagnostics;
using Microsoft.Maui.Storage;




namespace oxandoGeraetePool;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _database;
    public ObservableCollection<Geraet> Geraete { get; set; }

    public MainPage()
    {
        InitializeComponent();
        _database = new DatabaseService();
        Geraete = new ObservableCollection<Geraet>();
        GeraeteList.ItemsSource = Geraete;
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var geraeteAusDb = await _database.GetGeraeteAsync();

        if (geraeteAusDb.Count == 0)
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("geraete.xlsx");

                string tempPath = Path.Combine(FileSystem.CacheDirectory, "geraete_temp.xlsx");
                using (var fileStream = File.Create(tempPath))
                {
                    await stream.CopyToAsync(fileStream);
                }

                var importer = new ExcelImporter(_database);
                int imported = await importer.ImportFromExcelAsync(tempPath);

                await DisplayAlert("Import abgeschlossen", $"{imported} Geräte erfolgreich importiert.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Fehler beim Import", ex.Message, "OK");
            }
        }

        await LadeGeraeteAsync();
    }

    private async Task LadeGeraeteAsync()
    {
        var geraeteAusDb = await _database.GetGeraeteAsync();
        Geraete.Clear();
        foreach (var g in geraeteAusDb)
            Geraete.Add(g);
    }

    private async void OnSuchenClicked(object sender, EventArgs e)
    {
        var popup = new SearchPopup();
        var result = await this.ShowPopupAsync(popup);
        if (result is null) return;

        var filters = (dynamic)result;

        var allGeraete = await _database.GetGeraeteAsync();
        Geraete.Clear();

        foreach (var g in allGeraete)
        {
            bool match =
                (string.IsNullOrWhiteSpace(filters.Kunde) || (g.Kunde?.Contains(filters.Kunde, StringComparison.OrdinalIgnoreCase) ?? false)) &&
                (string.IsNullOrWhiteSpace(filters.Geraet) || (g.GeraetName?.Contains(filters.Geraet, StringComparison.OrdinalIgnoreCase) ?? false)) &&
                (string.IsNullOrWhiteSpace(filters.GeraetNr) || (g.GeraetNr?.Contains(filters.GeraetNr, StringComparison.OrdinalIgnoreCase) ?? false)) &&
                (string.IsNullOrWhiteSpace(filters.Modell) || (g.Modell?.Contains(filters.Modell, StringComparison.OrdinalIgnoreCase) ?? false)) &&
                ((filters.Intern && g.IsIntern) || (filters.Extern && !g.IsIntern) || (!filters.Intern && !filters.Extern));

            if (match)
                Geraete.Add(g);
        }
    }

    // Add Button
    private async void OnAddClicked(object sender, EventArgs e)
    {
        var popup = new GeraetPopup();
        var neuesGeraet = await this.ShowPopupAsync(popup) as Geraet;

        if (neuesGeraet != null)
        {
            await _database.AddGeraetAsync(neuesGeraet);
            await _database.AddHistoryEntryAsync("Hinzufügen",
                $"Gerät '{neuesGeraet.GeraetName}' (Nr. {neuesGeraet.GeraetNr}) wurde hinzugefügt.");
        }
        await LadeGeraeteAsync();
    }

    // Delete Button
    private async void OnDeleteSelectedClicked(object sender, EventArgs e)
    {
        var selected = GeraeteList.SelectedItems.Cast<Geraet>().ToList();
        if (!selected.Any())
        {
            await DisplayAlert("Info", "Bitte wähle mindestens ein Gerät aus.", "OK");
            return;
        }

        bool confirm = await DisplayAlert("Löschen", $"Willst du die {selected.Count} ausgewählten Geräte wirklich löschen?", "Ja", "Nein");
        if (!confirm) return;

        foreach (var g in selected)
        {
            await _database.DeleteGeraetAsync(g);
            await _database.AddHistoryEntryAsync("Löschen",
                $"Gerät '{g.GeraetName}' (Nr. {g.GeraetNr}) wurde gelöscht.");
        }

        GeraeteList.SelectedItems.Clear();
        await LadeGeraeteAsync();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        Geraete.Clear();
        var alleGeraete = await _database.GetGeraeteAsync();
        foreach (var g in alleGeraete)
            Geraete.Add(g);
        GeraeteList.SelectedItems.Clear();
    }

    // Edit Button
    private async void OnEditClicked(object sender, EventArgs e)
    {
        var ausgewaehlt = GeraeteList.SelectedItems.Cast<Geraet>().FirstOrDefault();
        if (ausgewaehlt == null)
        {
            await DisplayAlert("Hinweis", "Bitte wähle ein Gerät aus, das du bearbeiten möchtest.", "OK");
            return;
        }

        var popup = new GeraetPopup(ausgewaehlt);
        var bearbeitetesGeraet = await this.ShowPopupAsync(popup) as Geraet;

        if (bearbeitetesGeraet != null)
        {
            var oldGeraet = (await _database.GetGeraeteAsync())
                     .FirstOrDefault(g => g.Id == bearbeitetesGeraet.Id);

            if (oldGeraet != null)
            {
                await _database.UpdateGeraetAsync(bearbeitetesGeraet);

                string beschreibung = _database.GetChangesText(oldGeraet, bearbeitetesGeraet);
                await _database.AddHistoryEntryAsync("Bearbeiten", beschreibung);
            }


            await LadeGeraeteAsync();
        }
    }

    // History Button
    private async void OnHistoryClicked(object sender, EventArgs e)
    {
        var popup = new Views.HistoryPopup();
        await this.ShowPopupAsync(popup);
    }

    // PDF 

    private async void OnExportPdfClicked(object sender, EventArgs e)
    {
        try
        {
            string pdfPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "geraete_export.pdf");

            await PdfService.GeneratePdfAsync(Geraete.ToList(), pdfPath);

            var file = new ReadOnlyFile(pdfPath);
            var request = new OpenFileRequest { File = file };
            await Launcher.OpenAsync(request);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fehler", $"PDF konnte nicht geöffnet werden: {ex.Message}", "OK");
        }
    }

    private async void OnFilterChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender == InternCheckBox && e.Value)
        {
            // Intern angeklickt → Extern ausschalten
            ExternCheckBox.CheckedChanged -= OnFilterChanged;
            ExternCheckBox.IsChecked = false;
            ExternCheckBox.CheckedChanged += OnFilterChanged;
        }
        else if (sender == ExternCheckBox && e.Value)
        {
            // Extern angeklickt → Intern ausschalten
            InternCheckBox.CheckedChanged -= OnFilterChanged;
            InternCheckBox.IsChecked = false;
            InternCheckBox.CheckedChanged += OnFilterChanged;
        }

        // Filter anwenden
        if (Geraete == null)
            return;

        bool showIntern = InternCheckBox.IsChecked;
        bool showExtern = ExternCheckBox.IsChecked;

        var allGeraete = await _database.GetGeraeteAsync();
        IEnumerable<Geraet> filteredList = allGeraete;

        if (showIntern && !showExtern)
            filteredList = allGeraete.Where(g => g.IsIntern);
        else if (!showIntern && showExtern)
            filteredList = allGeraete.Where(g => !g.IsIntern);

        Geraete.Clear();
        foreach (var g in filteredList)
            Geraete.Add(g);

        GeraeteList.ItemsSource = Geraete;
    }

    private async void OnExportExcelClicked(object sender, EventArgs e)
    {
        try
        {
            string filePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                $"geraete_export_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var ws = workbook.Worksheets.Add("Geräte");

            // Header
            string[] headers = { "ID", "Kategorie", "Kunde", "Gerät", "Hersteller", "Modell", "Gerätenr", "Geliefert", "Zubehör", "Wo aktuell", "Abholdatum", "Ex-Besitzer", "Zurückgeschickt","Kommentar" };
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            // Daten
            int row = 2;
            foreach (var g in Geraete)
            {
                ws.Cell(row, 2).Value = g.IsIntern ? "Intern" : "Extern";
                ws.Cell(row, 1).Value = g.Id;
                ws.Cell(row, 3).Value = g.Kunde;
                ws.Cell(row, 4).Value = g.GeraetName;
                ws.Cell(row, 5).Value = g.Hersteller;
                ws.Cell(row, 6).Value = g.Modell;
                ws.Cell(row, 7).Value = g.GeraetNr;
                ws.Cell(row, 8).Value = g.Geliefert.ToString("dd.MM.yyyy");
                ws.Cell(row, 9).Value = g.Kommentar;
                ws.Cell(row, 10).Value = g.WoAktuell;
                ws.Cell(row, 11).Value = g.Abholdatum.ToString("dd.MM.yyyy");
                ws.Cell(row, 12).Value = g.ExBesitzer;
                ws.Cell(row, 13).Value = g.AnKundeZurueckgeschickt.ToString("dd.MM.yyyy");
                ws.Cell(row, 14).Value = g.Kommentar2;
                row++;
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(filePath);

            await DisplayAlert("Export erfolgreich", $"Excel-Datei gespeichert unter:\n{filePath}", "OK");
            await Launcher.OpenAsync(new OpenFileRequest { File = new ReadOnlyFile(filePath) });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fehler", $"Export fehlgeschlagen: {ex.Message}", "OK");
        }
    }


    private void OnMenuToggleClicked(object sender, EventArgs e)
    {
        MenuPanel.IsVisible = !MenuPanel.IsVisible;
    }
}
