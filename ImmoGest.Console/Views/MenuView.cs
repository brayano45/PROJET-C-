using System;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Affiche le menu principal et lit le choix de l'utilisateur.
    public class MenuView
    {
        // Affiche les rubriques disponibles.
        public void AfficherMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("=== IMMOGEST ===");
            Console.WriteLine("1. Gérer les biens");
            Console.WriteLine("2. Gérer les propriétaires");
            Console.WriteLine("3. Gérer les locataires");
            Console.WriteLine("4. Gérer les contrats");
            Console.WriteLine("5. Gérer les paiements");
            Console.WriteLine("6. Voir les statistiques");
            Console.WriteLine("0. Quitter");
        }

        // Demande le numéro de la rubrique à ouvrir.
        public int LireChoix()
        {
            return SaisieConsole.LireEntier("Ton choix : ");
        }

        // Affiche un message d'erreur sans fermer l'application.
        public void AfficherErreur(string message)
        {
            Console.WriteLine("Erreur : " + message);
        }

        // Affiche le message de fin.
        public void AfficherAuRevoir()
        {
            Console.WriteLine("À bientôt dans ImmoGest.");
        }
    }
}
