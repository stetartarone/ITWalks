using ITWalksApi.Modelli.Dominio;
using ITWalksApi.Modelli.DTO;
using ITWalksApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ITWalksApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImageController : ControllerBase
    {
        private readonly IImageRepository imageRepository;

        public ImageController(IImageRepository imageRepository)
        {
            this.imageRepository = imageRepository;
        }
        //POST: /api/Images/Upload
        [HttpPost]
        [Route("Upload")]
        public async Task<IActionResult> Upload([FromForm] ImageUploadRequestDto request )
        {
            ValidateFileUpload(request);
            if(ModelState.IsValid)
            {
                //convert DTO to Domanin Model
                var imageDomainModel = new Image
                {
                    File = request.File,
                    FileExstension = Path.GetExtension(request.File.FileName),
                    FileSizeImageInBytes = request.File.Length,
                    FileName = request.File.FileName,
                    FileDescription = request.FileDescription
                };
                //User repository to upload image
                await imageRepository.Upload(imageDomainModel);
                return Ok(imageDomainModel);
            }
            return BadRequest(ModelState);
        }
        private void ValidateFileUpload(ImageUploadRequestDto request)
        {
            var allowedExstensions = new string[] { ".jpg", ".jpeg", ".png" };
            if(!allowedExstensions.Contains(Path.GetExtension(request.File.FileName)))
            {
                ModelState.AddModelError("file", "Estensione file non supportato");
            }
            if(request.File.Length > 10485760)
            {
                ModelState.AddModelError("file", "Dimensione del file più grande di 10M, per favore inserisci una dimensione più piccola" );
            }
        }
    }
}
