using CommunityToolkit.Maui.Views;
using oxandoGeraetePool.Models;

namespace oxandoGeraetePool;

public partial class GeraetPopup : Popup
{
    private readonly Geraet? _bearbeitetesGeraet;
    private readonly bool _istBearbeitung;

    public GeraetPopup()
    {
        InitializeComponent();
        _istBearbeitung = false;
        TitelLabel.Text = "Neues Gerät hinzufügen";
        SpeichernButton.Text = "Hinzufügen";
    }

    public GeraetPopup(Geraet geraetZumBearbeiten)
    {
        InitializeComponent();
        _istBearbeitung = true;
        _bearbeitetesGeraet = geraetZumBearbeiten;

        TitelLabel.Text = "Gerät bearbeiten";
        TitelLabel.TextColor = Color.FromArgb("#B71559");
        TitelFrame.BorderColor = Color.FromArgb("#B71559");
        SpeichernButton.Text = "Speichern";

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
        Kommentar2Entry.Text = geraetZumBearbeiten.Kommentar2;
        InternRadio.IsChecked = geraetZumBearbeiten.IsIntern;
        ExternRadio.IsChecked = !geraetZumBearbeiten.IsIntern;
    }

    // Abbrechen-Button
    private void OnAbbrechenClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    //Speichern-Button
    private void OnAddClicked(object sender, EventArgs e)
    {
        bool isIntern = InternRadio.IsChecked;

        if (_istBearbeitung && _bearbeitetesGeraet != null)
        {
            // Gerät aktualisieren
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
            _bearbeitetesGeraet.Kommentar2 = Kommentar2Entry.Text;
            _bearbeitetesGeraet.AnKundeZurueckgeschickt = AnKundeZurueckgeschicktEntry.Text;
            _bearbeitetesGeraet.IsIntern = isIntern;

            Close(_bearbeitetesGeraet);
        }
        else
        {
            // Neues Gerät erstellen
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
                AnKundeZurueckgeschickt = AnKundeZurueckgeschicktEntry.Text,
                IsIntern = isIntern
            };

            Close(neuesGeraet);
        }
    }
}
