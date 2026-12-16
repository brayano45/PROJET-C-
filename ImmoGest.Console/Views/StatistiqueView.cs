using System;
using GestionImmobiliereGroup3.Services;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Affiche les statistiques de l'agence.
    public class StatistiqueView
    {
        private IStatistiqueService _service;
        public StatistiqueView(IStatistiqueService service) { _service = service; }

        public void AfficherStatistiques()
        {
            Statistiques statistiques = _service.ConsulterStatistiques();
            Console.WriteLine("Biens : " + statistiques.NombreTotalBiens);
            Console.WriteLine("Biens disponibles : " + statistiques.NombreBiensDisponibles);
            Console.WriteLine("Biens occupés : " + statistiques.NombreBiensOccupes);
            Console.WriteLine("Propriétaires : " + statistiques.NombreProprietaires);
            Console.WriteLine("Locataires : " + statistiques.NombreLocataires);
            Console.WriteLine("Total des paiements : " + statistiques.MontantTotalPaiements + " FCFA");
            SaisieConsole.AttendreEntree();
        }
    }
}
