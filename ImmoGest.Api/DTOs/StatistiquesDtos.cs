namespace GestionImmobiliereGroup3.Api.DTOs
{
    // Chiffres principaux de l'activité de l'agence.
    public class StatistiquesResponseDto
    {
        public int NombreTotalBiens { get; set; }
        public int NombreBiensDisponibles { get; set; }
        public int NombreBiensOccupes { get; set; }
        public int NombreProprietaires { get; set; }
        public int NombreLocataires { get; set; }
        public decimal MontantTotalPaiements { get; set; }
    }

    // Message retourné lorsqu'une requête échoue.
    public class ErreurResponseDto
    {
        public int Status { get; set; }
        public string Message { get; set; } = "";
    }
}
