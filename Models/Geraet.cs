using SQLite;
using System;

namespace oxandoGeraetePool.Models
{
    public class Geraet
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Kunde { get; set; }
        public string Gerät { get; set; }
        public string Hersteller { get; set; }
        public string Modell { get; set; }
        public string GerätNR { get; set; }
        public DateTime? Geliefert { get; set; }
        public string Kommentar { get; set; }
        public string WoAktuell { get; set; }
        public DateTime? Abholdatum { get; set; }
        public string ExBesitzer { get; set; }
        public DateTime? KundeZurückgeschickt { get; set; }

    }
}
