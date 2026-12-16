using System;

namespace GestionImmobiliereGroup3.Api.Models.Requests
{
    public class ContratRequest
    {
        public int BienId { get; set; }
        public int LocataireId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal Loyer { get; set; }
    }
}
