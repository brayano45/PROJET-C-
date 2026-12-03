using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Transmet les demandes de la console au service des paiements.
    public class PaiementController
    {
        private IPaiementService _service;
        public PaiementController(IPaiementService service) { _service = service; }
        // Demande au service d’enregistrer un paiement.
        public Paiement EnregistrerPaiement(int contratId, decimal montant, DateTime datePaiement)
        { return _service.EnregistrerPaiement(contratId, montant, datePaiement); }
        // Retourne un paiement précis.
        public Paiement ConsulterPaiement(int id) { return _service.ConsulterPaiement(id); }
        // Retourne tous les paiements.
        public List<Paiement> ListerPaiements() { return _service.ListerPaiements(); }
        // Retourne les paiements liés à un contrat.
        public List<Paiement> ConsulterPaiementsContrat(int id) { return _service.ConsulterPaiementsContrat(id); }
        // Calcule le total payé pour un contrat.
        public decimal CalculerTotalContrat(int id) { return _service.CalculerTotalContrat(id); }
        // Calcule le total de tous les paiements.
        public decimal CalculerTotalPaiements() { return _service.CalculerTotalPaiements(); }
    }
}
