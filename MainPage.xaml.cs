using CommunityToolkit.Maui;
using oxandoGeraetePool.Models;
using oxandoGeraetePool.Services;
using CommunityToolkit.Maui.Views;
using System.Collections.ObjectModel;
using oxandoGeraetePool.Views;
using System.Linq;


namespace oxandoGeraetePool
{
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
            await LadeGeraeteAsync();
        }

        private async Task LadeGeraeteAsync()
        {
            var geraeteAusDb = await _database.GetGeraeteAsync();
            Geraete.Clear();
            foreach (var g in geraeteAusDb)
                Geraete.Add(g);
        }

        // ✅ SEARCH BUTTON — opens popup with filter fields
        private async void OnSuchenClicked(object sender, EventArgs e)
        {
            var popup = new SearchPopup();
            var result = await this.ShowPopupAsync(popup);

            if (result is null)
                return;

            var filters = (dynamic)result;

            var gefilterteListe = Geraete.Where(g =>
                (string.IsNullOrWhiteSpace(filters.Kunde) || g.Kunde.Contains(filters.Kunde, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(filters.Geraet) || g.GeraetName.Contains(filters.Geraet, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(filters.GeraetNr) || g.GeraetNr.Contains(filters.GeraetNr, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(filters.Modell) || g.Modell.Contains(filters.Modell, StringComparison.OrdinalIgnoreCase)) &&
                ((filters.Intern && g.IsIntern) || (filters.Extern && !g.IsIntern) || (!filters.Intern && !filters.Extern))
            ).ToList(); ;
            GeraeteList.ItemsSource = gefilterteListe;
        }

        // ✅ ADD BUTTON — adds new item
        private async void OnAddClicked(object sender, EventArgs e)
        {
            string kunde = await DisplayPromptAsync("Neues Gerät", "Kundenname:");
            if (string.IsNullOrWhiteSpace(kunde)) return;

            string geraet = await DisplayPromptAsync("Neues Gerät", "Gerätetyp:");
            if (string.IsNullOrWhiteSpace(geraet)) return;

            string hersteller = await DisplayPromptAsync("Neues Gerät", "Hersteller:");
            string modell = await DisplayPromptAsync("Neues Gerät", "Modell:");
            string geraetNr = await DisplayPromptAsync("Neues Gerät", "Gerätenummer:");
            string kommentar = await DisplayPromptAsync("Neues Gerät", "Kommentar:");
            string woAktuell = await DisplayPromptAsync("Neues Gerät", "Wo aktuell:");
            string exBesitzer = await DisplayPromptAsync("Neues Gerät", "Ex-Besitzer:");

            var neuesGeraet = new Geraet
            {
                Kunde = kunde,
                GeraetName = geraet,
                Hersteller = hersteller,
                Modell = modell,
                GeraetNr = geraetNr,
                Kommentar = kommentar,
                WoAktuell = woAktuell,
                ExBesitzer = exBesitzer,
                Geliefert = DateTime.Now
            };

            await _database.AddGeraetAsync(neuesGeraet);
            Geraete.Add(neuesGeraet);
            await DisplayAlert("Erfolg", "Gerät wurde hinzugefügt!", "OK");
        }

        // ✅ DELETE BUTTON — deletes selected items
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
                Geraete.Remove(g);
            }

            GeraeteList.SelectedItems.Clear();
        }

        private async void OnFilternClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Filtern", "Filteroptionen werden bald hinzugefügt.", "OK");
        }

        private async void OnVeraendernClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Verändern", "Verändern wird bald verfügbar sein.", "OK");
        }
    }
}
