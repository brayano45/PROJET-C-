using System;

namespace GestionImmobiliereGroup3.Exceptions
{
    // Cette exception indique qu'une opération ne respecte pas une règle métier.
    public class BusinessRuleException : Exception
    {
        // Crée cette exception avec un message qui explique le problème.
        public BusinessRuleException(string message)
            : base(message)
        {
        }
    }
}
