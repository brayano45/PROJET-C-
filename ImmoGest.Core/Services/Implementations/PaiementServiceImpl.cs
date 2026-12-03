using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories;

namespace GestionImmobiliereGroup3.Services.Implementations
{
    // Applique les règles métier liées aux paiements.
    public class PaiementServiceImpl : IPaiementService
    {
        private IPaiementRepository _paiementRepository;
        private IContratRepository _contratRepository;

        public PaiementServiceImpl(IPaiementRepository paiementRepository,
            IContratRepository contratRepository)
        {
            _paiementRepository = paiementRepository;
            _contratRepository = contratRepository;
        }

        // Retourne le contrat demandé ou signale qu'il n'existe pas.
        private ContratLocation VerifierContrat(int contratId)
        {
            ContratLocation? contrat = _contratRepository.TrouverParId(contratId);

            if (contrat == null)
            {
                throw new NotFoundException("Le contrat demandé n'existe pas.");
            }

            return contrat;
        }

        // Refuse l'enregistrement d'un paiement sur un contrat terminé ou résilié.
        private void VerifierContratActif(ContratLocation contrat)
        {
            if (!contrat.EstActif())
            {
                throw new BusinessRuleException("Un paiement ne peut être ajouté qu'à un contrat actif.");
            }
        }

        // Vérifie que le montant du paiement est supérieur à zéro.
        private void ValiderMontant(decimal montant)
        {
            if (montant <= 0)
            {
                throw new ValidationException("Le montant du paiement doit être supérieur à zéro.");
            }
        }

        // Enregistre un paiement si le contrat existe et est actif et si le montant est valide.
        public Paiement EnregistrerPaiement(int contratId, decimal montant,
            System.DateTime datePaiement)
        {
            ContratLocation contrat = VerifierContrat(contratId);
            ValiderMontant(montant);
            VerifierContratActif(contrat);

            int id = _paiementRepository.GenererId();
            Paiement paiement = new Paiement(id, contrat, montant, datePaiement);
            _paiementRepository.Ajouter(paiement);

            return paiement;
        }

        // Retourne le paiement demandé ou signale qu'il n'existe pas.
        public Paiement ConsulterPaiement(int id)
        {
            Paiement? paiement = _paiementRepository.TrouverParId(id);

            if (paiement == null)
            {
                throw new NotFoundException("Le paiement demandé n'existe pas.");
            }

            return paiement;
        }

        // Retourne tous les paiements enregistrés.
        public List<Paiement> ListerPaiements()
        {
            return _paiementRepository.TrouverTous();
        }

        // Retourne les paiements associés au contrat indiqué.
        public List<Paiement> ConsulterPaiementsContrat(int contratId)
        {
            VerifierContrat(contratId);
            return _paiementRepository.TrouverParContrat(contratId);
        }

        // Additionne les paiements associés à un contrat.
        public decimal CalculerTotalContrat(int contratId)
        {
            List<Paiement> paiements = ConsulterPaiementsContrat(contratId);
            decimal total = 0;

            foreach (Paiement paiement in paiements)
            {
                total = total + paiement.Montant;
            }

            return total;
        }

        // Additionne tous les paiements enregistrés.
        public decimal CalculerTotalPaiements()
        {
            List<Paiement> paiements = _paiementRepository.TrouverTous();
            decimal total = 0;

            foreach (Paiement paiement in paiements)
            {
                total = total + paiement.Montant;
            }

            return total;
        }
    }
}
