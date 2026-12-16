using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Services;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les informations sur les biens et affiche les résultats.
    public class BienView
    {
        private IBienService _service;
        public BienView(IBienService service) { _service = service; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Ajouter une maison  3. Ajouter un appartement");
            Console.WriteLine("4. Rechercher  5. Modifier  6. Supprimer  7. Consulter");
            int choix = SaisieConsole.LireEntier("Ton choix : ");

            if (choix == 1) AfficherListe(_service.ListerBiens());
            else if (choix == 2) SaisirAjoutMaison();
            else if (choix == 3) SaisirAjoutAppartement();
            else if (choix == 4) SaisirRecherche();
            else if (choix == 5) SaisirModification();
            else if (choix == 6)
            {
                _service.SupprimerBien(SaisieConsole.LireEntier("Identifiant du bien : "));
                Console.WriteLine("Bien supprimé.");
            }
            else if (choix == 7)
            {
                AfficherBien(_service.ConsulterBien(SaisieConsole.LireEntier("Identifiant du bien : ")));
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
            Maison maison = _service.AjouterMaison(adresse, description, loyer,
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
            Appartement appartement = _service.AjouterAppartement(adresse, description,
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
            AfficherListe(_service.RechercherBiens(type, adresse, statut));
        }

        private void SaisirModification()
        {
            int id = SaisieConsole.LireEntier("Identifiant du bien : ");
            BienImmobilier bien = _service.ConsulterBien(id);
            string adresse = SaisieConsole.LireTexte("Nouvelle adresse : ");
            string description = SaisieConsole.LireTexte("Nouvelle description : ");
            decimal loyer = SaisieConsole.LireDecimal("Nouveau loyer : ");
            if (bien is Maison)
            {
                int etages = SaisieConsole.LireEntier("Nombre d'étages : ");
                bool jardin = SaisieConsole.LireBooleen("La maison a-t-elle un jardin ?");
                AfficherBien(_service.ModifierMaison(id, adresse, description, loyer, etages, jardin));
            }
            else
            {
                int etage = SaisieConsole.LireEntier("Étage : ");
                bool ascenseur = SaisieConsole.LireBooleen("Y a-t-il un ascenseur ?");
                AfficherBien(_service.ModifierAppartement(id, adresse, description, loyer, etage, ascenseur));
            }
        }

        private void AfficherListe(List<BienImmobilier> biens)
        {
            foreach (BienImmobilier bien in biens) AfficherBien(bien);
            if (biens.Count == 0) Console.WriteLine("Aucun bien trouvé.");
        }

        private void AfficherBien(BienImmobilier bien)
        {
            Console.WriteLine(bien.Id + " - " + bien.GetType().Name + " - " + bien.Adresse +
                " - " + bien.Loyer + " FCFA - " + bien.Statut);
        }
    }
}
