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
            ConsoleUi.AfficherBanniere("IMMOGEST - GESTION IMMOBILIÈRE", animer: true);
            Console.WriteLine();
            ConsoleUi.AfficherOptionMenu("1", "Gérer les biens");
            ConsoleUi.AfficherOptionMenu("2", "Gérer les propriétaires");
            ConsoleUi.AfficherOptionMenu("3", "Gérer les locataires");
            ConsoleUi.AfficherOptionMenu("4", "Gérer les contrats");
            ConsoleUi.AfficherOptionMenu("5", "Gérer les paiements");
            ConsoleUi.AfficherOptionMenu("6", "Voir les statistiques");
            ConsoleUi.AfficherOptionMenu("0", "Quitter");
            Console.WriteLine();
        }

        // Demande le numéro de la rubrique à ouvrir.
        public int LireChoix()
        {
            return SaisieConsole.LireEntier("Ton choix : ");
        }

        // Affiche un message d'erreur sans fermer l'application.
        public void AfficherErreur(string message)
        {
            ConsoleUi.AfficherErreur(message);
        }

        // Affiche le message de fin.
        public void AfficherAuRevoir()
        {
            ConsoleUi.AnimerChargement("Fermeture d'ImmoGest", 350);
            ConsoleUi.AfficherSucces("À bientôt dans ImmoGest.");
        }
    }
}
