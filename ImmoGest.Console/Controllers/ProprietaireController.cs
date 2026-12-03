using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Transmet les demandes de la console au service des propriétaires.
    public class ProprietaireController
    {
        private IProprietaireService _service;
        public ProprietaireController(IProprietaireService service) { _service = service; }
        // Demande au service de créer un propriétaire.
        public Proprietaire AjouterProprietaire(string nom, string prenom, string telephone, string email)
        { return _service.AjouterProprietaire(nom, prenom, telephone, email); }
        // Retourne un propriétaire précis.
        public Proprietaire ConsulterProprietaire(int id) { return _service.ConsulterProprietaire(id); }
        // Retourne tous les propriétaires.
        public List<Proprietaire> ListerProprietaires() { return _service.ListerProprietaires(); }
        // Recherche les propriétaires par nom.
        public List<Proprietaire> RechercherProprietaires(string nom)
        { return _service.RechercherProprietaires(nom); }
        // Demande au service de modifier un propriétaire.
        public Proprietaire ModifierProprietaire(int id, string nom, string prenom, string telephone, string email)
        { return _service.ModifierProprietaire(id, nom, prenom, telephone, email); }
        // Demande au service de supprimer un propriétaire.
        public void SupprimerProprietaire(int id) { _service.SupprimerProprietaire(id); }
        // Retourne les biens d’un propriétaire.
        public List<BienImmobilier> ConsulterBiens(int id) { return _service.ConsulterBiens(id); }
    }
}
