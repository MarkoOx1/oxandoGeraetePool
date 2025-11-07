using CommunityToolkit.Maui.Views;
using oxandoGeraetePool.Services;
using oxandoGeraetePool.Models;

namespace oxandoGeraetePool.Views;

public partial class HistoryPopup : Popup
{
    private readonly DatabaseService _database;

    public HistoryPopup()
    {
        InitializeComponent();
        _database = new DatabaseService();
        LoadHistory();
    }

    private async void LoadHistory()
    {
        var entries = await _database.GetHistoryEntriesAsync();
        HistoryList.ItemsSource = entries;
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        Close(null);
    }
}
