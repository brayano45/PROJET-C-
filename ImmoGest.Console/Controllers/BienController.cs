using System.Collections.Generic;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Transmet les demandes de la console au service des biens.
    public class BienController
    {
        private IBienService _service;

        public BienController(IBienService service)
        {
            _service = service;
        }

        // Demande au service de créer une maison.
        public Maison AjouterMaison(string adresse, string description, decimal loyer,
            int proprietaireId, int nombreEtages, bool avecJardin)
        {
            return _service.AjouterMaison(adresse, description, loyer,
                proprietaireId, nombreEtages, avecJardin);
        }

        // Demande au service de créer un appartement.
        public Appartement AjouterAppartement(string adresse, string description, decimal loyer,
            int proprietaireId, int etage, bool avecAscenseur)
        {
            return _service.AjouterAppartement(adresse, description, loyer,
                proprietaireId, etage, avecAscenseur);
        }

        // Retourne un bien précis.
        public BienImmobilier ConsulterBien(int id) { return _service.ConsulterBien(id); }
        // Retourne tous les biens.
        public List<BienImmobilier> ListerBiens() { return _service.ListerBiens(); }
        // Retourne les biens qui correspondent aux critères.
        public List<BienImmobilier> RechercherBiens(string? type = null,
            string? adresse = null, StatutBien? statut = null)
        { return _service.RechercherBiens(type, adresse, statut); }

        // Demande au service de modifier une maison.
        public Maison ModifierMaison(int id, string adresse, string description,
            decimal loyer, int nombreEtages, bool avecJardin)
        { return _service.ModifierMaison(id, adresse, description, loyer, nombreEtages, avecJardin); }

        // Demande au service de modifier un appartement.
        public Appartement ModifierAppartement(int id, string adresse, string description,
            decimal loyer, int etage, bool avecAscenseur)
        { return _service.ModifierAppartement(id, adresse, description, loyer, etage, avecAscenseur); }

        // Demande au service de supprimer un bien.
        public void SupprimerBien(int id) { _service.SupprimerBien(id); }
        // Vérifie si le bien peut être loué.
        public bool EstDisponible(int id) { return _service.EstDisponible(id); }
    }
}
