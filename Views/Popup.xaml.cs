using CommunityToolkit.Maui.Views;
using oxandoGeraetePool.Models;

namespace oxandoGeraetePool;

public partial class Popup : CommunityToolkit.Maui.Views.Popup
{
    public Popup()
    {
        InitializeComponent();
    }

    private async void OnHinzufuegenClicked(object sender, EventArgs e)
    {
        var neuesGeraet = new Geraet
        {
            Kunde = KundeEntry.Text,
            GeraetName = GeraetNameEntry.Text,
            Hersteller = HerstellerEntry.Text,
            Modell = ModellEntry.Text,
            GeraetNr = GeraetNrEntry.Text,
            Geliefert = GeliefertEntry.Date,
            Kommentar = KommentarEntry.Text,
            WoAktuell = WoAktuellEntry.Text,
            Abholdatum = AbholdatumEntry.Date,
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
