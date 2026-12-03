using System.Collections.Generic;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories;

namespace GestionImmobiliereGroup3.Services.Implementations
{
    // Applique les règles métier liées aux biens.
    public class BienServiceImpl : IBienService
    {
        private IBienRepository _bienRepository;
        private IProprietaireRepository _proprietaireRepository;
        private IContratRepository _contratRepository;

        public BienServiceImpl(IBienRepository bienRepository,
            IProprietaireRepository proprietaireRepository,
            IContratRepository contratRepository)
        {
            _bienRepository = bienRepository;
            _proprietaireRepository = proprietaireRepository;
            _contratRepository = contratRepository;
        }

        // Vérifie les informations communes à une maison et à un appartement.
        private void ValiderInformationsBien(string adresse, decimal loyer)
        {
            if (string.IsNullOrWhiteSpace(adresse))
            {
                throw new ValidationException("L'adresse du bien est obligatoire.");
            }

            if (loyer <= 0)
            {
                throw new ValidationException("Le loyer doit être supérieur à zéro.");
            }
        }

        // Retourne le propriétaire ou signale qu'il n'existe pas.
        private Proprietaire VerifierProprietaire(int proprietaireId)
        {
            Proprietaire? proprietaire = _proprietaireRepository.TrouverParId(proprietaireId);

            if (proprietaire == null)
            {
                throw new NotFoundException("Le propriétaire demandé n'existe pas.");
            }

            return proprietaire;
        }

        // Refuse la suppression d'un bien qui apparaît dans un contrat.
        private void VerifierSuppressionAutorisee(int bienId)
        {
            List<ContratLocation> contrats = _contratRepository.TrouverParBien(bienId);

            if (contrats.Count > 0)
            {
                throw new BusinessRuleException("Ce bien ne peut pas être supprimé, car un contrat le référence.");
            }
        }

        // Crée une maison après avoir vérifié son adresse, son loyer et son propriétaire.
        public Maison AjouterMaison(string adresse, string description, decimal loyer,
            int proprietaireId, int nombreEtages, bool avecJardin)
        {
            ValiderInformationsBien(adresse, loyer);
            Proprietaire proprietaire = VerifierProprietaire(proprietaireId);

            int id = _bienRepository.GenererId();
            Maison maison = new Maison(id, adresse, description, loyer,
                proprietaire, nombreEtages, avecJardin);

            _bienRepository.Ajouter(maison);
            return maison;
        }

        // Crée un appartement après avoir vérifié son adresse, son loyer et son propriétaire.
        public Appartement AjouterAppartement(string adresse, string description, decimal loyer,
            int proprietaireId, int etage, bool avecAscenseur)
        {
            ValiderInformationsBien(adresse, loyer);
            Proprietaire proprietaire = VerifierProprietaire(proprietaireId);

            int id = _bienRepository.GenererId();
            Appartement appartement = new Appartement(id, adresse, description, loyer,
                proprietaire, etage, avecAscenseur);

            _bienRepository.Ajouter(appartement);
            return appartement;
        }

        // Retourne le bien demandé ou signale qu'il n'existe pas.
        public BienImmobilier ConsulterBien(int id)
        {
            BienImmobilier? bien = _bienRepository.TrouverParId(id);

            if (bien == null)
            {
                throw new NotFoundException("Le bien demandé n'existe pas.");
            }

            return bien;
        }

        // Retourne tous les biens enregistrés.
        public List<BienImmobilier> ListerBiens()
        {
            return _bienRepository.TrouverTous();
        }

        // Retourne les biens qui correspondent aux critères renseignés.
        public List<BienImmobilier> RechercherBiens(string? type = null,
            string? adresse = null, StatutBien? statut = null)
        {
            return _bienRepository.Rechercher(type, adresse, statut);
        }

        // Modifie une maison sans changer son identifiant, son propriétaire ni son statut.
        public Maison ModifierMaison(int id, string adresse, string description,
            decimal loyer, int nombreEtages, bool avecJardin)
        {
            ValiderInformationsBien(adresse, loyer);
            BienImmobilier bien = ConsulterBien(id);

            if (bien.GetType() != typeof(Maison))
            {
                throw new BusinessRuleException("Le bien demandé n'est pas une maison.");
            }

            Maison maison = (Maison)bien;
            maison.ModifierInformations(adresse, description, loyer);
            maison.ModifierCaracteristiques(nombreEtages, avecJardin);
            _bienRepository.Modifier(maison);

            return maison;
        }

        // Modifie un appartement sans changer son identifiant, son propriétaire ni son statut.
        public Appartement ModifierAppartement(int id, string adresse, string description,
            decimal loyer, int etage, bool avecAscenseur)
        {
            ValiderInformationsBien(adresse, loyer);
            BienImmobilier bien = ConsulterBien(id);

            if (bien.GetType() != typeof(Appartement))
            {
                throw new BusinessRuleException("Le bien demandé n'est pas un appartement.");
            }

            Appartement appartement = (Appartement)bien;
            appartement.ModifierInformations(adresse, description, loyer);
            appartement.ModifierCaracteristiques(etage, avecAscenseur);
            _bienRepository.Modifier(appartement);

            return appartement;
        }

        // Supprime le bien s'il n'est lié à aucun contrat.
        public void SupprimerBien(int id)
        {
            ConsulterBien(id);
            VerifierSuppressionAutorisee(id);
            _bienRepository.Supprimer(id);
        }

        // Indique si le bien demandé est disponible.
        public bool EstDisponible(int id)
        {
            BienImmobilier bien = ConsulterBien(id);
            return bien.EstDisponible();
        }
    }
}
