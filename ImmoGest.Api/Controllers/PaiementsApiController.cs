using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Api.Mappings;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les paiements.
    [ApiController]
    [Route("api/paiements")]
    public class PaiementsApiController : ApiControllerBase
    {
        private IPaiementService _paiementService;

        public PaiementsApiController(IPaiementService paiementService)
        {
            _paiementService = paiementService;
        }

        // Enregistre un paiement pour un contrat actif.
        [HttpPost]
        public ActionResult<PaiementResponseDto> Enregistrer(CreerPaiementDto dto)
        {
            try
            {
                Paiement paiement = _paiementService.EnregistrerPaiement(
                    dto.ContratId, dto.Montant, dto.DatePaiement);
                return CreatedAtAction(nameof(Consulter), new { id = paiement.Id },
                    DtoMapper.ToDto(paiement));
            }
            catch (Exception exception)
            {
                return RetournerErreur<PaiementResponseDto>(exception);
            }
        }

        // Retourne tous les paiements enregistrés.
        [HttpGet]
        public ActionResult<List<PaiementResponseDto>> Lister()
        {
            try
            {
                List<Paiement> paiements = _paiementService.ListerPaiements();
                List<PaiementResponseDto> reponses = new List<PaiementResponseDto>();

                foreach (Paiement paiement in paiements)
                {
                    reponses.Add(DtoMapper.ToDto(paiement));
                }

                return Ok(reponses);
            }
            catch (Exception exception)
            {
                return RetournerErreur<List<PaiementResponseDto>>(exception);
            }
        }

        // Retourne un paiement à partir de son identifiant.
        [HttpGet("{id:int}")]
        public ActionResult<PaiementResponseDto> Consulter(int id)
        {
            try
            {
                Paiement paiement = _paiementService.ConsulterPaiement(id);
                return Ok(DtoMapper.ToDto(paiement));
            }
            catch (Exception exception)
            {
                return RetournerErreur<PaiementResponseDto>(exception);
            }
        }
    }
}
