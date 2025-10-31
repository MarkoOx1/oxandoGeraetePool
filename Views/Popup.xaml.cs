using CommunityToolkit.Maui.Views;
using oxandoGeraetePool.Models;

namespace oxandoGeraetePool;

public partial class Popup : CommunityToolkit.Maui.Views.Popup
{
    private readonly Geraet _bearbeitetesGeraet;
    private readonly bool _istBearbeitung;

    // Standard-Konstruktor (für "Hinzufügen")
    public Popup()
    {
        InitializeComponent();
        _istBearbeitung = false;
    }

    // Überladener Konstruktor (für "Bearbeiten")
    public Popup(Geraet geraetZumBearbeiten)
    {
        InitializeComponent();
        _istBearbeitung = true;
        _bearbeitetesGeraet = geraetZumBearbeiten;

        // Felder mit bestehenden Werten füllen
        KundeEntry.Text = geraetZumBearbeiten.Kunde;
        GeraetNameEntry.Text = geraetZumBearbeiten.GeraetName;
        HerstellerEntry.Text = geraetZumBearbeiten.Hersteller;
        ModellEntry.Text = geraetZumBearbeiten.Modell;
        GeraetNrEntry.Text = geraetZumBearbeiten.GeraetNr;
        GeliefertEntry.Date = geraetZumBearbeiten.Geliefert;
        KommentarEntry.Text = geraetZumBearbeiten.Kommentar;
        WoAktuellEntry.Text = geraetZumBearbeiten.WoAktuell;
        AbholdatumEntry.Date = geraetZumBearbeiten.Abholdatum;
        ExBesitzerEntry.Text = geraetZumBearbeiten.ExBesitzer;
        AnKundeZurueckgeschicktEntry.Text = geraetZumBearbeiten.AnKundeZurueckgeschickt;
    }

    private void OnAbbrechenClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    private void OnHinzufuegenClicked(object sender, EventArgs e)
    {
        // Wenn Bearbeitung, aktualisieren wir das bestehende Gerät
        if (_istBearbeitung && _bearbeitetesGeraet != null)
        {
            _bearbeitetesGeraet.Kunde = KundeEntry.Text;
            _bearbeitetesGeraet.GeraetName = GeraetNameEntry.Text;
            _bearbeitetesGeraet.Hersteller = HerstellerEntry.Text;
            _bearbeitetesGeraet.Modell = ModellEntry.Text;
            _bearbeitetesGeraet.GeraetNr = GeraetNrEntry.Text;
            _bearbeitetesGeraet.Geliefert = GeliefertEntry.Date;
            _bearbeitetesGeraet.Kommentar = KommentarEntry.Text;
            _bearbeitetesGeraet.WoAktuell = WoAktuellEntry.Text;
            _bearbeitetesGeraet.Abholdatum = AbholdatumEntry.Date;
            _bearbeitetesGeraet.ExBesitzer = ExBesitzerEntry.Text;
            _bearbeitetesGeraet.AnKundeZurueckgeschickt = AnKundeZurueckgeschicktEntry.Text;

            Close(_bearbeitetesGeraet);
        }
        else
        {
            // Neues Gerät hinzufügen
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
    }
}
