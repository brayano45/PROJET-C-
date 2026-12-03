using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Services
{
    // Décrit les opérations d'enregistrement et de consultation des paiements.
    public interface IPaiementService
    {
        // Enregistre un paiement pour un contrat actif.
        Paiement EnregistrerPaiement(int contratId, decimal montant, DateTime datePaiement);

        // Retourne le paiement demandé ou signale qu'il n'existe pas.
        Paiement ConsulterPaiement(int id);

        // Retourne tous les paiements enregistrés.
        List<Paiement> ListerPaiements();

        // Retourne les paiements liés au contrat demandé.
        List<Paiement> ConsulterPaiementsContrat(int contratId);

        // Additionne les paiements enregistrés pour un contrat.
        decimal CalculerTotalContrat(int contratId);

        // Additionne tous les paiements enregistrés.
        decimal CalculerTotalPaiements();
    }
}
