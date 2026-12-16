using System;
using System.Collections.Generic;
using GestionImmobiliereGroup3.Services;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.ConsoleApp.Views
{
    // Demande les coordonnées des propriétaires et affiche leurs informations.
    public class ProprietaireView
    {
        private IProprietaireService _service;
        public ProprietaireView(IProprietaireService service) { _service = service; }

        public void AfficherMenu()
        {
            Console.WriteLine("1. Lister  2. Ajouter  3. Modifier  4. Supprimer");
            Console.WriteLine("5. Rechercher par nom  6. Consulter  7. Voir ses biens");
            int choix = SaisieConsole.LireEntier("Ton choix : ");
            if (choix == 1) AfficherListe(_service.ListerProprietaires());
            else if (choix == 2) SaisirAjout();
            else if (choix == 3) SaisirModification();
            else if (choix == 4)
            {
                _service.SupprimerProprietaire(SaisieConsole.LireEntier("Identifiant : "));
                Console.WriteLine("Propriétaire supprimé.");
            }
            else if (choix == 5)
            {
                AfficherListe(_service.RechercherProprietaires(SaisieConsole.LireTexte("Nom : ")));
            }
            else if (choix == 6)
            {
                AfficherProprietaire(_service.ConsulterProprietaire(SaisieConsole.LireEntier("Identifiant : ")));
            }
            else if (choix == 7)
            {
                int id = SaisieConsole.LireEntier("Identifiant du propriétaire : ");
                List<BienImmobilier> biens = _service.ConsulterBiens(id);
                foreach (BienImmobilier bien in biens)
                    Console.WriteLine(bien.Id + " - " + bien.GetType().Name + " - " + bien.Adresse);
            }
            SaisieConsole.AttendreEntree();
        }

        private void SaisirAjout()
        {
            string nom = SaisieConsole.LireTexte("Nom : ");
            string prenom = SaisieConsole.LireTexte("Prénom : ");
            string telephone = SaisieConsole.LireTexte("Téléphone : ");
            string email = SaisieConsole.LireTexte("Courriel : ");
            AfficherProprietaire(_service.AjouterProprietaire(nom, prenom, telephone, email));
        }

        private void SaisirModification()
        {
            int id = SaisieConsole.LireEntier("Identifiant : ");
            string nom = SaisieConsole.LireTexte("Nom : ");
            string prenom = SaisieConsole.LireTexte("Prénom : ");
            string telephone = SaisieConsole.LireTexte("Téléphone : ");
            string email = SaisieConsole.LireTexte("Courriel : ");
            AfficherProprietaire(_service.ModifierProprietaire(id, nom, prenom, telephone, email));
        }

        private void AfficherListe(List<Proprietaire> proprietaires)
        {
            foreach (Proprietaire proprietaire in proprietaires) AfficherProprietaire(proprietaire);
            if (proprietaires.Count == 0) Console.WriteLine("Aucun propriétaire trouvé.");
        }

        private void AfficherProprietaire(Proprietaire proprietaire)
        {
            Console.WriteLine(proprietaire.Id + " - " + proprietaire.Prenom + " " + proprietaire.Nom +
                " - " + proprietaire.Telephone + " - " + proprietaire.Email);
        }
    }
}
