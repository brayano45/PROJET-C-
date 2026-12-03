using System.Collections.Generic;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories
{
    // Regroupe les opérations qui permettent de stocker et retrouver les biens.
    public interface IBienRepository
    {
        // Fournit le prochain identifiant à attribuer à un bien.
        int GenererId();

        // Enregistre un nouveau bien.
        void Ajouter(BienImmobilier bien);

        // Retrouve un bien par son identifiant, ou retourne null s'il n'existe pas.
        BienImmobilier? TrouverParId(int id);

        // Retourne tous les biens de la liste.
        List<BienImmobilier> TrouverTous();

        // Filtre les biens selon les critères renseignés. Les critères peuvent être combinés.
        // type correspond à "Maison" ou "Appartement"; null signifie qu'on ne filtre pas par type.
        // adresse recherche une partie de l'adresse; null signifie qu'on ne filtre pas par adresse.
        // statut permet de choisir les biens disponibles ou occupés; null inclut tous les statuts.
        List<BienImmobilier> Rechercher(
            string? type = null,
            string? adresse = null,
            StatutBien? statut = null
        );

        // Retourne les biens appartenant au propriétaire indiqué.
        List<BienImmobilier> TrouverParProprietaire(int proprietaireId);

        // Indique si un bien portant cet identifiant est enregistré.
        bool Existe(int id);

        // Remplace les informations du bien déjà enregistré par celles de l'objet fourni.
        void Modifier(BienImmobilier bien);

        // Retire le bien de la collection à partir de son identifiant.
        void Supprimer(int id);

        // Passe le bien indiqué au statut occupé.
        void MarquerOccupe(int id);

        // Passe le bien indiqué au statut disponible.
        void MarquerDisponible(int id);
    }
}
