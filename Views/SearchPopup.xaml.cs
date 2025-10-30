using CommunityToolkit.Maui.Views;

namespace oxandoGeraetePool.Views;

public partial class SearchPopup
{
    public SearchPopup()
    {
        InitializeComponent();
    }

    private void OnSearchClicked(object sender, EventArgs e)
    {
        var filters = new
        {
            Kunde = KundeEntry.Text,
            Geraet = GeraetEntry.Text,
            GeraetNr = GeraetNrEntry.Text,
            Modell = ModellEntry.Text,
            Intern = InternCheckBox.IsChecked,
            Extern = ExternCheckBox.IsChecked
        };

        Close(filters); // pass all filter values back to MainPage
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close(null); // ? Close popup without result
    }
}
