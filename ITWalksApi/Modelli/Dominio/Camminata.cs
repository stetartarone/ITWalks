namespace ITWalksApi.Modelli.Dominio
{
    public class Camminata
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public double LungInKm { get; set; }
        public string? WalkImageUrl { get; set; }
        public Guid DifficoltaId { get; set; }
        public Guid RegioneId { get; set; }

        //Proprietà di navigazione
        public Difficolta Difficolta { get; set; }
        public Regione Regione { get; set; }
    }
}
