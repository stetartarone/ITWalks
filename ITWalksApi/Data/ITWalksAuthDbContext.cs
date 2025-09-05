using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ITWalksApi.Data
{
    public class ITWalksAuthDbContext : IdentityDbContext
    {
        public ITWalksAuthDbContext(DbContextOptions<ITWalksAuthDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var letturaRuoloId = "83ff4e52-c966-43a4-a9c5-1fdc2c7fdfb0";
            var scritturaRuoloId = "926696eb-25c8-4ade-8db9-4fbc36ec6aef";
            // Creazione dei ruoli Lettura e Scrittura
            var ruoli =  new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = letturaRuoloId,
                    ConcurrencyStamp = letturaRuoloId,
                    Name = "Lettura",
                    NormalizedName = "Lettura".ToUpper()
                },
                new IdentityRole
                {
                    Id = scritturaRuoloId,
                    ConcurrencyStamp = scritturaRuoloId,
                    Name = "Scrittura",
                    NormalizedName = "Scrittura".ToUpper()
                }
            };
            builder.Entity<IdentityRole>().HasData(ruoli);
        }
    }
}
