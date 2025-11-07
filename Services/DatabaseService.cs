using SQLite;
using oxandoGeraetePool.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace oxandoGeraetePool.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        private const string DatabaseFileName = "geraete.db3";

        public DatabaseService()
        {
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

            if (!File.Exists(databasePath))
            {
                try
                {
                    CopyDatabaseFromRawAssets(databasePath).Wait();
                }
                catch
                {
                }
            }

            _database = new SQLiteAsyncConnection(databasePath);
            _database.CreateTableAsync<Geraet>().Wait();
            _database.CreateTableAsync<HistoryEntry>().Wait();
        }

        private async Task CopyDatabaseFromRawAssets(string destinationPath)
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync(DatabaseFileName);
                using var newStream = File.Create(destinationPath);
                await stream.CopyToAsync(newStream);
            }
            catch
            {
            }
        }

        public Task<List<Geraet>> GetGeraeteAsync()
        {
            return _database.Table<Geraet>().ToListAsync();
        }

        public Task<int> AddGeraetAsync(Geraet geraet)
        {
            return _database.InsertAsync(geraet);
        }

        public Task<int> DeleteGeraetAsync(Geraet geraet)
        {
            return _database.DeleteAsync(geraet);
        }

        public Task<int> UpdateGeraetAsync(Geraet geraet)
        {
            return _database.UpdateAsync(geraet);
        }

        // ===================== History / Logs =====================
        public Task<int> AddHistoryEntryAsync(string aktion, string beschreibung)
        {
            var entry = new HistoryEntry
            {
                Timestamp = DateTime.Now,
                Aktion = aktion,
                Beschreibung = beschreibung
            };
            return _database.InsertAsync(entry);
        }

        public Task<List<HistoryEntry>> GetHistoryEntriesAsync()
        {
            // Neueste zuerst
            return _database.Table<HistoryEntry>()
                            .OrderByDescending(h => h.Timestamp)
                            .ToListAsync();
        }

        public string GetChangesText(Geraet oldGeraet, Geraet newGeraet)
        {
            var changes = new List<string>();

            void AddChange(string feld, string alt, string neu)
            {
                if (alt != neu)
                    changes.Add($"{feld} geändert von '{alt ?? "(leer)"}' zu '{neu ?? "(leer)"}'");
            }

            AddChange("Kunde", oldGeraet.Kunde, newGeraet.Kunde);
            AddChange("Gerät", oldGeraet.GeraetName, newGeraet.GeraetName);
            AddChange("Hersteller", oldGeraet.Hersteller, newGeraet.Hersteller);
            AddChange("Modell", oldGeraet.Modell, newGeraet.Modell);
            AddChange("Gerätenummer", oldGeraet.GeraetNr, newGeraet.GeraetNr);
            AddChange("Geliefert", oldGeraet.Geliefert.ToString("dd.MM.yyyy"), newGeraet.Geliefert.ToString("dd.MM.yyyy"));
            AddChange("Kommentar", oldGeraet.Kommentar, newGeraet.Kommentar);
            AddChange("Wo aktuell", oldGeraet.WoAktuell, newGeraet.WoAktuell);
            AddChange("Abholdatum", oldGeraet.Abholdatum.ToString("dd.MM.yyyy"), newGeraet.Abholdatum.ToString("dd.MM.yyyy"));
            AddChange("Ex-Besitzer", oldGeraet.ExBesitzer, newGeraet.ExBesitzer);
            AddChange("Zurückgeschickt", oldGeraet.AnKundeZurueckgeschickt, newGeraet.AnKundeZurueckgeschickt);
            AddChange("Kategorie", oldGeraet.IsIntern ? "Intern" : "Extern", newGeraet.IsIntern ? "Intern" : "Extern");

            return changes.Count > 0
                ? string.Join("; ", changes)
                : "Keine Änderungen erkannt.";
        }

        // Optional: Reinigung alter Einträge (z.B. älter als X Tage)
        public async Task CleanupOldHistoryAsync(int olderThanDays = 90)
        {
            var cutoff = DateTime.Now.AddDays(-olderThanDays);
            var old = await _database.Table<HistoryEntry>().Where(h => h.Timestamp < cutoff).ToListAsync();
            foreach (var e in old)
                await _database.DeleteAsync(e);
        }
    }
}
