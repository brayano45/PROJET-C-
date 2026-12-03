using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories;

namespace GestionImmobiliereGroup3.Services.Implementations
{
    // Applique les règles métier liées aux locataires.
    public class LocataireServiceImpl : ILocataireService
    {
        private ILocataireRepository _locataireRepository;
        private IContratRepository _contratRepository;

        public LocataireServiceImpl(ILocataireRepository locataireRepository,
            IContratRepository contratRepository)
        {
            _locataireRepository = locataireRepository;
            _contratRepository = contratRepository;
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

        // Refuse la suppression si un contrat référence ce locataire.
        private void VerifierSuppressionAutorisee(int id)
        {
            List<ContratLocation> contrats = _contratRepository.TrouverParLocataire(id);

            if (contrats.Count > 0)
            {
                throw new BusinessRuleException("Ce locataire ne peut pas être supprimé, car un contrat le référence.");
            }
        }

        // Crée et enregistre un locataire après vérification de ses coordonnées.
        public Locataire AjouterLocataire(string nom, string prenom, string telephone, string email)
        {
            ValiderCoordonnees(nom, prenom, telephone, email);

            int id = _locataireRepository.GenererId();
            Locataire locataire = new Locataire(id, nom, prenom, telephone, email);
            _locataireRepository.Ajouter(locataire);

            return locataire;
        }

        // Retourne le locataire demandé ou signale qu'il n'existe pas.
        public Locataire ConsulterLocataire(int id)
        {
            Locataire? locataire = _locataireRepository.TrouverParId(id);

            if (locataire == null)
            {
                throw new NotFoundException("Le locataire demandé n'existe pas.");
            }

            return locataire;
        }

        // Retourne tous les locataires enregistrés.
        public List<Locataire> ListerLocataires()
        {
            return _locataireRepository.TrouverTous();
        }

        // Recherche les locataires dont le nom contient le texte indiqué.
        public List<Locataire> RechercherLocataires(string nom)
        {
            return _locataireRepository.RechercherParNom(nom);
        }

        // Modifie les coordonnées d'un locataire existant.
        public Locataire ModifierLocataire(int id, string nom, string prenom,
            string telephone, string email)
        {
            ValiderCoordonnees(nom, prenom, telephone, email);
            Locataire locataire = ConsulterLocataire(id);
            locataire.ModifierCoordonnees(nom, prenom, telephone, email);
            _locataireRepository.Modifier(locataire);

            return locataire;
        }

        // Supprime le locataire s'il n'a aucun contrat associé.
        public void SupprimerLocataire(int id)
        {
            ConsulterLocataire(id);
            VerifierSuppressionAutorisee(id);
            _locataireRepository.Supprimer(id);
        }

        // Retourne les contrats du locataire après avoir vérifié qu'il existe.
        public List<ContratLocation> ConsulterContrats(int locataireId)
        {
            ConsulterLocataire(locataireId);
            return _contratRepository.TrouverParLocataire(locataireId);
        }
    }
}
