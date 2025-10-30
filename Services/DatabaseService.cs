using oxandoGeraetePool.Models;

namespace oxandoGeraetePool.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public string DatabasePath = @"C:\Users\i0152\OneDrive - oxando GmbH\Geräte App\Database\geraete.db3";

        public DatabaseService()
        {
            var dbPath = DatabasePath;

            var folder = Path.GetDirectoryName(dbPath);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Geraet>().Wait();
        }

    public Task<List<Geraet>> GetGeraeteAsync()
    {
        return Task.FromResult(_geraete);
    }

    public Task AddGeraetAsync(Geraet geraet)
    {
        _geraete.Add(geraet);
        return Task.CompletedTask;
    }
}
