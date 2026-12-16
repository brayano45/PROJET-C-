using System;
using System.Globalization;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Regroupe les lectures clavier les plus utilisées dans les menus.
    public static class SaisieConsole
    {
        // Demande un texte à l'utilisateur.
        public static string LireTexte(string message)
        {
            Console.Write(message);
            return Console.ReadLine() ?? "";
        }

        // Demande un nombre entier et recommence si la saisie n'est pas valide.
        public static int LireEntier(string message)
        {
            int valeur;
            while (!int.TryParse(LireTexte(message), out valeur))
            {
                Console.WriteLine("Saisis un nombre entier.");
            }
            return valeur;
        }

        // Demande un montant et recommence si la saisie n'est pas valide.
        public static decimal LireDecimal(string message)
        {
            decimal valeur;
            while (!decimal.TryParse(LireTexte(message), out valeur))
            {
                Console.WriteLine("Saisis un montant valide.");
            }
            return valeur;
        }

        // Utilise le format français affiché dans les menus.
        public static DateTime LireDate(string message)
        {
            DateTime valeur;
            while (!DateTime.TryParseExact(LireTexte(message), "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out valeur))
            {
                Console.WriteLine("Saisis une date au format jj/mm/aaaa, par exemple 25/12/2026.");
            }
            return valeur;
        }

        // Demande une réponse oui ou non.
        public static bool LireBooleen(string message)
        {
            string reponse = LireTexte(message + " (o/n) ");
            return reponse.ToLower() == "o";
        }

        // Attend que l'utilisateur appuie sur Entrée.
        public static void AttendreEntree()
        {
            Console.WriteLine();
            Console.WriteLine("Appuie sur Entrée pour continuer.");
            Console.ReadLine();
        }
    }
}
