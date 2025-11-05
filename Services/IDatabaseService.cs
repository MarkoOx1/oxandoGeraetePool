using oxandoGeraetePool.Models;
using SQLite;

namespace oxandoGeraetePool.Services
{
    public interface IDatabaseService
    {

        Task InitializeAsync();
        Task AddGeraetAsync(Geraet geraet);
        Task DeleteGeraetAsync(Geraet geraet);
        Task<List<Geraet>> GetGeraeteAsync();
        Task UpdateGeraetAsync(Geraet geraet);
    }
}