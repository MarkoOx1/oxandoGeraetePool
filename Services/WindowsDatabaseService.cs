using oxandoGeraetePool.Models;
using SQLite;

namespace oxandoGeraetePool.Services
{
    public class WindowsDatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection _dataBase;
        private const string _databaseFilename = "geraete.db3";

        public WindowsDatabaseService()
        {
            // Pfad, wo die App die DB speichern wird
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, _databaseFilename);

            // Kopiere die DB aus Resources/Raw, falls sie noch nicht existiert
            if (!File.Exists(databasePath))
            {
                CopyDatabaseFromRawAssets(databasePath).Wait();
            }

            // SQLite-Verbindung erstellen
            _dataBase = new SQLiteAsyncConnection(databasePath);
            _dataBase.CreateTableAsync<Geraet>().Wait();
        }

        private async Task CopyDatabaseFromRawAssets(string destinationPath)
        {
            // Die Datei wird aus dem Raw-Ordner geladen
            await using var stream = await FileSystem.OpenAppPackageFileAsync(_databaseFilename);
            await using var newStream = File.Create(destinationPath);
            await stream.CopyToAsync(newStream);
        }

        // Methoden zum Arbeiten mit der DB
        public Task<List<Geraet>> GetGeraeteAsync()
        {
            return _dataBase.Table<Geraet>().ToListAsync();
        }

        public Task AddGeraetAsync(Geraet geraet)
        {
            return _dataBase.InsertAsync(geraet);
        }

        public Task DeleteGeraetAsync(Geraet geraet)
        {
            return _dataBase.DeleteAsync(geraet);
        }

        public Task UpdateGeraetAsync(Geraet geraet)
        {
            return _dataBase.UpdateAsync(geraet);
        }
    }
}
