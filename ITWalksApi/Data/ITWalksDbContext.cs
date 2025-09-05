using ITWalksApi.Modelli.Dominio;
using Microsoft.EntityFrameworkCore;

namespace ITWalksApi.Data
{
    public class ITWalksDbContext :DbContext
    {
        public ITWalksDbContext(DbContextOptions<ITWalksDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }
        public DbSet <Difficolta> Difficoltas { get; set; }
        public DbSet <Regione> Regiones { get; set; }
        public DbSet<Camminata> Camminatas { get; set; }
        public DbSet <Image> Immagini { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Seed Data for Difficolta
            //Facili, Medie, Difficili
            var difficolta = new List<Difficolta>()
            {
                new Difficolta() { Id = Guid.Parse("b18539ba-4c78-4ea4-939a-8440dd529cf5"), Name = "Facile" },
                new Difficolta() { Id = Guid.Parse("7438e700-fc1a-44c8-94f1-7b33f5eee267"), Name = "Media" },
                new Difficolta() { Id = Guid.Parse("ae3e9a19-981d-4706-be50-3287ca7404a0"), Name = "Difficile" }
            };
            //Senina le difficoltà nel database
            modelBuilder.Entity<Difficolta>().HasData(difficolta);
            //Seed Data for Regione
            var regioni = new List<Regione>
            {
                new Regione { Id = Guid.Parse("a7810d82-4ab5-4481-b64f-c7b36daf4eff"), Code = "IT-01", Name = "Piemonte", RegionImageUrl = "https://example.com/piemonte.jpg" },
                new Regione { Id = Guid.Parse("4f9a99ac-df1b-4dc8-92ab-f473e5b0d91b"), Code = "IT-02", Name = "Lombardia", RegionImageUrl = "https://example.com/lombardia.jpg" },
                new Regione { Id = Guid.Parse("2a518405-eb86-46d5-8a57-53c1104cd82b"), Code = "IT-03", Name = "Liguria", RegionImageUrl = "https://example.com/liguria.jpg" }
            };
            modelBuilder.Entity<Regione>().HasData(regioni);
        }
    }
}
