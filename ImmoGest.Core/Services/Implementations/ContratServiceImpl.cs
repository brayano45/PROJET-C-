using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories;

namespace GestionImmobiliereGroup3.Services.Implementations
{
    // Applique les règles métier liées aux contrats de location.
    public class ContratServiceImpl : IContratService
    {
        private IContratRepository _contratRepository;
        private IBienRepository _bienRepository;
        private ILocataireRepository _locataireRepository;

        public ContratServiceImpl(IContratRepository contratRepository,
            IBienRepository bienRepository, ILocataireRepository locataireRepository)
        {
            _contratRepository = contratRepository;
            _bienRepository = bienRepository;
            _locataireRepository = locataireRepository;
        }

        // Vérifie que la date de fin vient après la date de début.
        private void ValiderDates(DateTime dateDebut, DateTime dateFin)
        {
            if (dateFin <= dateDebut)
            {
                throw new ValidationException("La date de fin doit être après la date de début.");
            }
        }

        // Vérifie que le loyer est supérieur à zéro.
        private void ValiderLoyer(decimal loyer)
        {
            if (loyer <= 0)
            {
                throw new ValidationException("Le loyer doit être supérieur à zéro.");
            }
        }

        // Retourne le bien disponible ou signale qu'il ne peut pas être loué.
        private BienImmobilier VerifierDisponibiliteBien(int bienId)
        {
            BienImmobilier? bien = _bienRepository.TrouverParId(bienId);

            if (bien == null)
            {
                throw new NotFoundException("Le bien demandé n'existe pas.");
            }

            if (!bien.EstDisponible() || _contratRepository.ExisteContratActifPourBien(bienId))
            {
                throw new BusinessRuleException("Ce bien possède déjà un contrat actif.");
            }

            return bien;
        }

        // Vérifie que le locataire existe et le retourne.
        private Locataire VerifierLocataire(int locataireId)
        {
            Locataire? locataire = _locataireRepository.TrouverParId(locataireId);

            if (locataire == null)
            {
                throw new NotFoundException("Le locataire demandé n'existe pas.");
            }

            return locataire;
        }

        // Vérifie que le contrat est encore actif.
        private void VerifierContratActif(ContratLocation contrat)
        {
            if (!contrat.EstActif())
            {
                throw new BusinessRuleException("Le contrat n'est pas actif.");
            }
        }

        // Rend disponible le bien associé au contrat.
        private void LibererBien(int bienId)
        {
            BienImmobilier? bien = _bienRepository.TrouverParId(bienId);

            if (bien == null)
            {
                throw new NotFoundException("Le bien associé au contrat n'existe pas.");
            }

            bien.MarquerDisponible();
            _bienRepository.Modifier(bien);
        }

        // Crée un contrat si le bien, le locataire, les dates et le loyer sont valides.
        public ContratLocation CreerContrat(int bienId, int locataireId,
            DateTime dateDebut, DateTime dateFin, decimal loyer)
        {
            ValiderDates(dateDebut, dateFin);
            ValiderLoyer(loyer);
            BienImmobilier bien = VerifierDisponibiliteBien(bienId);
            Locataire locataire = VerifierLocataire(locataireId);

            int id = _contratRepository.GenererId();
            ContratLocation contrat = new ContratLocation(id, bien, locataire,
                dateDebut, dateFin, loyer);

            bien.MarquerOccupe();
            _bienRepository.Modifier(bien);
            _contratRepository.Ajouter(contrat);

            return contrat;
        }

        // Retourne le contrat demandé ou signale qu'il n'existe pas.
        public ContratLocation ConsulterContrat(int id)
        {
            ContratLocation? contrat = _contratRepository.TrouverParId(id);

            if (contrat == null)
            {
                throw new NotFoundException("Le contrat demandé n'existe pas.");
            }

            return contrat;
        }

        // Retourne tous les contrats enregistrés.
        public List<ContratLocation> ListerContrats()
        {
            return _contratRepository.TrouverTous();
        }

        // Résilie le contrat et rend le bien associé disponible.
        public ContratLocation ResilierContrat(int id)
        {
            ContratLocation contrat = ConsulterContrat(id);
            VerifierContratActif(contrat);

            contrat.Resilier();
            _contratRepository.Modifier(contrat);
            LibererBien(contrat.Bien.Id);

            return contrat;
        }

        // Termine le contrat et rend le bien associé disponible.
        public ContratLocation CloturerContrat(int id)
        {
            ContratLocation contrat = ConsulterContrat(id);
            VerifierContratActif(contrat);

            contrat.Terminer();
            _contratRepository.Modifier(contrat);
            LibererBien(contrat.Bien.Id);

            return contrat;
        }
    }
}
