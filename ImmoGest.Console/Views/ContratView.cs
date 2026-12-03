using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les informations des contrats et affiche leur état.
    public class ContratView
    {
        private ContratController _controller;
        public ContratView(ContratController controller) { _controller = controller; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Créer  3. Résilier  4. Clôturer  5. Consulter");
            int choix = SaisieConsole.LireEntier("Ton choix : ");
            if (choix == 1) AfficherListe(_controller.ListerContrats());
            else if (choix == 2) SaisirCreationContrat();
            else if (choix == 3)
            {
                AfficherContrat(_controller.ResilierContrat(
                    SaisieConsole.LireEntier("Identifiant du contrat : ")));
            }
            else if (choix == 4)
            {
                AfficherContrat(_controller.CloturerContrat(
                    SaisieConsole.LireEntier("Identifiant du contrat : ")));
            }
            else if (choix == 5)
            {
                AfficherContrat(_controller.ConsulterContrat(
                    SaisieConsole.LireEntier("Identifiant du contrat : ")));
            }
            SaisieConsole.AttendreEntree();
        }

        private void SaisirCreationContrat()
        {
            int bienId = SaisieConsole.LireEntier("Identifiant du bien : ");
            int locataireId = SaisieConsole.LireEntier("Identifiant du locataire : ");
            DateTime debut = SaisieConsole.LireDate("Date de début : ");
            DateTime fin = SaisieConsole.LireDate("Date de fin : ");
            decimal loyer = SaisieConsole.LireDecimal("Loyer : ");
            AfficherContrat(_controller.CreerContrat(bienId, locataireId, debut, fin, loyer));
        }

        private void AfficherListe(List<ContratLocation> contrats)
        {
            foreach (ContratLocation contrat in contrats) AfficherContrat(contrat);
            if (contrats.Count == 0) Console.WriteLine("Aucun contrat trouvé.");
        }

        private void AfficherContrat(ContratLocation contrat)
        {
            Console.WriteLine(contrat.Id + " - Bien " + contrat.Bien.Id +
                " - Locataire " + contrat.Locataire.Id + " - " + contrat.Statut +
                " - " + contrat.DateDebut.ToShortDateString() + " au " +
                contrat.DateFin.ToShortDateString());
        }
    }
}
