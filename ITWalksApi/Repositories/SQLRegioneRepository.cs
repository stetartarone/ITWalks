using ITWalksApi.Data;
using ITWalksApi.Modelli.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ITWalksApi.Repositories
{
    public class SQLRegioneRepository : IRegionRepository
    {
        private readonly ITWalksDbContext dbContext;
        public SQLRegioneRepository(ITWalksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<Regione> Creare(Regione regione)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Regione>> GetAllAsync()
        {
            return await dbContext.Regiones.ToListAsync();
        }
        public async Task<Regione?> GetByIdAsync(Guid id)
        {
            return await dbContext.Regiones.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Regione> CreateAsync(Regione regione)
        {
            //Add the new region to the database
            await dbContext.Regiones.AddAsync(regione);
            //Save changes to the database
            await dbContext.SaveChangesAsync();
            //Return the created region
            return regione;
        }
        public async Task<Regione?> DeleteAsync(Guid id)
        {
            var Regioneesistente = await dbContext.Regiones.FirstOrDefaultAsync(x => x.Id == id);
            if (Regioneesistente == null)
            {
                return null;// Region not found
            }
                dbContext.Regiones.Remove(Regioneesistente);
                dbContext.SaveChangesAsync();
                return Regioneesistente; // Return the deleted region
        }
        public async Task<Regione?> UpdateAsync(Guid Id, Regione regione)
        {
            var existingRegione = await dbContext.Regiones.FirstOrDefaultAsync(x => x.Id == Id);
            if (existingRegione == null)
            {
                return null; // Region not found
            }
            else
            {
                existingRegione.Code = regione.Code;
                existingRegione.Name = regione.Name;
                existingRegione.RegionImageUrl = regione.RegionImageUrl;

                await dbContext.SaveChangesAsync();
                return existingRegione; // Return the updated region
            }
        }

    }
}
