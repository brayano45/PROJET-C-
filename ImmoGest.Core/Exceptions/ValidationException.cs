using System;

namespace GestionImmobiliereGroup3.Exceptions
{
    // Cette exception indique qu'une donnée saisie n'est pas valide.
    public class ValidationException : Exception
    {
        // Crée cette exception avec un message qui explique le problème.
        public ValidationException(string message)
            : base(message)
        {
        }
    }
}
