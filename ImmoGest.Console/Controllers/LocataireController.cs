using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Transmet les demandes de la console au service des locataires.
    public class LocataireController
    {
        private ILocataireService _service;
        public LocataireController(ILocataireService service) { _service = service; }
        // Demande au service de créer un locataire.
        public Locataire AjouterLocataire(string nom, string prenom, string telephone, string email)
        { return _service.AjouterLocataire(nom, prenom, telephone, email); }
        // Retourne un locataire précis.
        public Locataire ConsulterLocataire(int id) { return _service.ConsulterLocataire(id); }
        // Retourne tous les locataires.
        public List<Locataire> ListerLocataires() { return _service.ListerLocataires(); }
        // Recherche les locataires par nom.
        public List<Locataire> RechercherLocataires(string nom) { return _service.RechercherLocataires(nom); }
        // Demande au service de modifier un locataire.
        public Locataire ModifierLocataire(int id, string nom, string prenom, string telephone, string email)
        { return _service.ModifierLocataire(id, nom, prenom, telephone, email); }
        // Demande au service de supprimer un locataire.
        public void SupprimerLocataire(int id) { _service.SupprimerLocataire(id); }
        // Retourne les contrats d’un locataire.
        public List<ContratLocation> ConsulterContrats(int id) { return _service.ConsulterContrats(id); }
    }
}
