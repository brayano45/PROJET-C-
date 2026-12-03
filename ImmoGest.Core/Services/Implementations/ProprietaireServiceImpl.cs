using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories;

namespace GestionImmobiliereGroup3.Services.Implementations
{
    // Applique les règles métier liées aux propriétaires.
    public class ProprietaireServiceImpl : IProprietaireService
    {
        private IProprietaireRepository _proprietaireRepository;
        private IBienRepository _bienRepository;

        public ProprietaireServiceImpl(IProprietaireRepository proprietaireRepository,
            IBienRepository bienRepository)
        {
            _proprietaireRepository = proprietaireRepository;
            _bienRepository = bienRepository;
        }

        // Vérifie que les coordonnées obligatoires sont renseignées.
        // Le format du téléphone et de l'adresse courriel n'est pas contrôlé ici.
        private void ValiderCoordonnees(string nom, string prenom, string telephone, string email)
        {
            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(prenom) ||
                string.IsNullOrWhiteSpace(telephone) || string.IsNullOrWhiteSpace(email))
            {
                throw new ValidationException("Le nom, le prénom, le téléphone et le courriel sont obligatoires.");
            }
        }

        // Refuse la suppression si un bien utilise ce propriétaire.
        private void VerifierSuppressionAutorisee(int id)
        {
            List<BienImmobilier> biens = _bienRepository.TrouverParProprietaire(id);

            if (biens.Count > 0)
            {
                throw new BusinessRuleException("Ce propriétaire ne peut pas être supprimé, car un bien lui est associé.");
            }
        }

        // Crée et enregistre un propriétaire après vérification de ses coordonnées.
        public Proprietaire AjouterProprietaire(string nom, string prenom, string telephone, string email)
        {
            ValiderCoordonnees(nom, prenom, telephone, email);

            int id = _proprietaireRepository.GenererId();
            Proprietaire proprietaire = new Proprietaire(id, nom, prenom, telephone, email);
            _proprietaireRepository.Ajouter(proprietaire);

            return proprietaire;
        }

        // Retourne le propriétaire demandé ou signale qu'il n'existe pas.
        public Proprietaire ConsulterProprietaire(int id)
        {
            Proprietaire? proprietaire = _proprietaireRepository.TrouverParId(id);

            if (proprietaire == null)
            {
                throw new NotFoundException("Le propriétaire demandé n'existe pas.");
            }

            return proprietaire;
        }

        // Retourne tous les propriétaires enregistrés.
        public List<Proprietaire> ListerProprietaires()
        {
            return _proprietaireRepository.TrouverTous();
        }

        // Recherche les propriétaires dont le nom contient le texte indiqué.
        public List<Proprietaire> RechercherProprietaires(string nom)
        {
            return _proprietaireRepository.RechercherParNom(nom);
        }

        // Modifie les coordonnées d'un propriétaire existant.
        public Proprietaire ModifierProprietaire(int id, string nom, string prenom,
            string telephone, string email)
        {
            ValiderCoordonnees(nom, prenom, telephone, email);
            Proprietaire proprietaire = ConsulterProprietaire(id);
            proprietaire.ModifierCoordonnees(nom, prenom, telephone, email);
            _proprietaireRepository.Modifier(proprietaire);

            return proprietaire;
        }

        // Supprime le propriétaire s'il n'a aucun bien associé.
        public void SupprimerProprietaire(int id)
        {
            ConsulterProprietaire(id);
            VerifierSuppressionAutorisee(id);
            _proprietaireRepository.Supprimer(id);
        }

        // Retourne les biens du propriétaire après avoir vérifié qu'il existe.
        public List<BienImmobilier> ConsulterBiens(int proprietaireId)
        {
            ConsulterProprietaire(proprietaireId);
            return _bienRepository.TrouverParProprietaire(proprietaireId);
        }
    }
}
