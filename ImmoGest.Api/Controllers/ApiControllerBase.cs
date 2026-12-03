using System;
using GestionImmobiliereGroup3.Api.DTOs;
using GestionImmobiliereGroup3.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace GestionImmobiliereGroup3.Api.Controllers
{
    // Fournit la même réponse d'erreur à tous les contrôleurs de l'API.
    public class ApiControllerBase : ControllerBase
    {
        // Transforme une exception métier en réponse HTTP.
        protected ActionResult<T> RetournerErreur<T>(Exception exception)
        {
            int status;

            if (exception is NotFoundException)
            {
                status = 404;
            }
            else if (exception is ValidationException || exception is BusinessRuleException)
            {
                status = 400;
            }
            else
            {
                status = 500;
            }

            ErreurResponseDto erreur = new ErreurResponseDto();
            erreur.Status = status;
            erreur.Message = exception.Message;

            ObjectResult resultat = new ObjectResult(erreur);
            resultat.StatusCode = status;
            return resultat;
        }

        // Transforme une exception métier en réponse HTTP pour une action sans DTO.
        protected IActionResult RetournerErreur(Exception exception)
        {
            int status;

            if (exception is NotFoundException)
            {
                status = 404;
            }
            else if (exception is ValidationException || exception is BusinessRuleException)
            {
                status = 400;
            }
            else
            {
                status = 500;
            }

            ErreurResponseDto erreur = new ErreurResponseDto();
            erreur.Status = status;
            erreur.Message = exception.Message;
            return StatusCode(status, erreur);
        }
    }
}
