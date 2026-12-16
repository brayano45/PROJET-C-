using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Services;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les coordonnées des locataires et affiche leurs informations.
    public class LocataireView
    {
        private ILocataireService _service;
        public LocataireView(ILocataireService service) { _service = service; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Ajouter  3. Modifier  4. Supprimer");
            Console.WriteLine("5. Rechercher par nom  6. Consulter  7. Voir ses contrats");
            int choix = SaisieConsole.LireEntier("Ton choix : ");
            if (choix == 1) AfficherListe(_service.ListerLocataires());
            else if (choix == 2) SaisirAjout();
            else if (choix == 3) SaisirModification();
            else if (choix == 4)
            {
                _service.SupprimerLocataire(SaisieConsole.LireEntier("Identifiant : "));
                Console.WriteLine("Locataire supprimé.");
            }
            else if (choix == 5)
            {
                AfficherListe(_service.RechercherLocataires(SaisieConsole.LireTexte("Nom : ")));
            }
            else if (choix == 6)
            {
                AfficherLocataire(_service.ConsulterLocataire(SaisieConsole.LireEntier("Identifiant : ")));
            }
            else if (choix == 7)
            {
                int id = SaisieConsole.LireEntier("Identifiant du locataire : ");
                List<ContratLocation> contrats = _service.ConsulterContrats(id);
                foreach (ContratLocation contrat in contrats)
                    Console.WriteLine(contrat.Id + " - Bien " + contrat.Bien.Id + " - " + contrat.Statut);
            }
            SaisieConsole.AttendreEntree();
        }

        private void SaisirAjout()
        {
            string nom = SaisieConsole.LireTexte("Nom : ");
            string prenom = SaisieConsole.LireTexte("Prénom : ");
            string telephone = SaisieConsole.LireTexte("Téléphone : ");
            string email = SaisieConsole.LireTexte("Courriel : ");
            AfficherLocataire(_service.AjouterLocataire(nom, prenom, telephone, email));
        }

        private void SaisirModification()
        {
            int id = SaisieConsole.LireEntier("Identifiant : ");
            string nom = SaisieConsole.LireTexte("Nom : ");
            string prenom = SaisieConsole.LireTexte("Prénom : ");
            string telephone = SaisieConsole.LireTexte("Téléphone : ");
            string email = SaisieConsole.LireTexte("Courriel : ");
            AfficherLocataire(_service.ModifierLocataire(id, nom, prenom, telephone, email));
        }

        private void AfficherListe(List<Locataire> locataires)
        {
            foreach (Locataire locataire in locataires) AfficherLocataire(locataire);
            if (locataires.Count == 0) Console.WriteLine("Aucun locataire trouvé.");
        }

        private void AfficherLocataire(Locataire locataire)
        {
            Console.WriteLine(locataire.Id + " - " + locataire.Prenom + " " + locataire.Nom +
                " - " + locataire.Telephone + " - " + locataire.Email);
        }
    }
}
