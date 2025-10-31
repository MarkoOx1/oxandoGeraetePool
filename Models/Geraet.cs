using SQLite;

namespace oxandoGeraetePool.Models;

public class Geraet
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Kunde { get; set; }
    public string GeraetName { get; set; }
    public string Hersteller { get; set; }
    public string Modell { get; set; }
    public string GeraetNr { get; set; }

    public DateTime Geliefert { get; set; } 
    public string Kommentar { get; set; }
    public string WoAktuell { get; set; }
    public DateTime Abholdatum { get; set; } 
    public string ExBesitzer { get; set; }
    public string AnKundeZurueckgeschickt { get; set; }

    public bool IsIntern { get; set; }
    public string KategorieText => IsIntern ? "Intern" : "Extern";

}
