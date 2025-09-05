using System.ComponentModel.DataAnnotations;

namespace ITWalksApi.Modelli.DTO
{
    public class RichiestaRegistrazioneDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Username { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        public string[] Ruoli { get; set; }
    }
}
