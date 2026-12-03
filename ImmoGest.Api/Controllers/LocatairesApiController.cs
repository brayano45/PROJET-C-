using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Api.Mappings;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les locataires.
    [ApiController]
    [Route("api/locataires")]
    public class LocatairesApiController : ApiControllerBase
    {
        private ILocataireService _locataireService;

        public LocatairesApiController(ILocataireService locataireService)
        {
            _locataireService = locataireService;
        }

        // Crée un locataire.
        [HttpPost]
        public ActionResult<LocataireResponseDto> Ajouter(CreerLocataireDto dto)
        {
            try
            {
                Locataire locataire = _locataireService.AjouterLocataire(
                    dto.Nom, dto.Prenom, dto.Telephone, dto.Email);
                return CreatedAtAction(nameof(Consulter), new { id = locataire.Id },
                    DtoMapper.ToDto(locataire));
            }
            catch (Exception exception)
            {
                return RetournerErreur<LocataireResponseDto>(exception);
            }
        }

        // Retourne les locataires, avec un filtre par nom si demandé.
        [HttpGet]
        public ActionResult<List<LocataireResponseDto>> Lister([FromQuery] string? nom = null)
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

                List<LocataireResponseDto> reponses = new List<LocataireResponseDto>();

                foreach (Locataire locataire in locataires)
                {
                    reponses.Add(DtoMapper.ToDto(locataire));
                }

                return Ok(reponses);
            }
            catch (Exception exception)
            {
                return RetournerErreur<List<LocataireResponseDto>>(exception);
            }
        }

        // Retourne un locataire à partir de son identifiant.
        [HttpGet("{id:int}")]
        public ActionResult<LocataireResponseDto> Consulter(int id)
        {
            try
            {
                Locataire locataire = _locataireService.ConsulterLocataire(id);
                return Ok(DtoMapper.ToDto(locataire));
            }
            catch (Exception exception)
            {
                return RetournerErreur<LocataireResponseDto>(exception);
            }
        }

        // Modifie les coordonnées d'un locataire.
        [HttpPut("{id:int}")]
        public ActionResult<LocataireResponseDto> Modifier(int id, ModifierLocataireDto dto)
        {
            try
            {
                Locataire locataire = _locataireService.ModifierLocataire(
                    id, dto.Nom, dto.Prenom, dto.Telephone, dto.Email);
                return Ok(DtoMapper.ToDto(locataire));
            }
            catch (Exception exception)
            {
                return RetournerErreur<LocataireResponseDto>(exception);
            }
        }

        // Supprime un locataire qui n'est lié à aucun contrat.
        [HttpDelete("{id:int}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                _locataireService.SupprimerLocataire(id);
                return NoContent();
            }
            catch (Exception exception)
            {
                return RetournerErreur(exception);
            }
        }

        // Retourne les contrats signés par un locataire.
        [HttpGet("{id:int}/contrats")]
        public ActionResult<List<ContratResponseDto>> ConsulterContrats(int id)
        {
            try
            {
                List<ContratLocation> contrats = _locataireService.ConsulterContrats(id);
                List<ContratResponseDto> reponses = new List<ContratResponseDto>();

                foreach (ContratLocation contrat in contrats)
                {
                    reponses.Add(DtoMapper.ToDto(contrat));
                }

                return Ok(reponses);
            }
            catch (Exception exception)
            {
                return RetournerErreur<List<ContratResponseDto>>(exception);
            }
        }
    }
}
