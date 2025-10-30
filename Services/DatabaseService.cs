using oxandoGeraetePool.Models;

namespace oxandoGeraetePool.Services;

public class DatabaseService
{
    private readonly List<Geraet> _geraete = new();

    public Task<List<Geraet>> GetGeraeteAsync()
    {
        return Task.FromResult(_geraete);
    }

    public Task AddGeraetAsync(Geraet geraet)
    {
        _geraete.Add(geraet);
        return Task.CompletedTask;
    }
    public Task DeleteGeraetAsync(Geraet geraet)
    {
        _geraete.Remove(geraet);
        return Task.CompletedTask;
    }

}
