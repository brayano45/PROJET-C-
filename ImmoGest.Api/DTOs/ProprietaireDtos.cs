namespace GestionImmobiliereGroup3.Api.DTOs
{
    // Données reçues pour créer un propriétaire.
    public class CreerProprietaireDto
    {
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // Données reçues pour modifier un propriétaire.
    public class ModifierProprietaireDto
    {
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // Informations renvoyées pour un propriétaire.
    public class ProprietaireResponseDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
