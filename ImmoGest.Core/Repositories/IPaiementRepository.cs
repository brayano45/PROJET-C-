using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories
{
    // Regroupe les opérations qui permettent de stocker et retrouver les paiements.
    public interface IPaiementRepository
    {
        // Fournit le prochain identifiant à attribuer à un paiement.
        int GenererId();

        // Enregistre un nouveau paiement.
        void Ajouter(Paiement paiement);

        // Retrouve un paiement par son identifiant, ou retourne null s'il n'existe pas.
        Paiement? TrouverParId(int id);

        // Retourne tous les paiements de la liste.
        List<Paiement> TrouverTous();

        // Retourne les paiements enregistrés pour le contrat indiqué.
        List<Paiement> TrouverParContrat(int contratId);

        // Indique si un paiement portant cet identifiant est enregistré.
        bool Existe(int id);
    }
}
