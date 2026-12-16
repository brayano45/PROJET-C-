using System;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Reçoit les requêtes HTTP qui demandent les statistiques de l'agence.
    [ApiController]
    [Route("api/statistiques")]
    public class StatistiquesApiController : ControllerBase
    {
        private IStatistiqueService _statistiqueService;

        public StatistiquesApiController(IStatistiqueService statistiqueService)
        {
            _statistiqueService = statistiqueService;
        }

        // Retourne les statistiques courantes.
        [HttpGet]
        public IActionResult Consulter()
        {
            try
            {
                return StatusCode(200, _statistiqueService.ConsulterStatistiques());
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
