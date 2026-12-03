using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Services
{
    // Décrit les opérations de gestion des locataires.
    public interface ILocataireService
    {
        // Crée et enregistre un locataire.
        Locataire AjouterLocataire(string nom, string prenom, string telephone, string email);

        // Retourne le locataire demandé ou signale qu'il n'existe pas.
        Locataire ConsulterLocataire(int id);

        // Retourne tous les locataires enregistrés.
        List<Locataire> ListerLocataires();

        // Recherche les locataires dont le nom contient le texte indiqué.
        List<Locataire> RechercherLocataires(string nom);

        // Modifie les coordonnées d'un locataire déjà enregistré.
        Locataire ModifierLocataire(int id, string nom, string prenom,
            string telephone, string email);

        // Supprime un locataire qui n'est lié à aucun contrat.
        void SupprimerLocataire(int id);

        // Retourne les contrats signés par le locataire demandé.
        List<ContratLocation> ConsulterContrats(int locataireId);
    }
}
