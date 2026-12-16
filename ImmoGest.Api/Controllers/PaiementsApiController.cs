using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Api.Models.Requests;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les paiements.
    [ApiController]
    [Route("api/paiements")]
    public class PaiementsApiController : ControllerBase
    {
        private IPaiementService _paiementService;

        public PaiementsApiController(IPaiementService paiementService)
        {
            _paiementService = paiementService;
        }

        // Enregistre un paiement pour un contrat actif.
        [HttpPost]
        public IActionResult Enregistrer([FromBody] PaiementRequest request)
        {
            try
            {
                Paiement paiement = _paiementService.EnregistrerPaiement(
                    request.ContratId, request.Montant, request.DatePaiement);
                return StatusCode(201, paiement);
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

        // Retourne tous les paiements enregistrés.
        [HttpGet]
        public IActionResult Lister()
        {
            try
            {
                List<Paiement> paiements = _paiementService.ListerPaiements();
                return StatusCode(200, paiements);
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

        // Retourne un paiement à partir de son identifiant.
        [HttpGet("{id:int}")]
        public IActionResult Consulter(int id)
        {
            try
            {
                Paiement paiement = _paiementService.ConsulterPaiement(id);
                return StatusCode(200, paiement);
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
