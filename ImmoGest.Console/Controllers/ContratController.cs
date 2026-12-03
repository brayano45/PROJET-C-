using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Transmet les demandes de la console au service des contrats.
    public class ContratController
    {
        private IContratService _service;
        public ContratController(IContratService service) { _service = service; }
        // Demande au service de créer un contrat.
        public ContratLocation CreerContrat(int bienId, int locataireId,
            DateTime dateDebut, DateTime dateFin, decimal loyer)
        { return _service.CreerContrat(bienId, locataireId, dateDebut, dateFin, loyer); }
        // Retourne un contrat précis.
        public ContratLocation ConsulterContrat(int id) { return _service.ConsulterContrat(id); }
        // Retourne tous les contrats.
        public List<ContratLocation> ListerContrats() { return _service.ListerContrats(); }
        // Demande au service de résilier un contrat.
        public ContratLocation ResilierContrat(int id) { return _service.ResilierContrat(id); }
        // Demande au service de clôturer un contrat.
        public ContratLocation CloturerContrat(int id) { return _service.CloturerContrat(id); }
    }
}
