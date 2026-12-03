using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Services
{
    // Décrit les opérations de gestion des propriétaires.
    public interface IProprietaireService
    {
        // Crée et enregistre un propriétaire.
        Proprietaire AjouterProprietaire(string nom, string prenom, string telephone, string email);

        // Retourne le propriétaire demandé ou signale qu'il n'existe pas.
        Proprietaire ConsulterProprietaire(int id);

        // Retourne tous les propriétaires enregistrés.
        List<Proprietaire> ListerProprietaires();

        // Recherche les propriétaires dont le nom contient le texte indiqué.
        List<Proprietaire> RechercherProprietaires(string nom);

        // Modifie les coordonnées d'un propriétaire déjà enregistré.
        Proprietaire ModifierProprietaire(int id, string nom, string prenom,
            string telephone, string email);

        // Supprime un propriétaire qui ne possède aucun bien enregistré.
        void SupprimerProprietaire(int id);

        // Retourne les biens associés au propriétaire demandé.
        List<BienImmobilier> ConsulterBiens(int proprietaireId);
    }
}
