using System;
using System.Collections.Generic;

namespace GestionImmobiliereGroup3.Api.DTOs
{
    // Données reçues pour enregistrer un paiement.
    public class CreerPaiementDto
    {
        public int ContratId { get; set; }
        public decimal Montant { get; set; }
        public DateTime DatePaiement { get; set; }
    }

    // Informations renvoyées pour un paiement.
    public class PaiementResponseDto
    {
        public int Id { get; set; }
        public int ContratId { get; set; }
        public decimal Montant { get; set; }
        public DateTime DatePaiement { get; set; }
    }

    // Paiements d'un contrat et somme de leurs montants.
    public class PaiementsContratResponseDto
    {
        public int ContratId { get; set; }
        public List<PaiementResponseDto> Paiements { get; set; } = new List<PaiementResponseDto>();
        public decimal Total { get; set; }
    }
}
