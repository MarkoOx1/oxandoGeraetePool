using CommunityToolkit.Maui.Views;
using oxandoGeraetePool.Models;

namespace oxandoGeraetePool;

public partial class Popup : CommunityToolkit.Maui.Views.Popup
{
    public Popup()
    {
        InitializeComponent();
    }

    private void OnHinzufuegenClicked(object sender, EventArgs e)
    {
        var neuesGeraet = new Geraet
        {
            Kunde = KundeEntry.Text,
            Name = GeraetEntry.Text,
            Hersteller = HerstellerEntry.Text,
            Modell = ModellEntry.Text,
            GeraeteNummer = GeraeteNrEntry.Text,
            Geliefert = GeliefertEntry.Text,
            Kommentar = KommentarEntry.Text,
            WoAktuell = WoAktuellEntry.Text,
            Abholdatum = AbholdatumEntry.Text,
            ExBesitzer = ExBesitzerEntry.Text,
            AnKundeZurueckgeschickt = AnKundeZurueckgeschicktEntry.Text
        };

        Close(neuesGeraet);
    }

    private void OnAbbrechenClicked(object sender, EventArgs e)
    {
        Close(null);
    }
}
