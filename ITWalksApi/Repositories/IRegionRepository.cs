using ITWalksApi.Modelli.Dominio;
using System.Dynamic;
using System.Runtime.InteropServices;

namespace ITWalksApi.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Regione>> GetAllAsync();
        Task<Regione?>GetByIdAsync(Guid id);
        Task<Regione>CreateAsync(Regione regione);
        Task<Regione?> UpdateAsync(Guid Id, Regione regione);
        Task<Regione?> DeleteAsync(Guid id);
    }
}
