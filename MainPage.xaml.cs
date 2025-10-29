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
    }
}
