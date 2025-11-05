using SQLite;
using oxandoGeraetePool.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace oxandoGeraetePool.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        // Name der Datenbank im Raw-Ordner
        private const string DatabaseFileName = "geraete.db3";

        public DatabaseService()
        {
            // Pfad, wo die App die DB speichern wird
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);

            // Kopiere die DB aus Resources/Raw, falls sie noch nicht existiert
            if (!File.Exists(databasePath))
            {
                CopyDatabaseFromRawAssets(databasePath).Wait();
            }

            // SQLite-Verbindung erstellen
            _database = new SQLiteAsyncConnection(databasePath);
            _database.CreateTableAsync<Geraet>().Wait();
        }

        private async Task CopyDatabaseFromRawAssets(string destinationPath)
        {
            // Die Datei wird aus dem Raw-Ordner geladen
            using var stream = await FileSystem.OpenAppPackageFileAsync(DatabaseFileName);
            using var newStream = File.Create(destinationPath);
            await stream.CopyToAsync(newStream);
        }

        // Methoden zum Arbeiten mit der DB
        public Task<List<Geraet>> GetGeraeteAsync()
        {
            return _database.Table<Geraet>().ToListAsync();
        }

        public Task AddGeraetAsync(Geraet geraet)
        {
            return _database.InsertAsync(geraet);
        }

        public Task DeleteGeraetAsync(Geraet geraet)
        {
            return _database.DeleteAsync(geraet);
        }

        public Task UpdateGeraetAsync(Geraet geraet)
        {
            return _database.UpdateAsync(geraet);
        }
    }
}
