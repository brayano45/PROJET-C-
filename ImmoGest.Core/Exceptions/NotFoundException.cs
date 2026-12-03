using System;

namespace GestionImmobiliereGroup3.Exceptions
{
    // Cette exception indique qu'un élément demandé n'existe pas.
    public class NotFoundException : Exception
    {
        // Crée cette exception avec un message qui explique le problème.
        public NotFoundException(string message)
            : base(message)
        {
        }
    }
}
