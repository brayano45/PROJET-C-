using System;

namespace GestionImmobiliereGroup3.Api.Models.Requests
{
    public class PaiementRequest
    {
        public int ContratId { get; set; }
        public decimal Montant { get; set; }
        public DateTime DatePaiement { get; set; }
    }
}
