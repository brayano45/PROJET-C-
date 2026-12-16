using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Api.Models.Requests;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les locataires.
    [ApiController]
    [Route("api/locataires")]
    public class LocatairesApiController : ControllerBase
    {
        private ILocataireService _locataireService;

        public LocatairesApiController(ILocataireService locataireService)
        {
            _locataireService = locataireService;
        }

        // Crée un locataire.
        [HttpPost]
        public IActionResult Ajouter([FromBody] LocataireRequest request)
        {
            try
            {
                Locataire locataire = _locataireService.AjouterLocataire(
                    request.Nom, request.Prenom, request.Telephone, request.Email);
                return StatusCode(201, locataire);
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

        // Retourne les locataires, avec un filtre par nom si demandé.
        [HttpGet]
        public IActionResult Lister([FromQuery] string? nom = null)
        {
            try
            {
                List<Locataire> locataires;

                if (string.IsNullOrWhiteSpace(nom))
                {
                    locataires = _locataireService.ListerLocataires();
                }
                else
                {
                    locataires = _locataireService.RechercherLocataires(nom);
                }
                return StatusCode(200, locataires);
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

        // Retourne un locataire à partir de son identifiant.
        [HttpGet("{id:int}")]
        public IActionResult Consulter(int id)
        {
            try
            {
                Locataire locataire = _locataireService.ConsulterLocataire(id);
                return StatusCode(200, locataire);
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

        // Modifie les coordonnées d'un locataire.
        [HttpPut("{id:int}")]
        public IActionResult Modifier(int id, [FromBody] LocataireRequest request)
        {
            try
            {
                Locataire locataire = _locataireService.ModifierLocataire(
                    id, request.Nom, request.Prenom, request.Telephone, request.Email);
                return StatusCode(200, locataire);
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

        // Supprime un locataire qui n'est lié à aucun contrat.
        [HttpDelete("{id:int}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                _locataireService.SupprimerLocataire(id);
                return StatusCode(204);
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

        // Retourne les contrats signés par un locataire.
        [HttpGet("{id:int}/contrats")]
        public IActionResult ConsulterContrats(int id)
        {
            try
            {
                List<ContratLocation> contrats = _locataireService.ConsulterContrats(id);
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
    }
}
