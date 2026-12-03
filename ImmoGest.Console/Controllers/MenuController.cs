using System;
using GestionImmobiliereGroup3.ConsoleApp.Views;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Ouvre la vue correspondant au choix fait dans le menu principal.
    public class MenuController
    {
        private MenuView _menuView;
        private BienView _bienView;
        private ProprietaireView _proprietaireView;
        private LocataireView _locataireView;
        private ContratView _contratView;
        private PaiementView _paiementView;
        private StatistiqueView _statistiqueView;

        public MenuController(MenuView menuView, BienView bienView,
            ProprietaireView proprietaireView, LocataireView locataireView,
            ContratView contratView, PaiementView paiementView,
            StatistiqueView statistiqueView)
        {
            _menuView = menuView;
            _bienView = bienView;
            _proprietaireView = proprietaireView;
            _locataireView = locataireView;
            _contratView = contratView;
            _paiementView = paiementView;
            _statistiqueView = statistiqueView;
        }

        // Garde le menu ouvert jusqu'à ce que l'utilisateur choisisse de quitter.
        public void Demarrer()
        {
            bool continuer = true;

            while (continuer)
            {
                _menuView.AfficherMenuPrincipal();
                int choix = _menuView.LireChoix();

                try
                {
                    if (choix == 1) _bienView.AfficherMenu();
                    else if (choix == 2) _proprietaireView.AfficherMenu();
                    else if (choix == 3) _locataireView.AfficherMenu();
                    else if (choix == 4) _contratView.AfficherMenu();
                    else if (choix == 5) _paiementView.AfficherMenu();
                    else if (choix == 6) _statistiqueView.AfficherStatistiques();
                    else if (choix == 0) continuer = false;
                    else Console.WriteLine("Choix inconnu.");
                }
                catch (Exception exception)
                {
                    _menuView.AfficherErreur(exception.Message);
                    SaisieConsole.AttendreEntree();
                }
            }

            _menuView.AfficherAuRevoir();
        }
    }
}
