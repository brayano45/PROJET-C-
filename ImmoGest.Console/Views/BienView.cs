using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les informations sur les biens et affiche les résultats.
    public class BienView
    {
        private BienController _controller;
        public BienView(BienController controller) { _controller = controller; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Ajouter une maison  3. Ajouter un appartement");
            Console.WriteLine("4. Rechercher  5. Modifier  6. Supprimer  7. Consulter");
            int choix = SaisieConsole.LireEntier("Ton choix : ");

            if (choix == 1) AfficherListe(_controller.ListerBiens());
            else if (choix == 2) SaisirAjoutMaison();
            else if (choix == 3) SaisirAjoutAppartement();
            else if (choix == 4) SaisirRecherche();
            else if (choix == 5) SaisirModification();
            else if (choix == 6)
            {
                _controller.SupprimerBien(SaisieConsole.LireEntier("Identifiant du bien : "));
                Console.WriteLine("Bien supprimé.");
            }
            else if (choix == 7)
            {
                AfficherBien(_controller.ConsulterBien(SaisieConsole.LireEntier("Identifiant du bien : ")));
            }
            SaisieConsole.AttendreEntree();
        }

        private void SaisirAjoutMaison()
        {
            string adresse = SaisieConsole.LireTexte("Adresse : ");
            string description = SaisieConsole.LireTexte("Description : ");
            decimal loyer = SaisieConsole.LireDecimal("Loyer mensuel : ");
            int proprietaireId = SaisieConsole.LireEntier("Identifiant du propriétaire : ");
            int nombreEtages = SaisieConsole.LireEntier("Nombre d'étages : ");
            bool jardin = SaisieConsole.LireBooleen("La maison a-t-elle un jardin ?");
            Maison maison = _controller.AjouterMaison(adresse, description, loyer,
                proprietaireId, nombreEtages, jardin);
            Console.WriteLine("Maison ajoutée. Identifiant : " + maison.Id);
        }

        private void SaisirAjoutAppartement()
        {
            string adresse = SaisieConsole.LireTexte("Adresse : ");
            string description = SaisieConsole.LireTexte("Description : ");
            decimal loyer = SaisieConsole.LireDecimal("Loyer mensuel : ");
            int proprietaireId = SaisieConsole.LireEntier("Identifiant du propriétaire : ");
            int etage = SaisieConsole.LireEntier("Étage : ");
            bool ascenseur = SaisieConsole.LireBooleen("Y a-t-il un ascenseur ?");
            Appartement appartement = _controller.AjouterAppartement(adresse, description,
                loyer, proprietaireId, etage, ascenseur);
            Console.WriteLine("Appartement ajouté. Identifiant : " + appartement.Id);
        }

        private void SaisirRecherche()
        {
            string type = SaisieConsole.LireTexte("Type (Maison/Appartement, vide pour ignorer) : ");
            string adresse = SaisieConsole.LireTexte("Adresse à rechercher : ");
            string texteStatut = SaisieConsole.LireTexte("Statut (Disponible/Occupe, vide pour ignorer) : ");
            StatutBien? statut = null;
            if (texteStatut == "Disponible") statut = StatutBien.Disponible;
            if (texteStatut == "Occupe") statut = StatutBien.Occupe;
            AfficherListe(_controller.RechercherBiens(type, adresse, statut));
        }

        private void SaisirModification()
        {
            int id = SaisieConsole.LireEntier("Identifiant du bien : ");
            BienImmobilier bien = _controller.ConsulterBien(id);
            string adresse = SaisieConsole.LireTexte("Nouvelle adresse : ");
            string description = SaisieConsole.LireTexte("Nouvelle description : ");
            decimal loyer = SaisieConsole.LireDecimal("Nouveau loyer : ");
            if (bien.GetType() == typeof(Maison))
            {
                int etages = SaisieConsole.LireEntier("Nombre d'étages : ");
                bool jardin = SaisieConsole.LireBooleen("La maison a-t-elle un jardin ?");
                AfficherBien(_controller.ModifierMaison(id, adresse, description, loyer, etages, jardin));
            }
            else
            {
                int etage = SaisieConsole.LireEntier("Étage : ");
                bool ascenseur = SaisieConsole.LireBooleen("Y a-t-il un ascenseur ?");
                AfficherBien(_controller.ModifierAppartement(id, adresse, description, loyer, etage, ascenseur));
            }
        }

        private void AfficherListe(List<BienImmobilier> biens)
        {
            ConsoleUi.AnimerChargement("Chargement des biens");
            var lignes = new List<string[]>();
            foreach (BienImmobilier bien in biens)
            {
                lignes.Add(new[]
                {
                    bien.Id.ToString(),
                    bien.GetType().Name,
                    bien.Adresse,
                    $"{bien.Loyer:N0} FCFA",
                    bien.Statut.ToString()
                });
            }

            ConsoleUi.AfficherTableau("Liste des biens", new[] { "ID", "Type", "Adresse", "Loyer", "Statut" }, lignes);
        }

        private void AfficherBien(BienImmobilier bien)
        {
            var lignes = new List<string[]>
            {
                new[]
                {
                    bien.Id.ToString(),
                    bien.GetType().Name,
                    bien.Adresse,
                    $"{bien.Loyer:N0} FCFA",
                    bien.Statut.ToString()
                }
            };
            ConsoleUi.AfficherTableau("Détail du bien", new[] { "ID", "Type", "Adresse", "Loyer", "Statut" }, lignes);
        }
    }
}
