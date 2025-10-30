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

        // Vollständiger Pfad inklusive Dateiname
        public string DatabasePath = @"C:\Users\i0152\OneDrive\GeraeteApp\Database\geraete.db3";

        public DatabaseService()
        {
            var folder = Path.GetDirectoryName(DatabasePath);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            _database = new SQLiteAsyncConnection(DatabasePath);
            _database.CreateTableAsync<Geraet>().Wait();
        }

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
    public Task DeleteGeraetAsync(Geraet geraet)
    {
        _geraete.Remove(geraet);
        return Task.CompletedTask;
    }

}
