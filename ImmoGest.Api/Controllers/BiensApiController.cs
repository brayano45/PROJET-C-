using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Api.Mappings;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les biens.
    [ApiController]
    [Route("api/biens")]
    public class BiensApiController : ApiControllerBase
    {
        private IBienService _bienService;

        public BiensApiController(IBienService bienService)
        {
            _bienService = bienService;
        }

        // Crée une maison ou un appartement selon le type reçu.
        [HttpPost]
        public ActionResult<BienResponseDto> Ajouter(CreerBienDto dto)
        {
            try
            {
                BienImmobilier bien;

                if (dto.Type == "Maison")
                {
                    bien = _bienService.AjouterMaison(dto.Adresse, dto.Description,
                        dto.Loyer, dto.ProprietaireId, dto.NombreEtages ?? 0,
                        dto.AvecJardin ?? false);
                }
                else if (dto.Type == "Appartement")
                {
                    bien = _bienService.AjouterAppartement(dto.Adresse, dto.Description,
                        dto.Loyer, dto.ProprietaireId, dto.Etage ?? 0,
                        dto.AvecAscenseur ?? false);
                }
                else
                {
                    throw new GestionImmobiliereGroup3.Exceptions.ValidationException(
                        "Le type doit être Maison ou Appartement.");
                }

                BienResponseDto reponse = DtoMapper.ToDto(bien);
                return CreatedAtAction(nameof(Consulter), new { id = bien.Id }, reponse);
            }
            catch (Exception exception)
            {
                return RetournerErreur<BienResponseDto>(exception);
            }
        }

        // Retourne tous les biens ou applique les critères de recherche reçus.
        [HttpGet]
        public ActionResult<List<BienResponseDto>> Lister(
            [FromQuery] string? type = null,
            [FromQuery] string? adresse = null,
            [FromQuery] StatutBien? statut = null)
        {
            try
            {
                List<BienImmobilier> biens = _bienService.RechercherBiens(type, adresse, statut);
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

        // Retourne un bien à partir de son identifiant.
        [HttpGet("{id:int}")]
        public ActionResult<BienResponseDto> Consulter(int id)
        {
            try
            {
                BienImmobilier bien = _bienService.ConsulterBien(id);
                return Ok(DtoMapper.ToDto(bien));
            }
            catch (Exception exception)
            {
                return RetournerErreur<BienResponseDto>(exception);
            }
        }

        // Modifie les informations d'une maison ou d'un appartement.
        [HttpPut("{id:int}")]
        public ActionResult<BienResponseDto> Modifier(int id, ModifierBienDto dto)
        {
            try
            {
                BienImmobilier bien = _bienService.ConsulterBien(id);

                if (bien.GetType() == typeof(Maison))
                {
                    Maison maison = _bienService.ModifierMaison(id, dto.Adresse,
                        dto.Description, dto.Loyer, dto.NombreEtages ?? 0,
                        dto.AvecJardin ?? false);
                    return Ok(DtoMapper.ToDto(maison));
                }

                Appartement appartement = _bienService.ModifierAppartement(id, dto.Adresse,
                    dto.Description, dto.Loyer, dto.Etage ?? 0,
                    dto.AvecAscenseur ?? false);
                return Ok(DtoMapper.ToDto(appartement));
            }
            catch (Exception exception)
            {
                return RetournerErreur<BienResponseDto>(exception);
            }
        }

        // Supprime le bien et retourne une réponse sans contenu.
        [HttpDelete("{id:int}")]
        public IActionResult Supprimer(int id)
        {
            try
            {
                _bienService.SupprimerBien(id);
                return NoContent();
            }
            catch (Exception exception)
            {
                return RetournerErreur(exception);
            }
        }
    }
}
