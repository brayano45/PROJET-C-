namespace GestionImmobiliereGroup3.Models
{
    // Une personne qui loue ou souhaite louer un bien géré par l'agence.
    public class Locataire
    {
        // Identifiant attribué au locataire lors de sa création.
        public int Id { get; }

        // Nom de famille du locataire.
        public string Nom { get; private set; }

        // Prénom du locataire.
        public string Prenom { get; private set; }

        // Numéro de téléphone de contact.
        public string Telephone { get; private set; }

        // Adresse électronique de contact.
        public string Email { get; private set; }

        // Crée la fiche du locataire. Les contrôles de saisie relèvent du service.
        public Locataire(int id, string nom, string prenom, string telephone, string email)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Telephone = telephone;
            Email = email;
        }

        // Met à jour les coordonnées conservées dans la fiche du locataire.
        public void ModifierCoordonnees(string nom, string prenom, string telephone, string email)
        {
            Nom = nom;
            Prenom = prenom;
            Telephone = telephone;
            Email = email;
        }
    }
}
