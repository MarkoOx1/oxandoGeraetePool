using oxandoGeraetePool.Models;
using oxandoGeraetePool.Services;
using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;

namespace oxandoGeraetePool;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _database;
    private ObservableCollection<Geraet> _geraete;

    public MainPage()
    {
        InitializeComponent();
        _database = new DatabaseService();
        _geraete = new ObservableCollection<Geraet>();
        _geraeteCollection.ItemsSource = _geraete;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LadeGeraeteAsync();
    }

    private async Task LadeGeraeteAsync()
    {
        var geraeteAusDb = await _database.GetGeraeteAsync();
        _geraete.Clear();
        foreach (var g in geraeteAusDb)
            _geraete.Add(g);
    }

    private async void OnHinzufuegenClicked(object sender, EventArgs e)
    {
        var popup = new Popup();
        var neuesGeraet = await this.ShowPopupAsync(popup) as Geraet;

        if (neuesGeraet != null)
        {
            await _database.AddGeraetAsync(neuesGeraet);
            _geraete.Add(neuesGeraet);
        }
        private async void OnSuchenClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Suchen", "Suchfunktion wird bald verfügbar sein.", "OK");
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Add", "Neues Gerät hinzufügen – Funktion kommt bald!", "OK");
        }

        private async void OnFilternClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Filtern", "Filteroptionen werden bald hinzugefügt.", "OK");
        }
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Delete", "Deletefunktion wird bald verfügbar sein.", "OK");
        }
        private async void OnVeraendernClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Verändern", "Verändern wird bald verfügbar sein.", "OK");
        }

    private async Task LadeGeraeteAsync()
    {
        var geraeteAusDb = await _database.GetGeraeteAsync();
        _geraete.Clear();
        foreach (var g in geraeteAusDb)
            _geraete.Add(g);
    }

    private async void OnHinzufuegenClicked(object sender, EventArgs e)
    {
        var popup = new Popup();
        var neuesGeraet = await this.ShowPopupAsync(popup) as Geraet;

        if (neuesGeraet != null)
        {
            await _database.AddGeraetAsync(neuesGeraet);
            _geraete.Add(neuesGeraet);
        }
    }
}
