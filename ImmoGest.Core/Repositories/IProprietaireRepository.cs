using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories
{
    // Regroupe les opérations qui permettent de stocker et retrouver les propriétaires.
    public interface IProprietaireRepository
    {
        // Fournit le prochain identifiant à attribuer à un propriétaire.
        int GenererId();

        // Enregistre un nouveau propriétaire.
        void Ajouter(Proprietaire proprietaire);

        // Retrouve un propriétaire par son identifiant, ou retourne null s'il n'existe pas.
        Proprietaire? TrouverParId(int id);

        // Retourne tous les propriétaires de la liste.
        List<Proprietaire> TrouverTous();

        // Retourne les propriétaires dont le nom correspond au texte recherché.
        List<Proprietaire> RechercherParNom(string nom);

        // Indique si un propriétaire portant cet identifiant est enregistré.
        bool Existe(int id);

        // Remplace les informations du propriétaire déjà enregistré par celles de l'objet fourni.
        void Modifier(Proprietaire proprietaire);

        // Retire le propriétaire de la collection à partir de son identifiant.
        void Supprimer(int id);
    }
}
