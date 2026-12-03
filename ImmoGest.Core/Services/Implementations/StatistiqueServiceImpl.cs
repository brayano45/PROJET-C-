using System.Collections.Generic;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories;

namespace GestionImmobiliereGroup3.Services.Implementations
{
    // Calcule les statistiques à partir des listes enregistrées dans les repositories.
    public class StatistiqueServiceImpl : IStatistiqueService
    {
        private IBienRepository _bienRepository;
        private IProprietaireRepository _proprietaireRepository;
        private ILocataireRepository _locataireRepository;
        private IPaiementRepository _paiementRepository;

        public StatistiqueServiceImpl(IBienRepository bienRepository,
            IProprietaireRepository proprietaireRepository,
            ILocataireRepository locataireRepository,
            IPaiementRepository paiementRepository)
        {
            _bienRepository = bienRepository;
            _proprietaireRepository = proprietaireRepository;
            _locataireRepository = locataireRepository;
            _paiementRepository = paiementRepository;
        }

        // Compte les biens selon leur statut et additionne les paiements.
        public Statistiques ConsulterStatistiques()
        {
            List<BienImmobilier> biens = _bienRepository.TrouverTous();
            List<Proprietaire> proprietaires = _proprietaireRepository.TrouverTous();
            List<Locataire> locataires = _locataireRepository.TrouverTous();
            List<Paiement> paiements = _paiementRepository.TrouverTous();

            int nombreDisponibles = 0;
            int nombreOccupes = 0;
            decimal montantTotalPaiements = 0;

            foreach (BienImmobilier bien in biens)
            {
                if (bien.Statut == StatutBien.Disponible)
                {
                    nombreDisponibles++;
                }
                else if (bien.Statut == StatutBien.Occupe)
                {
                    nombreOccupes++;
                }
            }

            foreach (Paiement paiement in paiements)
            {
                montantTotalPaiements = montantTotalPaiements + paiement.Montant;
            }

            return new Statistiques(
                biens.Count,
                nombreDisponibles,
                nombreOccupes,
                proprietaires.Count,
                locataires.Count,
                montantTotalPaiements);
        }
    }
}
