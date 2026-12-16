using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Api.Models.Requests;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les biens.
    [ApiController]
    [Route("api/biens")]
    public class BiensApiController : ControllerBase
    {
        private IBienService _bienService;

        public BiensApiController(IBienService bienService)
        {
            _bienService = bienService;
        }

        // Crée une maison ou un appartement selon le type reçu.
        [HttpPost]
        public IActionResult Ajouter([FromBody] BienRequest request)
        {
            try
            {
                BienImmobilier bien;

                if (request.Type == "Maison")
                {
                    bien = _bienService.AjouterMaison(request.Adresse, request.Description,
                        request.Loyer, request.ProprietaireId, request.NombreEtages ?? 0,
                        request.AvecJardin ?? false);
                }
                else if (request.Type == "Appartement")
                {
                    bien = _bienService.AjouterAppartement(request.Adresse, request.Description,
                        request.Loyer, request.ProprietaireId, request.Etage ?? 0,
                        request.AvecAscenseur ?? false);
                }
                else
                {
                    throw new GestionImmobiliereGroup3.Exceptions.ValidationException(
                        "Le type doit être Maison ou Appartement.");
                }

                return StatusCode(201, bien);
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

        // Retourne tous les biens ou applique les critères de recherche reçus.
        [HttpGet]
        public IActionResult Lister(
            [FromQuery] string? type = null,
            [FromQuery] string? adresse = null,
            [FromQuery] StatutBien? statut = null)
        {
            try
            {
                List<BienImmobilier> biens = _bienService.RechercherBiens(type, adresse, statut);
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

        // Retourne un bien à partir de son identifiant.
        [HttpGet("{id:int}")]
        public IActionResult Consulter(int id)
        {
            try
            {
                BienImmobilier bien = _bienService.ConsulterBien(id);
                return StatusCode(200, bien);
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

        // Modifie les informations d'une maison ou d'un appartement.
        [HttpPut("{id:int}")]
        public IActionResult Modifier(int id, [FromBody] BienRequest request)
        {
            try
            {
                BienImmobilier bien = _bienService.ConsulterBien(id);

                if (bien.GetType() == typeof(Maison))
                {
                    Maison maison = _bienService.ModifierMaison(id, request.Adresse,
                        request.Description, request.Loyer, request.NombreEtages ?? 0,
                        request.AvecJardin ?? false);
                    return StatusCode(200, maison);
                }

                Appartement appartement = _bienService.ModifierAppartement(id, request.Adresse,
                    request.Description, request.Loyer, request.Etage ?? 0,
                    request.AvecAscenseur ?? false);
                return StatusCode(200, appartement);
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

        // Supprime le bien et retourne une réponse sans contenu.
        [HttpDelete("{id:int}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                _bienService.SupprimerBien(id);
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
    }
}
