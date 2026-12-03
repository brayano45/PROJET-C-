using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les informations des paiements et affiche les montants reçus.
    public class PaiementView
    {
        private PaiementController _controller;
        public PaiementView(PaiementController controller) { _controller = controller; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Enregistrer  3. Total d'un contrat");
            Console.WriteLine("4. Total général  5. Consulter  6. Paiements d'un contrat");
            int choix = SaisieConsole.LireEntier("Ton choix : ");
            if (choix == 1) AfficherListe(_controller.ListerPaiements());
            else if (choix == 2) SaisirPaiement();
            else if (choix == 3)
            {
                int id = SaisieConsole.LireEntier("Identifiant du contrat : ");
                Console.WriteLine("Total payé : " + _controller.CalculerTotalContrat(id) + " FCFA");
            }
            else if (choix == 4)
            {
                Console.WriteLine("Total des paiements : " + _controller.CalculerTotalPaiements() + " FCFA");
            }
            else if (choix == 5)
            {
                AfficherPaiement(_controller.ConsulterPaiement(
                    SaisieConsole.LireEntier("Identifiant du paiement : ")));
            }
            else if (choix == 6)
            {
                int id = SaisieConsole.LireEntier("Identifiant du contrat : ");
                AfficherListe(_controller.ConsulterPaiementsContrat(id));
            }
            SaisieConsole.AttendreEntree();
        }

        private void SaisirPaiement()
        {
            int contratId = SaisieConsole.LireEntier("Identifiant du contrat : ");
            decimal montant = SaisieConsole.LireDecimal("Montant : ");
            DateTime date = SaisieConsole.LireDate("Date du paiement : ");
            AfficherPaiement(_controller.EnregistrerPaiement(contratId, montant, date));
        }

        private void AfficherListe(List<Paiement> paiements)
        {
            foreach (Paiement paiement in paiements) AfficherPaiement(paiement);
            if (paiements.Count == 0) Console.WriteLine("Aucun paiement trouvé.");
        }

        private void AfficherPaiement(Paiement paiement)
        {
            Console.WriteLine(paiement.Id + " - Contrat " + paiement.Contrat.Id + " - " +
                paiement.Montant + " FCFA - " + paiement.DatePaiement.ToShortDateString());
        }
    }
}
