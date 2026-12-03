using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Services
{
    // Décrit les opérations de création et de suivi des contrats de location.
    public interface IContratService
    {
        // Crée un contrat après vérification du bien, du locataire et des données.
        ContratLocation CreerContrat(int bienId, int locataireId,
            DateTime dateDebut, DateTime dateFin, decimal loyer);

        // Retourne le contrat demandé ou signale qu'il n'existe pas.
        ContratLocation ConsulterContrat(int id);

        // Retourne tous les contrats enregistrés.
        List<ContratLocation> ListerContrats();

        // Résilie le contrat actif et rend son bien disponible.
        ContratLocation ResilierContrat(int id);

        // Termine le contrat actif et rend son bien disponible.
        ContratLocation CloturerContrat(int id);
    }
}
