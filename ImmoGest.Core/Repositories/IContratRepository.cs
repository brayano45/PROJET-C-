using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories
{
    // Regroupe les opérations qui permettent de stocker et retrouver les contrats.
    public interface IContratRepository
    {
        // Fournit le prochain identifiant à attribuer à un contrat.
        int GenererId();

        // Enregistre un nouveau contrat.
        void Ajouter(ContratLocation contrat);

        // Retrouve un contrat par son identifiant, ou retourne null s'il n'existe pas.
        ContratLocation? TrouverParId(int id);

        // Retourne tous les contrats de la liste.
        List<ContratLocation> TrouverTous();

        // Retourne les contrats liés au bien indiqué.
        List<ContratLocation> TrouverParBien(int bienId);

        // Retourne les contrats signés par le locataire indiqué.
        List<ContratLocation> TrouverParLocataire(int locataireId);

        // Indique si un contrat portant cet identifiant est enregistré.
        bool Existe(int id);

        // Indique si le bien indiqué possède déjà un contrat actif.
        bool ExisteContratActifPourBien(int bienId);

        // Met à jour un contrat déjà enregistré, notamment son statut.
        void Modifier(ContratLocation contrat);
    }
}
