using ITWalksApi.Data;
using ITWalksApi.Modelli.Dominio;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace ITWalksApi.Repositories
{
    public class SQLCamminataRepository : ICamminataRepository
    {
        private readonly ITWalksDbContext dbContext;
        public SQLCamminataRepository(ITWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<Camminata> CreateAsync(Camminata camminata)
        {
            await dbContext.Camminatas.AddAsync(camminata);
            await dbContext.SaveChangesAsync();
            return camminata;
        }
        public async Task<List<Camminata>> GetAllAsync(string? filterOn = null, string? filterQuery = null, string? sortBy = null, bool isAscending = true, int NumeroPagine = 1, int dimensionePagina = 1000)
        {
            var camminata = dbContext.Camminatas
                .Include("Difficolta")
                .Include("Regione")
                .AsQueryable();

            //Filtrering
            if(string.IsNullOrEmpty(filterOn) == false  && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    camminata = camminata.Where(x => x.Name.Contains(filterQuery));
                }
            }
            //Sorting
            if(string.IsNullOrWhiteSpace(sortBy) == false)
            {
                if (sortBy.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    camminata = isAscending ? camminata.OrderBy(x => x.Name): camminata.OrderByDescending(x => x.Name);
                }
               else if(sortBy.Equals("Lunghezza", StringComparison.OrdinalIgnoreCase))
               {
                    camminata = isAscending ? camminata.OrderBy(x => x.LungInKm) : camminata.OrderByDescending(x => x.LungInKm);
               }
            }
            //Paging
            var skiprisultati = (NumeroPagine - 1) * dimensionePagina;

            return await camminata.Skip(skiprisultati).Take(dimensionePagina).ToListAsync();
            //return await dbContext.Camminatas.Include("Difficolta").Include("Regione").ToListAsync();
        }
        public async Task<Camminata?> GetByIdAsync(Guid id)
        {
              return await dbContext.Camminatas
                .Include("Difficolta")
                .Include("Regione")
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Camminata?> UpdateAsync(Guid id, Camminata camminata)
        {
            var existingCamminata = await dbContext.Camminatas.FirstOrDefaultAsync(x => x.Id == id);
            if(existingCamminata == null)
            {
                return null; // Camminata not found
            }
            //Modifica dei campi esistenti
            existingCamminata.Name = camminata.Name;
            existingCamminata.Description = camminata.Description;
            existingCamminata.LungInKm= camminata.LungInKm;
            existingCamminata.WalkImageUrl = camminata.WalkImageUrl;
            existingCamminata.DifficoltaId = camminata.DifficoltaId;
            existingCamminata.RegioneId = camminata.RegioneId;
            
            await dbContext.SaveChangesAsync();
            return existingCamminata; // Return the updated camminata
        }
        public async Task<Camminata?> DeleteAsync(Guid id)
        {
            var esisteCamminata = await dbContext.Camminatas.FirstOrDefaultAsync(x => x.Id == id);
            if(esisteCamminata == null)
            {
                return null; // Camminata not found
            }
            dbContext.Camminatas.Remove(esisteCamminata);
            dbContext.SaveChangesAsync();
            return esisteCamminata; // Return the deleted camminata
        }
    }
}