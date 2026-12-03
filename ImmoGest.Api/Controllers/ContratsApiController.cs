using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Api.Mappings;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui concernent les contrats.
    [ApiController]
    [Route("api/contrats")]
    public class ContratsApiController : ApiControllerBase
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
        public ActionResult<ContratResponseDto> Creer(CreerContratDto dto)
        {
            try
            {
                ContratLocation contrat = _contratService.CreerContrat(
                    dto.BienId, dto.LocataireId, dto.DateDebut, dto.DateFin, dto.Loyer);
                return CreatedAtAction(nameof(Consulter), new { id = contrat.Id },
                    DtoMapper.ToDto(contrat));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ContratResponseDto>(exception);
            }
        }

        // Retourne tous les contrats enregistrés.
        [HttpGet]
        public ActionResult<List<ContratResponseDto>> Lister()
        {
            try
            {
                List<ContratLocation> contrats = _contratService.ListerContrats();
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

        // Retourne un contrat à partir de son identifiant.
        [HttpGet("{id:int}")]
        public ActionResult<ContratResponseDto> Consulter(int id)
        {
            try
            {
                ContratLocation contrat = _contratService.ConsulterContrat(id);
                return Ok(DtoMapper.ToDto(contrat));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ContratResponseDto>(exception);
            }
        }

        // Résilie un contrat actif.
        [HttpPatch("{id:int}/resiliation")]
        public ActionResult<ContratResponseDto> Resilier(int id)
        {
            try
            {
                ContratLocation contrat = _contratService.ResilierContrat(id);
                return Ok(DtoMapper.ToDto(contrat));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ContratResponseDto>(exception);
            }
        }

        // Termine un contrat actif.
        [HttpPatch("{id:int}/cloture")]
        public ActionResult<ContratResponseDto> Cloturer(int id)
        {
            try
            {
                ContratLocation contrat = _contratService.CloturerContrat(id);
                return Ok(DtoMapper.ToDto(contrat));
            }
            catch (Exception exception)
            {
                return RetournerErreur<ContratResponseDto>(exception);
            }
        }

        // Retourne les paiements d'un contrat et leur total.
        [HttpGet("{id:int}/paiements")]
        public ActionResult<PaiementsContratResponseDto> ConsulterPaiements(int id)
        {
            try
            {
                List<Paiement> paiements = _paiementService.ConsulterPaiementsContrat(id);
                PaiementsContratResponseDto reponse = new PaiementsContratResponseDto();
                reponse.ContratId = id;
                reponse.Total = _paiementService.CalculerTotalContrat(id);

                foreach (Paiement paiement in paiements)
                {
                    reponse.Paiements.Add(DtoMapper.ToDto(paiement));
                }

                return Ok(reponse);
            }
            catch (Exception exception)
            {
                return RetournerErreur<PaiementsContratResponseDto>(exception);
            }
        }
    }
}
