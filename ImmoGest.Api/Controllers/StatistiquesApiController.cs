using System;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Api.Mappings;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui demandent les statistiques de l'agence.
    [ApiController]
    [Route("api/statistiques")]
    public class StatistiquesApiController : ApiControllerBase
    {
        private IStatistiqueService _statistiqueService;

        public StatistiquesApiController(IStatistiqueService statistiqueService)
        {
            _statistiqueService = statistiqueService;
        }

        // Retourne les statistiques courantes.
        [HttpGet]
        public ActionResult<StatistiquesResponseDto> Consulter()
        {
            try
            {
                return Ok(DtoMapper.ToDto(_statistiqueService.ConsulterStatistiques()));
            }
            catch (Exception exception)
            {
                return RetournerErreur<StatistiquesResponseDto>(exception);
            }
        }
    }
}
