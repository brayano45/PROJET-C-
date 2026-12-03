using System.Collections.Generic;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Services
{
    // Décrit les opérations de gestion des biens et leurs règles métier.
    public interface IBienService
    {
        // Crée une maison après vérification du propriétaire et des informations saisies.
        Maison AjouterMaison(string adresse, string description, decimal loyer,
            int proprietaireId, int nombreEtages, bool avecJardin);

        // Crée un appartement après vérification du propriétaire et des informations saisies.
        Appartement AjouterAppartement(string adresse, string description, decimal loyer,
            int proprietaireId, int etage, bool avecAscenseur);

        // Retourne le bien demandé ou signale qu'il n'existe pas.
        BienImmobilier ConsulterBien(int id);

        // Retourne tous les biens enregistrés.
        List<BienImmobilier> ListerBiens();

        // Recherche les biens selon le type, une partie de l'adresse ou le statut.
        List<BienImmobilier> RechercherBiens(string? type = null,
            string? adresse = null, StatutBien? statut = null);

        // Modifie une maison déjà enregistrée.
        Maison ModifierMaison(int id, string adresse, string description,
            decimal loyer, int nombreEtages, bool avecJardin);

        // Modifie un appartement déjà enregistré.
        Appartement ModifierAppartement(int id, string adresse, string description,
            decimal loyer, int etage, bool avecAscenseur);

        // Supprime un bien s'il n'est référencé par aucun contrat.
        void SupprimerBien(int id);

        // Indique si le bien demandé est disponible.
        bool EstDisponible(int id);
    }
}
