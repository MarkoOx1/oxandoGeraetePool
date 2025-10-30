using oxandoGeraetePool.Models;
using oxandoGeraetePool.Services;
using System.Collections.ObjectModel;

namespace oxandoGeraetePool
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _database;
        private ObservableCollection<Geraet> _geraete;

        public MainPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _geraete = new ObservableCollection<Geraet>();
            //GeraeteCollectionView.ItemsSource = _geraete;
            BindingContext = this;
            GeraeteList.ItemsSource = _geraete;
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


        private async void OnSuchenClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Suchen", "Suchfunktion wird bald verfügbar sein.", "OK");
        }

        private async void OnAddClicked(object sender, EventArgs e)
        {
            // 🔹 Kunde
            string kunde = await DisplayPromptAsync("Neues Gerät", "Kundenname:");
            if (string.IsNullOrWhiteSpace(kunde))
                return;

            // 🔹 Gerät
            string geraetName = await DisplayPromptAsync("Neues Gerät", "Gerätetyp:");
            if (string.IsNullOrWhiteSpace(geraetName))
                return;

            // 🔹 Hersteller
            string hersteller = await DisplayPromptAsync("Neues Gerät", "Hersteller:");
            if (string.IsNullOrWhiteSpace(hersteller))
                hersteller = "-";

            // 🔹 Modell
            string modell = await DisplayPromptAsync("Neues Gerät", "Modell:");
            if (string.IsNullOrWhiteSpace(modell))
                modell = "-";

            // 🔹 Gerät-Nummer
            string geraetNr = await DisplayPromptAsync("Neues Gerät", "Gerät-Nr.:");
            if (string.IsNullOrWhiteSpace(geraetNr))
                geraetNr = "-";

            // 🔹 Kommentar
            string kommentar = await DisplayPromptAsync("Neues Gerät", "Kommentar:");
            if (string.IsNullOrWhiteSpace(kommentar))
                kommentar = "-";

            // 🔹 Wo aktuell
            string woAktuell = await DisplayPromptAsync("Neues Gerät", "Wo befindet sich das Gerät aktuell?");
            if (string.IsNullOrWhiteSpace(woAktuell))
                woAktuell = "-";

            // 🔹 Abholdatum (optional Datum)
            string abholdatumText = await DisplayPromptAsync("Neues Gerät", "Abholdatum (TT.MM.JJJJ) oder leer lassen:");
            DateTime? abholdatum = null;
            if (DateTime.TryParse(abholdatumText, out DateTime parsedAbholdatum))
                abholdatum = parsedAbholdatum;

            // 🔹 Ex-Besitzer
            string exBesitzer = await DisplayPromptAsync("Neues Gerät", "Ex-Besitzer:");
            if (string.IsNullOrWhiteSpace(exBesitzer))
                exBesitzer = "-";

            // 🔹 An Kunde zurückgeschickt
            bool anKundeZurueck = await DisplayAlert("Neues Gerät", "Wurde das Gerät bereits an den Kunden zurückgeschickt?", "Ja", "Nein");
            DateTime? kundeZurueckgeschickt = anKundeZurueck ? DateTime.Now : null;

            // 🧠 Neues Objekt erstellen
            var neuesGeraet = new Geraet
            {
                Kunde = kunde,
                Gerät = geraetName,
                Hersteller = hersteller,
                Modell = modell,
                GerätNR = geraetNr,
                Kommentar = kommentar,
                WoAktuell = woAktuell,
                Abholdatum = abholdatum,
                ExBesitzer = exBesitzer,
                Geliefert = DateTime.Now, 
                
            };

            // 💾 In Datenbank speichern
            await _database.AddGeraetAsync(neuesGeraet);

            // 🔄 Zur ObservableCollection hinzufügen (UI aktualisiert sich sofort)
            _geraete.Add(neuesGeraet);

            await DisplayAlert("Erfolg", "Gerät wurde erfolgreich hinzugefügt!", "OK");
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
}
