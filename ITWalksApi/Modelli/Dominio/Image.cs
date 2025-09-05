using System.ComponentModel.DataAnnotations.Schema;

namespace ITWalksApi.Modelli.Dominio
{
    public class Image
    {
        public Guid Id { get; set; }
        [NotMapped]
        public IFormFile File { get; set; }
        public string FileName { get; set; }
        public string? FileDescription { get; set; }
        public string FileExstension { get; set; }
        public long FileSizeImageInBytes { get; set; }
        public string FilePath { get; set; }
    }
}
