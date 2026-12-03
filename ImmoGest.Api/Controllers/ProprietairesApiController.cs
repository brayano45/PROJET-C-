using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Api.Mappings;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les propriétaires.
    [ApiController]
    [Route("api/proprietaires")]
    public class ProprietairesApiController : ApiControllerBase
    {
        private IProprietaireService _proprietaireService;

        public ProprietairesApiController(IProprietaireService proprietaireService)
        {
            _proprietaireService = proprietaireService;
        }

        // Crée un propriétaire.
        [HttpPost]
        public ActionResult<ProprietaireResponseDto> Ajouter(CreerProprietaireDto dto)
        {
            try
            {
                Proprietaire proprietaire = _proprietaireService.AjouterProprietaire(
                    dto.Nom, dto.Prenom, dto.Telephone, dto.Email);
                return CreatedAtAction(nameof(Consulter), new { id = proprietaire.Id },
                    DtoMapper.ToDto(proprietaire));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ProprietaireResponseDto>(exception);
            }
        }

        // Retourne les propriétaires, avec un filtre par nom si demandé.
        [HttpGet]
        public ActionResult<List<ProprietaireResponseDto>> Lister([FromQuery] string? nom = null)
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

                List<ProprietaireResponseDto> reponses = new List<ProprietaireResponseDto>();

                foreach (Proprietaire proprietaire in proprietaires)
                {
                    reponses.Add(DtoMapper.ToDto(proprietaire));
                }

                return Ok(reponses);
            }
            catch (Exception exception)
            {
                return RetournerErreur<List<ProprietaireResponseDto>>(exception);
            }
        }

        // Retourne un propriétaire à partir de son identifiant.
        [HttpGet("{id:int}")]
        public ActionResult<ProprietaireResponseDto> Consulter(int id)
        {
            try
            {
                Proprietaire proprietaire = _proprietaireService.ConsulterProprietaire(id);
                return Ok(DtoMapper.ToDto(proprietaire));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ProprietaireResponseDto>(exception);
            }
        }

        // Modifie les coordonnées d'un propriétaire.
        [HttpPut("{id:int}")]
        public ActionResult<ProprietaireResponseDto> Modifier(int id, ModifierProprietaireDto dto)
        {
            try
            {
                Proprietaire proprietaire = _proprietaireService.ModifierProprietaire(
                    id, dto.Nom, dto.Prenom, dto.Telephone, dto.Email);
                return Ok(DtoMapper.ToDto(proprietaire));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ProprietaireResponseDto>(exception);
            }
        }

        // Supprime un propriétaire qui n'est associé à aucun bien.
        [HttpDelete("{id:int}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                _proprietaireService.SupprimerProprietaire(id);
                return NoContent();
            }
            catch (Exception exception)
            {
                return RetournerErreur(exception);
            }
        }

        // Retourne les biens d'un propriétaire.
        [HttpGet("{id:int}/biens")]
        public ActionResult<List<BienResponseDto>> ConsulterBiens(int id)
        {
            try
            {
                List<BienImmobilier> biens = _proprietaireService.ConsulterBiens(id);
                List<BienResponseDto> reponses = new List<BienResponseDto>();

                foreach (BienImmobilier bien in biens)
                {
                    reponses.Add(DtoMapper.ToDto(bien));
                }

                return Ok(reponses);
            }
            catch (Exception exception)
            {
                return RetournerErreur<List<BienResponseDto>>(exception);
            }
        }
    }
}
