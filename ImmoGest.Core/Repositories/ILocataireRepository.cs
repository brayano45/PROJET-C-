using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories
{
    // Regroupe les opérations qui permettent de stocker et retrouver les locataires.
    public interface ILocataireRepository
    {
        // Fournit le prochain identifiant à attribuer à un locataire.
        int GenererId();

        // Enregistre un nouveau locataire.
        void Ajouter(Locataire locataire);

        // Retrouve un locataire par son identifiant, ou retourne null s'il n'existe pas.
        Locataire? TrouverParId(int id);

        // Retourne tous les locataires de la liste.
        List<Locataire> TrouverTous();

        // Retourne les locataires dont le nom correspond au texte recherché.
        List<Locataire> RechercherParNom(string nom);

        // Indique si un locataire portant cet identifiant est enregistré.
        bool Existe(int id);

        // Remplace les informations du locataire déjà enregistré par celles de l'objet fourni.
        void Modifier(Locataire locataire);

        // Retire le locataire de la collection à partir de son identifiant.
        void Supprimer(int id);
    }
}
