using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Api.Models.Requests;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les contrats.
    [ApiController]
    [Route("api/contrats")]
    public class ContratsApiController : ControllerBase
    {
        private IContratService _contratService;
        private IPaiementService _paiementService;

        public ContratsApiController(IContratService contratService, IPaiementService paiementService)
        {
            _contratService = contratService;
            _paiementService = paiementService;
        }

        // Crée un contrat pour un bien disponible et un locataire existant.
        [HttpPost]
        public IActionResult Creer([FromBody] ContratRequest request)
        {
            try
            {
                ContratLocation contrat = _contratService.CreerContrat(
                    request.BienId, request.LocataireId, request.DateDebut, request.DateFin, request.Loyer);
                return StatusCode(201, contrat);
            }
            catch (NotFoundException exception)
            {
                return StatusCode(404, exception.Message);
            }
            catch (ValidationException exception)
            {
                return StatusCode(400, exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return StatusCode(400, exception.Message);
            }
        }

        // Retourne tous les contrats enregistrés.
        [HttpGet]
        public IActionResult Lister()
        {
            try
            {
                List<ContratLocation> contrats = _contratService.ListerContrats();
                return StatusCode(200, contrats);
            }
            catch (NotFoundException exception)
            {
                return StatusCode(404, exception.Message);
            }
            catch (ValidationException exception)
            {
                return StatusCode(400, exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return StatusCode(400, exception.Message);
            }
        }

        // Retourne un contrat à partir de son identifiant.
        [HttpGet("{id:int}")]
        public IActionResult Consulter(int id)
        {
            try
            {
                ContratLocation contrat = _contratService.ConsulterContrat(id);
                return StatusCode(200, contrat);
            }
            catch (NotFoundException exception)
            {
                return StatusCode(404, exception.Message);
            }
            catch (ValidationException exception)
            {
                return StatusCode(400, exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return StatusCode(400, exception.Message);
            }
        }

        // Résilie un contrat actif.
        [HttpPatch("{id:int}/resiliation")]
        public IActionResult Resilier(int id)
        {
            try
            {
                ContratLocation contrat = _contratService.ResilierContrat(id);
                return StatusCode(200, contrat);
            }
            catch (NotFoundException exception)
            {
                return StatusCode(404, exception.Message);
            }
            catch (ValidationException exception)
            {
                return StatusCode(400, exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return StatusCode(400, exception.Message);
            }
        }

        // Termine un contrat actif.
        [HttpPatch("{id:int}/cloture")]
        public IActionResult Cloturer(int id)
        {
            try
            {
                ContratLocation contrat = _contratService.CloturerContrat(id);
                return StatusCode(200, contrat);
            }
            catch (NotFoundException exception)
            {
                return StatusCode(404, exception.Message);
            }
            catch (ValidationException exception)
            {
                return StatusCode(400, exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return StatusCode(400, exception.Message);
            }
        }

        // Retourne les paiements d'un contrat et leur total.
        [HttpGet("{id:int}/paiements")]
        public IActionResult ConsulterPaiements(int id)
        {
            try
            {
                List<Paiement> paiements = _paiementService.ConsulterPaiementsContrat(id);
                return StatusCode(200, new
                {
                    ContratId = id,
                    Paiements = paiements,
                    Total = _paiementService.CalculerTotalContrat(id)
                });
            }
            catch (NotFoundException exception)
            {
                return StatusCode(404, exception.Message);
            }
            catch (ValidationException exception)
            {
                return StatusCode(400, exception.Message);
            }
            catch (BusinessRuleException exception)
            {
                return StatusCode(400, exception.Message);
            }
        }
    }
}
