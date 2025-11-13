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

        // Gruppieren nach Datum (Heute, Gestern, usw.)
        var grouped = entries
            .GroupBy(e => GetGroupKey(e.Timestamp))
            .Select(g => new GroupedHistory(g.Key, g.ToList()))
            .ToList();

        HistoryList.ItemsSource = grouped;
    }

    private string GetGroupKey(DateTime date)
    {
        var today = DateTime.Today;

        if (date.Date == today)
            return "Heute";
        if (date.Date == today.AddDays(-1))
            return "Gestern";
        if (date.Date >= today.AddDays(-7))
            return "Letzte 7 Tage";
        if (date.Date >= today.AddDays(-30))
            return "Letzter Monat";
        return "Älter";
    }

    private void OnCloseClicked(object sender, EventArgs e)
    {
        Close(null);
    }

    // Einzelnen Eintrag löschen
    private async void OnDeleteEntryClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.CommandParameter is int id)
        {
            bool confirm = await App.Current.MainPage.DisplayAlert(
                "Eintrag löschen?",
                "Möchtest du diesen Verlaufseintrag wirklich löschen?",
                "Ja", "Abbrechen");

            if (confirm)
            {
                await _database.DeleteHistoryEntryAsync(id);
                LoadHistory();
            }
        }
    }

    // Gesamten Verlauf löschen
    private async void OnClearHistoryClicked(object sender, EventArgs e)
    {
        bool confirm = await App.Current.MainPage.DisplayAlert(
            "Verlauf löschen?",
            "Möchtest du wirklich den gesamten Verlauf löschen?",
            "Ja", "Abbrechen");

        if (confirm)
        {
            await _database.ClearHistoryAsync();
            LoadHistory();
        }
    }
}

// Gruppe für CollectionView
public class GroupedHistory : List<HistoryEntry>
{
    public string Key { get; }

    public GroupedHistory(string key, IEnumerable<HistoryEntry> entries)
        : base(entries)
    {
        Key = key;
    }
}
