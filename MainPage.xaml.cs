using oxandoGeraetePool.Models;
using oxandoGeraetePool.Services;
using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;

namespace oxandoGeraetePool;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _database;
    private ObservableCollection<Geraet> Geraete;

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
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Delete", "Deletefunktion wird bald verfügbar sein.", "OK");
        }
        private async void OnVeraendernClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Verändern", "Verändern wird bald verfügbar sein.", "OK");
        }
}
