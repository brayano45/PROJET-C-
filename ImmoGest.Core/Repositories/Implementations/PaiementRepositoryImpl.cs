using GestionImmobiliereGroup3.Repositories;
using System.Collections.Generic;
using System.Linq;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories.Implementations
{
    // Garde les paiements en mémoire pendant l'exécution de l'application.
    public class PaiementRepositoryImpl : IPaiementRepository
    {
        private List<Paiement> _paiements;
        private int _dernierId;

        public PaiementRepositoryImpl(IContratRepository contratRepository)
        {
            _paiements = new List<Paiement>();
            _dernierId = 0;

            // Un premier paiement pour chacun des quatre contrats de départ.
            foreach (ContratLocation contrat in contratRepository.TrouverTous())
            {
                Ajouter(new Paiement(GenererId(), contrat, contrat.Loyer, contrat.DateDebut));
            }
        }

        // Incrémente le compteur et retourne le nouvel identifiant.
        public int GenererId()
        {
            _dernierId++;
            return _dernierId;
        }

        // Ajoute le paiement à la collection conservée par ce repository.
        public void Ajouter(Paiement paiement)
        {
            _paiements.Add(paiement);
        }

        // Retourne le paiement correspondant à l'identifiant, ou null s'il est absent.
        public Paiement? TrouverParId(int id)
        {
            return _paiements.FirstOrDefault(paiement => paiement.Id == id);
        }

        // Retourne tous les paiements de la liste.
        public List<Paiement> TrouverTous()
        {
            return _paiements;
        }

        // Retourne les paiements liés au contrat indiqué.
        public List<Paiement> TrouverParContrat(int contratId)
        {
            List<Paiement> resultats = new List<Paiement>();

            foreach (Paiement paiement in _paiements)
            {
                if (paiement.Contrat.Id == contratId)
                {
                    resultats.Add(paiement);
                }
            }

            return resultats;
        }

        // Vérifie si la collection contient un paiement avec cet identifiant.
        public bool Existe(int id)
        {
            return _paiements.Any(paiement => paiement.Id == id);
        }
    }
}
