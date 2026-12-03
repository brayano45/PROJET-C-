namespace GestionImmobiliereGroup3.Api.DTOs
{
    // Données reçues pour créer un locataire.
    public class CreerLocataireDto
    {
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // Données reçues pour modifier un locataire.
    public class ModifierLocataireDto
    {
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // Informations renvoyées pour un locataire.
    public class LocataireResponseDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
