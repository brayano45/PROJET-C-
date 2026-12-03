namespace GestionImmobiliereGroup3.Models
{
    // Une personne qui possède un ou plusieurs biens gérés par l'agence.
    public class Proprietaire
    {
        // Identifiant attribué au propriétaire lors de sa création.
        public int Id { get; }

        // Nom de famille du propriétaire.
        public string Nom { get; private set; }

        // Prénom du propriétaire.
        public string Prenom { get; private set; }

        // Numéro de téléphone de contact.
        public string Telephone { get; private set; }

        // Adresse électronique de contact.
        public string Email { get; private set; }

        // Crée la fiche du propriétaire. Les contrôles de saisie relèvent du service.
        public Proprietaire(int id, string nom, string prenom, string telephone, string email)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            Telephone = telephone;
            Email = email;
        }

        // Met à jour les coordonnées conservées dans la fiche du propriétaire.
        public void ModifierCoordonnees(string nom, string prenom, string telephone, string email)
        {
            Nom = nom;
            Prenom = prenom;
            Telephone = telephone;
            Email = email;
        }
    }
}
