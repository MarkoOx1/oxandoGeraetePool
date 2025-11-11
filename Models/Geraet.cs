using SQLite;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace oxandoGeraetePool.Models
{
    public class Geraet : INotifyPropertyChanged
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Kunde { get; set; }
        public string GeraetName { get; set; }
        public string Hersteller { get; set; }
        public string Modell { get; set; }
        public string GeraetNr { get; set; }
        public string Kommentar2 { get; set; }
        public DateTime Geliefert { get; set; }
        public string Kommentar { get; set; }
        public string WoAktuell { get; set; }
        public DateTime Abholdatum { get; set; }
        public string ExBesitzer { get; set; }
        public DateTime AnKundeZurueckgeschickt { get; set; }

        private bool _isIntern;
        public bool IsIntern
        {
            get => _isIntern;
            set
            {
                if (_isIntern != value)
                {
                    _isIntern = value;
                    OnPropertyChanged();          // Notify IsIntern changed
                    OnPropertyChanged(nameof(KategorieText)); // Also notify KategorieText
                }
            }
        }

        // Computed property for UI
        public string KategorieText => IsIntern ? "Intern" : "Extern";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
