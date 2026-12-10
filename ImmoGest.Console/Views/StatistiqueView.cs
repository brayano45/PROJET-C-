using System;
using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Affiche les statistiques de l'agence.
    public class StatistiqueView
    {
        private StatistiqueController _controller;
        public StatistiqueView(StatistiqueController controller) { _controller = controller; }

        public void AfficherStatistiques()
        {
            ConsoleUi.AnimerChargement("Calcul des statistiques");
            Statistiques statistiques = _controller.ConsulterStatistiques();
            var lignes = new System.Collections.Generic.List<string[]>
            {
                new[] { "Total des biens", statistiques.NombreTotalBiens.ToString() },
                new[] { "Biens disponibles", statistiques.NombreBiensDisponibles.ToString() },
                new[] { "Biens occupés", statistiques.NombreBiensOccupes.ToString() },
                new[] { "Propriétaires", statistiques.NombreProprietaires.ToString() },
                new[] { "Locataires", statistiques.NombreLocataires.ToString() },
                new[] { "Total des paiements", $"{statistiques.MontantTotalPaiements:N0} FCFA" }
            };
            ConsoleUi.AfficherTableau("Statistiques de l'agence", new[] { "Indicateur", "Valeur" }, lignes);
            SaisieConsole.AttendreEntree();
        }
    }
}
