namespace GestionImmobiliereGroup3.Api.Models.Requests
{
    public class BienRequest
    {
        public string Type { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Loyer { get; set; }
        public int ProprietaireId { get; set; }
        public int? NombreEtages { get; set; }
        public bool? AvecJardin { get; set; }
        public int? Etage { get; set; }
        public bool? AvecAscenseur { get; set; }
    }
}
