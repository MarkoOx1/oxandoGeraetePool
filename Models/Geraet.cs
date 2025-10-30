namespace oxandoGeraetePool.Models;

public class Geraet
{
    public int Id { get; set; }
    public string Kunde { get; set; }
    public string Name { get; set; }
    public string Hersteller { get; set; }
    public string Modell { get; set; }
    public string GeraeteNummer { get; set; }
    public string Geliefert { get; set; }
    public string Kommentar { get; set; }
    public string WoAktuell { get; set; }
    public string Abholdatum { get; set; }
    public string ExBesitzer { get; set; }
    public string AnKundeZurueckgeschickt { get; set; }
}
