using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.ConsoleApp.Views;
using GestionImmobiliereGroup3.Repositories.Implementations;
using GestionImmobiliereGroup3.Services.Implementations;

namespace GestionImmobiliereGroup3.ConsoleApp
{
    // Prépare les données, les services et les menus de la Console.
    public class Application
    {
        public void Demarrer()
        {
            // Une seule liste en mémoire par repository, partagée par les services.
            ProprietaireRepositoryImpl proprietaires = new ProprietaireRepositoryImpl();
            BienRepositoryImpl biens = new BienRepositoryImpl(proprietaires);
            LocataireRepositoryImpl locataires = new LocataireRepositoryImpl();
            ContratRepositoryImpl contrats = new ContratRepositoryImpl(biens, locataires);
            PaiementRepositoryImpl paiements = new PaiementRepositoryImpl(contrats);

            // Chaque service reçoit les repositories dont il a besoin.
            BienServiceImpl bienService = new BienServiceImpl(biens, proprietaires, contrats);
            ProprietaireServiceImpl proprietaireService = new ProprietaireServiceImpl(proprietaires, biens);
            LocataireServiceImpl locataireService = new LocataireServiceImpl(locataires, contrats);
            ContratServiceImpl contratService = new ContratServiceImpl(contrats, biens, locataires);
            PaiementServiceImpl paiementService = new PaiementServiceImpl(paiements, contrats);
            StatistiqueServiceImpl statistiqueService = new StatistiqueServiceImpl(
                biens, proprietaires, locataires, paiements);

            // Chaque vue affiche une rubrique du menu.
            MenuView menuView = new MenuView();
            BienView bienView = new BienView(bienService);
            ProprietaireView proprietaireView = new ProprietaireView(proprietaireService);
            LocataireView locataireView = new LocataireView(locataireService);
            ContratView contratView = new ContratView(contratService);
            PaiementView paiementView = new PaiementView(paiementService);
            StatistiqueView statistiqueView = new StatistiqueView(statistiqueService);

            MenuController menu = new MenuController(menuView, bienView, proprietaireView,
                locataireView, contratView, paiementView, statistiqueView);

            menu.Demarrer();
        }
    }
}
