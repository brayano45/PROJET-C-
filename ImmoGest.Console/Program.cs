using GestionImmobiliereGroup3.ConsoleApp.Controllers;
using GestionImmobiliereGroup3.ConsoleApp.Views;
using GestionImmobiliereGroup3.DependencyInjection;
using GestionImmobiliereGroup3.Services;
using Microsoft.Extensions.DependencyInjection;

ServiceCollection services = new ServiceCollection();
services.AddImmoGest();
ServiceProvider provider = services.BuildServiceProvider();

BienController bienController = new BienController(provider.GetRequiredService<IBienService>());
ProprietaireController proprietaireController = new ProprietaireController(
    provider.GetRequiredService<IProprietaireService>());
LocataireController locataireController = new LocataireController(
    provider.GetRequiredService<ILocataireService>());
ContratController contratController = new ContratController(
    provider.GetRequiredService<IContratService>());
PaiementController paiementController = new PaiementController(
    provider.GetRequiredService<IPaiementService>());
StatistiqueController statistiqueController = new StatistiqueController(
    provider.GetRequiredService<IStatistiqueService>());

MenuController menu = new MenuController(
    new MenuView(),
    new BienView(bienController),
    new ProprietaireView(proprietaireController),
    new LocataireView(locataireController),
    new ContratView(contratController),
    new PaiementView(paiementController),
    new StatistiqueView(statistiqueController));

menu.Demarrer();
