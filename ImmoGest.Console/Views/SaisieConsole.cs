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
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("▶ ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(message);
            Console.ResetColor();
            return Console.ReadLine() ?? "";
        }

        // Demande un nombre entier et recommence si la saisie n'est pas valide.
        public static int LireEntier(string message)
        {
            int valeur;
            bool valide = false;

            do
            {
                string texte = LireTexte(message);
                valide = int.TryParse(texte, out valeur);

                if (!valide)
                {
                    Console.WriteLine("Saisis un nombre entier.");
                }
            }
            while (!valide);

            return valeur;
        }

        // Demande un montant et recommence si la saisie n'est pas valide.
        public static decimal LireDecimal(string message)
        {
            decimal valeur;
            bool valide = false;

            do
            {
                string texte = LireTexte(message);
                valide = decimal.TryParse(texte, NumberStyles.Number,
                    CultureInfo.CurrentCulture, out valeur);

                if (!valide)
                {
                    Console.WriteLine("Saisis un montant valide.");
                }
            }
            while (!valide);

            return valeur;
        }

        // Demande une date et recommence si la saisie n'est pas valide.
        public static DateTime LireDate(string message)
        {
            DateTime valeur;
            bool valide = false;

            do
            {
                string texte = LireTexte(message);
                valide = DateTime.TryParse(texte, out valeur);

                if (!valide)
                {
                    Console.WriteLine("Saisis une date valide, par exemple 25/12/2026.");
                }
            }
            while (!valide);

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
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Appuie sur Entrée pour continuer...");
            Console.ResetColor();
            Console.ReadLine();
        }
    }
}
