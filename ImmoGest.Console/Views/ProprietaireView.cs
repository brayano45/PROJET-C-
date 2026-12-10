using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les coordonnées des propriétaires et affiche leurs informations.
    public class ProprietaireView
    {
        private ProprietaireController _controller;
        public ProprietaireView(ProprietaireController controller) { _controller = controller; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Ajouter  3. Modifier  4. Supprimer");
            Console.WriteLine("5. Rechercher par nom  6. Consulter  7. Voir ses biens");
            int choix = SaisieConsole.LireEntier("Ton choix : ");
            if (choix == 1) AfficherListe(_controller.ListerProprietaires());
            else if (choix == 2) SaisirAjout();
            else if (choix == 3) SaisirModification();
            else if (choix == 4)
            {
                _controller.SupprimerProprietaire(SaisieConsole.LireEntier("Identifiant : "));
                Console.WriteLine("Propriétaire supprimé.");
            }
            else if (choix == 5)
            {
                AfficherListe(_controller.RechercherProprietaires(SaisieConsole.LireTexte("Nom : ")));
            }
            else if (choix == 6)
            {
                AfficherProprietaire(_controller.ConsulterProprietaire(SaisieConsole.LireEntier("Identifiant : ")));
            }
            else if (choix == 7)
            {
                int id = SaisieConsole.LireEntier("Identifiant du propriétaire : ");
                ConsoleUi.AnimerChargement("Chargement des biens du propriétaire");
                List<BienImmobilier> biens = _controller.ConsulterBiens(id);
                var lignes = new List<string[]>();
                foreach (BienImmobilier bien in biens)
                {
                    lignes.Add(new[] { bien.Id.ToString(), bien.GetType().Name, bien.Adresse, $"{bien.Loyer:N0} FCFA", bien.Statut.ToString() });
                }
                ConsoleUi.AfficherTableau($"Biens du propriétaire #{id}", new[] { "ID", "Type", "Adresse", "Loyer", "Statut" }, lignes);
            }
            SaisieConsole.AttendreEntree();
        }

        private void SaisirAjout()
        {
            string nom = SaisieConsole.LireTexte("Nom : ");
            string prenom = SaisieConsole.LireTexte("Prénom : ");
            string telephone = SaisieConsole.LireTexte("Téléphone : ");
            string email = SaisieConsole.LireTexte("Courriel : ");
            AfficherProprietaire(_controller.AjouterProprietaire(nom, prenom, telephone, email));
        }

        private void SaisirModification()
        {
            int id = SaisieConsole.LireEntier("Identifiant : ");
            string nom = SaisieConsole.LireTexte("Nom : ");
            string prenom = SaisieConsole.LireTexte("Prénom : ");
            string telephone = SaisieConsole.LireTexte("Téléphone : ");
            string email = SaisieConsole.LireTexte("Courriel : ");
            AfficherProprietaire(_controller.ModifierProprietaire(id, nom, prenom, telephone, email));
        }

        private void AfficherListe(List<Proprietaire> proprietaires)
        {
            ConsoleUi.AnimerChargement("Chargement des propriétaires");
            var lignes = new List<string[]>();
            foreach (Proprietaire p in proprietaires)
            {
                lignes.Add(new[] { p.Id.ToString(), $"{p.Prenom} {p.Nom}", p.Telephone, p.Email });
            }
            ConsoleUi.AfficherTableau("Liste des propriétaires", new[] { "ID", "Nom complet", "Téléphone", "Courriel" }, lignes);
        }

        private void AfficherProprietaire(Proprietaire proprietaire)
        {
            var lignes = new List<string[]>
            {
                new[] { proprietaire.Id.ToString(), $"{proprietaire.Prenom} {proprietaire.Nom}", proprietaire.Telephone, proprietaire.Email }
            };
            ConsoleUi.AfficherTableau("Détail du propriétaire", new[] { "ID", "Nom complet", "Téléphone", "Courriel" }, lignes);
        }
    }
}
