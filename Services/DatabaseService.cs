using SQLite;
using oxandoGeraetePool.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace oxandoGeraetePool.Services
{
    public class DatabaseService : IDatabaseService
    {

        public  SQLiteAsyncConnection Database;
        public const string DatabaseFilename = "geraete.db3";

        // Name der Datenbank im Raw-Ordner
       

        public  DatabaseService()
        {
            // Pfad, wo die App die DB speichern wird
            string databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

            // Kopiere die DB aus Resources/Raw, falls sie noch nicht existiert
            if (!File.Exists(databasePath))
            {
                CopyDatabaseFromRawAssets(databasePath).Wait();
            }

            // SQLite-Verbindung erstellen
            Database = new SQLiteAsyncConnection(databasePath);
            Database.CreateTableAsync<Geraet>().Wait();
        }

        private async Task CopyDatabaseFromRawAssets(string destinationPath)
        {
            // Die Datei wird aus dem Raw-Ordner geladen
            using var stream = await FileSystem.OpenAppPackageFileAsync(DatabaseFilename);
            using var newStream = File.Create(destinationPath);
            await stream.CopyToAsync(newStream);
        }

        // Methoden zum Arbeiten mit der DB
        public Task<List<Geraet>> GetGeraeteAsync()
        {
            return Database.Table<Geraet>().ToListAsync();
        }

        public Task AddGeraetAsync(Geraet geraet)
        {
            return Database.InsertAsync(geraet);
        }

        public Task DeleteGeraetAsync(Geraet geraet)
        {
            return Database.DeleteAsync(geraet);
        }

        public Task UpdateGeraetAsync(Geraet geraet)
        {
            return Database.UpdateAsync(geraet);
        }
    }
}
