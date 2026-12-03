using GestionImmobiliereGroup3.Enums;

namespace GestionImmobiliereGroup3.Api.DTOs
{
    // Données reçues pour créer un bien.
    public class CreerBienDto
    {
        public string Type { get; set; } = "";
        public string Adresse { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Loyer { get; set; }
        public int ProprietaireId { get; set; }
        public int? NombreEtages { get; set; }
        public bool? AvecJardin { get; set; }
        public int? Etage { get; set; }
        public bool? AvecAscenseur { get; set; }
    }

    // Données reçues pour modifier un bien.
    public class ModifierBienDto
    {
        public string Adresse { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Loyer { get; set; }
        public int? NombreEtages { get; set; }
        public bool? AvecJardin { get; set; }
        public int? Etage { get; set; }
        public bool? AvecAscenseur { get; set; }
    }

    // Informations renvoyées pour un bien.
    public class BienResponseDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = "";
        public string Adresse { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Loyer { get; set; }
        public StatutBien Statut { get; set; }
        public int ProprietaireId { get; set; }
        public int? NombreEtages { get; set; }
        public bool? AvecJardin { get; set; }
        public int? Etage { get; set; }
        public bool? AvecAscenseur { get; set; }
    }
}
