using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Api.Models.Requests;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les propriétaires.
    [ApiController]
    [Route("api/proprietaires")]
    public class ProprietairesApiController : ControllerBase
    {
        private IProprietaireService _proprietaireService;

        public ProprietairesApiController(IProprietaireService proprietaireService)
        {
            _proprietaireService = proprietaireService;
        }

        // Crée un propriétaire.
        [HttpPost]
        public IActionResult Ajouter([FromBody] ProprietaireRequest request)
        {
            try
            {
                Proprietaire proprietaire = _proprietaireService.AjouterProprietaire(
                    request.Nom, request.Prenom, request.Telephone, request.Email);
                return StatusCode(201, proprietaire);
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

        // Retourne les propriétaires, avec un filtre par nom si demandé.
        [HttpGet]
        public IActionResult Lister([FromQuery] string? nom = null)
        {
            try
            {
                List<Proprietaire> proprietaires;

                if (string.IsNullOrWhiteSpace(nom))
                {
                    proprietaires = _proprietaireService.ListerProprietaires();
                }
                else
                {
                    proprietaires = _proprietaireService.RechercherProprietaires(nom);
                }
                return StatusCode(200, proprietaires);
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

        // Retourne un propriétaire à partir de son identifiant.
        [HttpGet("{id:int}")]
        public IActionResult Consulter(int id)
        {
            try
            {
                Proprietaire proprietaire = _proprietaireService.ConsulterProprietaire(id);
                return StatusCode(200, proprietaire);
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

        // Modifie les coordonnées d'un propriétaire.
        [HttpPut("{id:int}")]
        public IActionResult Modifier(int id, [FromBody] ProprietaireRequest request)
        {
            try
            {
                Proprietaire proprietaire = _proprietaireService.ModifierProprietaire(
                    id, request.Nom, request.Prenom, request.Telephone, request.Email);
                return StatusCode(200, proprietaire);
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

        // Supprime un propriétaire qui n'est associé à aucun bien.
        [HttpDelete("{id:int}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                _proprietaireService.SupprimerProprietaire(id);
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

        // Retourne les biens d'un propriétaire.
        [HttpGet("{id:int}/biens")]
        public IActionResult ConsulterBiens(int id)
        {
            try
            {
                List<BienImmobilier> biens = _proprietaireService.ConsulterBiens(id);
                return StatusCode(200, biens);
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
