using System;
using GestionImmobiliereGroup3.Enums;

namespace GestionImmobiliereGroup3.Api.DTOs
{
    // Données reçues pour créer un contrat.
    public class CreerContratDto
    {
        public int BienId { get; set; }
        public int LocataireId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal Loyer { get; set; }
    }

    // Informations renvoyées pour un contrat.
    public class ContratResponseDto
    {
        public int Id { get; set; }
        public int BienId { get; set; }
        public int LocataireId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal Loyer { get; set; }
        public StatutContrat Statut { get; set; }
    }
}
