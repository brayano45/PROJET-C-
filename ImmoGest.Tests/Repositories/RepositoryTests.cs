using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories.Implementations;
using Xunit;

namespace GestionImmobiliereGroup3.Tests.Repositories
{
    public class RepositoryTests
    {
        [Fact]
        public void BienRepositoryGenereDesIdentifiantsSuccessifs()
        {
            BienRepositoryImpl repository = new BienRepositoryImpl();
            Assert.Equal(1, repository.GenererId());
            Assert.Equal(2, repository.GenererId());
        }

        [Fact]
        public void BienRepositoryRechercheParTypeAdresseEtStatut()
        {
            BienRepositoryImpl repository = new BienRepositoryImpl();
            Proprietaire proprietaire = new Proprietaire(1, "Doe", "Jane", "600000000", "jane@example.com");
            Maison maison = new Maison(1, "Akwa Rue 1", "Maison", 100000, proprietaire, 1, true);
            Appartement appartement = new Appartement(2, "Bonaberi Rue 2", "Appartement", 80000,
                proprietaire, 2, true);
            appartement.MarquerOccupe();
            repository.Ajouter(maison);
            repository.Ajouter(appartement);
            Assert.Single(repository.Rechercher("Maison", null, StatutBien.Disponible));
            Assert.Single(repository.Rechercher(null, "Bonaberi", StatutBien.Occupe));
            Assert.Equal(2, repository.TrouverTous().Count);
        }

        [Fact]
        public void ContratRepositoryTrouveLesContratsParReferencesDirectes()
        {
            ContratRepositoryImpl repository = new ContratRepositoryImpl();
            Proprietaire proprietaire = new Proprietaire(1, "Doe", "Jane", "600000000", "jane@example.com");
            Locataire locataire = new Locataire(1, "Smith", "John", "699000000", "john@example.com");
            Maison maison = new Maison(1, "Akwa", "Maison", 100000, proprietaire, 1, false);
            ContratLocation contrat = new ContratLocation(1, maison, locataire,
                System.DateTime.Today, System.DateTime.Today.AddMonths(1), 100000);
            repository.Ajouter(contrat);
            Assert.Single(repository.TrouverParBien(maison.Id));
            Assert.Single(repository.TrouverParLocataire(locataire.Id));
            Assert.True(repository.ExisteContratActifPourBien(maison.Id));
        }
    }
}
