using oxandoGeraetePool.Models;
using oxandoGeraetePool.Services;
using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;

namespace oxandoGeraetePool;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _database;
    public ObservableCollection<Geraet> Geraete;

    public MainPage()
    {
        InitializeComponent();
        _database = new DatabaseService();
        Geraete = new ObservableCollection<Geraet>();
        GeraeteList.ItemsSource = Geraete;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LadeGeraeteAsync();
    }

    private async Task LadeGeraeteAsync()
    {
        var geraeteAusDb = await _database.GetGeraeteAsync();
        Geraete.Clear();
        foreach (var g in geraeteAusDb)
            Geraete.Add(g);
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        var popup = new Popup();
        var neuesGeraet = await this.ShowPopupAsync(popup) as Geraet;

        if (neuesGeraet != null)
        {
            await _database.AddGeraetAsync(neuesGeraet);
            Geraete.Add(neuesGeraet);
        }
    }
        private async void OnSuchenClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Suchen", "Suchfunktion wird bald verfügbar sein.", "OK");
        }

        private async void OnFilternClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Filtern", "Filteroptionen werden bald hinzugefügt.", "OK");
        }


    private async void OnDeleteSelectedClicked(object sender, EventArgs e)
    {
        // Copy to a new list because we'll modify the collection inside the loop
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
            await _database.DeleteGeraetAsync(g);  // Delete from database
            Geraete.Remove(g);                     // Remove from ObservableCollection
        }

        // Clear selection
        GeraeteList.SelectedItems.Clear();
    }





    private async void OnEditClicked(object sender, EventArgs e)
    {
        // Prüfen, ob ein Gerät ausgewählt ist
        var ausgewaehlt = GeraeteList.SelectedItems.Cast<Geraet>().FirstOrDefault();
        if (ausgewaehlt == null)
        {
            await DisplayAlert("Hinweis", "Bitte wähle ein Gerät aus, das du bearbeiten möchtest.", "OK");
            return;
        }

        // Popup mit Gerät öffnen
        var popup = new Popup(ausgewaehlt);
        var bearbeitetesGeraet = await this.ShowPopupAsync(popup) as Geraet;

        if (bearbeitetesGeraet != null)
        {
            // In Datenbank aktualisieren
            await _database.UpdateGeraetAsync(bearbeitetesGeraet);

            // Liste neu laden
            await LadeGeraeteAsync();
        }
    }

}
