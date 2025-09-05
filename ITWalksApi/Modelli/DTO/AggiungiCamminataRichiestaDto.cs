using System.ComponentModel.DataAnnotations;

namespace ITWalksApi.Modelli.DTO
{
    public class AggiungiCamminataRichiestaDto
    {
        [Required]
        [MaxLength(100, ErrorMessage = "Il nome deve avere un massimo di 100 caratteri.")]
        public string Name { get; set; }
        [Required]
        [MaxLength(1000, ErrorMessage = "La descrizione deve avere un massimo di 1000 caratteri.")]
        public string Description { get; set; }
        [Required]
        [Range(0, 10000, ErrorMessage = "La lunghezza deve essere compresa tra 0 e 10000 km.")]
        public double LungInKm { get; set; }
        public string? WalkImageUrl { get; set; }
        [Required]
        public Guid DifficoltaId { get; set; }
        [Required]
        public Guid RegioneId { get; set; }
    }
}
