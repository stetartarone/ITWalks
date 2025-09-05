namespace ITWalksApi.Modelli.DTO
{
    public class CamminataDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double LungInKm { get; set; }
        public string? WalkImageUrl { get; set; }
        public Guid DifficoltaId { get; set; }
        public Guid RegioneId { get; set; }
        public RegioniDTO Regioni { get; set; }
        public DifficoltaDto Difficolta { get; set; }
    }
}
