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

        private async void OnSuchenClicked(object sender, EventArgs e)
        {
            var popup = new SearchPopup();
            var result = await this.ShowPopupAsync(popup);
            if (result is null) return;

            var filters = (dynamic)result;

            var allGeraete = await _database.GetGeraeteAsync(); // load everything from DB
            Geraete.Clear();

            foreach (var g in allGeraete)
            {
                bool match =
                    (string.IsNullOrWhiteSpace(filters.Kunde) || g.Kunde.Contains(filters.Kunde, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(filters.Geraet) || g.GeraetName.Contains(filters.Geraet, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(filters.GeraetNr) || g.GeraetNr.Contains(filters.GeraetNr, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(filters.Modell) || g.Modell.Contains(filters.Modell, StringComparison.OrdinalIgnoreCase)) &&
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
                Geraete.Add(neuesGeraet);
            }
            await LadeGeraeteAsync();

        }
        //Delete Button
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
            await LadeGeraeteAsync();
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            try
            {
                // Reset filter checkboxes
                InternCheckBox.IsChecked = false;
                ExternCheckBox.IsChecked = false;

                // Load all data fresh from the database
                var geraeteAusDb = await _database.GetGeraeteAsync();

                // Clear and re-add all items to the ObservableCollection
                Geraete.Clear();
                foreach (var g in geraeteAusDb)
                    Geraete.Add(g);

                // Reset the CollectionView binding
                GeraeteList.ItemsSource = Geraete;

            }
            catch (Exception ex)
            {
                await DisplayAlert("Fehler", $"Beim Aktualisieren ist ein Fehler aufgetreten:\n{ex.Message}", "OK");
            }
        }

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
                await _database.UpdateGeraetAsync(bearbeitetesGeraet);

                await LadeGeraeteAsync();
            }
        }

        private async void OnHistoryClicked(object sender, EventArgs e)
        {
            return;
        }
        private void OnFilterChanged(object sender, CheckedChangedEventArgs e)
        {
            // If no data yet, do nothing
            if (Geraete == null || Geraete.Count == 0)
                return;

            // Get current filter states
            bool showIntern = InternCheckBox.IsChecked;
            bool showExtern = ExternCheckBox.IsChecked;

            // Apply filters
            IEnumerable<Geraet> filteredList = Geraete;

            if (showIntern && !showExtern)
                filteredList = Geraete.Where(g => g.IsIntern);
            else if (!showIntern && showExtern)
                filteredList = Geraete.Where(g => !g.IsIntern);
            else if (!showIntern && !showExtern)
                filteredList = Geraete; // both unchecked → show all

            // Update the list
            GeraeteList.ItemsSource = filteredList.ToList();
        }
    }
}
