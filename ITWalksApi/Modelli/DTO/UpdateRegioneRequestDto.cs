using System.ComponentModel.DataAnnotations;

namespace ITWalksApi.Modelli.DTO
{
    public class UpdateRegioneRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Il codice deve avere almeno 3 caratteri.")]
        [MaxLength(3, ErrorMessage = "Il codice deve avere un massimo di 3 caratteri.")]
        public string Code { get; set; }
        [Required]
        [MaxLength(100, ErrorMessage = "Il nome deve avere un massimo di 100 caratteri.")]
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
