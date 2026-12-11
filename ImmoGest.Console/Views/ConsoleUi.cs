using System;
using System.Collections.Generic;
using System.Threading;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    /// <summary>
    /// Provides red-themed console animations, banners, and formatted table rendering.
    /// </summary>
    public static class ConsoleUi
    {
        private static readonly string[] SpinnerFrames = { "|", "/", "-", "\\" };

        public static void AfficherBanniere(string titre, bool animer = false)
        {
            string texte = $"  {titre.ToUpperInvariant()}  ";
            int largeur = Math.Max(texte.Length + 8, 64);
            string bordure = new string('═', largeur);

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"╔{bordure}╗");
            Console.WriteLine($"║{new string(' ', largeur)}║");

            int paddingTotal = largeur - texte.Length;
            int padLeft = paddingTotal / 2;
            int padRight = paddingTotal - padLeft;
            string ligneCentre = new string(' ', padLeft) + texte + new string(' ', padRight);

            if (animer)
            {
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                foreach (char c in ligneCentre)
                {
                    Console.Write(c);
                    Thread.Sleep(8);
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("║");
            }
            else
            {
                Console.Write("║");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write(ligneCentre);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("║");
            }

            Console.WriteLine($"║{new string(' ', largeur)}║");
            Console.WriteLine($"╚{bordure}╝");
            Console.ResetColor();
        }

        public static void AnimerChargement(string message, int dureeMs = 400)
        {
            int intervalle = 60;
            int iterations = Math.Max(1, dureeMs / intervalle);

            Console.ForegroundColor = ConsoleColor.Red;
            for (int i = 0; i < iterations; i++)
            {
                string frame = SpinnerFrames[i % SpinnerFrames.Length];
                Console.Write($"\r[{frame}] {message}...");
                Thread.Sleep(intervalle);
            }

            Console.Write($"\r{new string(' ', message.Length + 10)}\r");
            Console.ResetColor();
        }

        public static void AfficherTableau(string titre, string[] entetes, List<string[]> lignes)
        {
            if (lignes.Count == 0)
            {
                AfficherAlerte($"Aucun élément trouvé pour : {titre}.");
                return;
            }

            int colonnes = entetes.Length;
            int[] largeurs = new int[colonnes];

            for (int c = 0; c < colonnes; c++)
            {
                largeurs[c] = entetes[c]?.Length ?? 0;
            }

            foreach (string[] ligne in lignes)
            {
                for (int c = 0; c < colonnes && c < ligne.Length; c++)
                {
                    int len = ligne[c]?.Length ?? 0;
                    if (len > largeurs[c])
                    {
                        largeurs[c] = len;
                    }
                }
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  ■ {titre.ToUpperInvariant()} ({lignes.Count})");
            Console.WriteLine(ConstruireLigneSeparateur(largeurs, '┌', '┬', '┐'));

            // Header row
            Console.Write("│");
            for (int c = 0; c < colonnes; c++)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($" {entetes[c].PadRight(largeurs[c])} ");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("│");
            }
            Console.WriteLine();

            Console.WriteLine(ConstruireLigneSeparateur(largeurs, '├', '┼', '┤'));

            // Data rows with subtle reveal animation
            for (int r = 0; r < lignes.Count; r++)
            {
                string[] ligne = lignes[r];
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("│");

                for (int c = 0; c < colonnes; c++)
                {
                    string valeur = c < ligne.Length ? (ligne[c] ?? string.Empty) : string.Empty;
                    Console.ForegroundColor = (r % 2 == 0) ? ConsoleColor.Gray : ConsoleColor.White;
                    Console.Write($" {valeur.PadRight(largeurs[c])} ");
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("│");
                }

                Console.WriteLine();
                Thread.Sleep(25);
            }

            Console.WriteLine(ConstruireLigneSeparateur(largeurs, '└', '┴', '┘'));
            Console.ResetColor();
        }

        public static void AfficherSucces(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("[✓] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void AfficherErreur(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Write("[✗] Erreur : ");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        public static void AfficherAlerte(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[!] {message}");
            Console.ResetColor();
        }

        public static void AfficherOptionMenu(string numero, string libelle)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"  [{numero}] ");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(libelle);
            Console.ResetColor();
        }

        private static string ConstruireLigneSeparateur(int[] largeurs, char gauche, char milieu, char droite)
        {
            string resultat = gauche.ToString();
            for (int c = 0; c < largeurs.Length; c++)
            {
                resultat += new string('─', largeurs[c] + 2);
                resultat += (c < largeurs.Length - 1) ? milieu.ToString() : droite.ToString();
            }
            return resultat;
        }
    }
}
