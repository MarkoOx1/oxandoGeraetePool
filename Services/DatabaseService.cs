using SQLite;
using oxandoGeraetePool.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;

namespace oxandoGeraetePool.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "geraete.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Geraet>().Wait();
        }

        public Task<List<Geraet>> GetGeraeteAsync()
        {
            return _database.Table<Geraet>().ToListAsync();
        }

        public Task<int> SaveGeraetAsync(Geraet item)
        {
            if (item.Id != 0)
                return _database.UpdateAsync(item);
            else
                return _database.InsertAsync(item);
        }

        public Task<int> DeleteGeraetAsync(Geraet item)
        {
            return _database.DeleteAsync(item);
        }
        public async Task<int> AddGeraetAsync(Geraet geraet)
        { 
            return await _database.InsertAsync(geraet);
        }
    }
}
