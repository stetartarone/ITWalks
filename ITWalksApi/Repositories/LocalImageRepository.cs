using ITWalksApi.Data;
using ITWalksApi.Modelli.Dominio;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;

namespace ITWalksApi.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment webHostEnvironment;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly ITWalksDbContext dbContext;

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment, 
            IHttpContextAccessor httpContextAccessor,
            ITWalksDbContext dbContext )
        {
            this.webHostEnvironment = webHostEnvironment;
            this.httpContextAccessor = httpContextAccessor;
            this.dbContext = dbContext;
        }
        public async Task<Image> Upload(Image image)
        {
            var localFilePath = Path.Combine(webHostEnvironment.ContentRootPath, "Immagini", 
              $"{image.FileName}{image.FileExstension}");
            //Upload Image to Local Path
            using var stream = new FileStream(localFilePath, FileMode.Create);
            await image.File.CopyToAsync(stream);
            
            //https://localhost:1234/immagini/image.jpg
            var urlFilePath =$"{httpContextAccessor.HttpContext.Request.Scheme}://{httpContextAccessor.HttpContext.Request.Host}{httpContextAccessor.HttpContext.Request.PathBase}/Immagini/{image.FileName}{image.FileExstension}";
            image.FilePath = urlFilePath;

            //Aggiungere Immagine alla tabella
            await dbContext.Immagini.AddAsync(image);
            await dbContext.SaveChangesAsync();
            return image;


        }
    }
}
