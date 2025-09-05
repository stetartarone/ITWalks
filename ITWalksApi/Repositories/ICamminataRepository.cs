using ITWalksApi.Modelli.Dominio;

namespace ITWalksApi.Repositories
{
    public interface ICamminataRepository
    {
        Task<Camminata>CreateAsync(Camminata camminata);
        Task<List<Camminata>> GetAllAsync(string? filterOn = null,string? filterQuery = null , string? sortBy = null, bool isAscending = true, int NumeroPagine = 1, int dimensionePagina = 1000);
        Task <Camminata?>GetByIdAsync(Guid id);
        Task<Camminata?> UpdateAsync(Guid id, Camminata camminata);
        Task<Camminata?> DeleteAsync(Guid id);
    }
}
