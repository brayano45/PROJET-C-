using System;
using GestionImmobiliereGroup3.Exceptions;
using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Repositories.Implementations;
using GestionImmobiliereGroup3.Services.Implementations;
using Xunit;

namespace GestionImmobiliereGroup3.Tests.Services
{
    public class ServiceTests
    {
        private ProprietaireRepositoryImpl _proprietaireRepository = new ProprietaireRepositoryImpl();
        private LocataireRepositoryImpl _locataireRepository = new LocataireRepositoryImpl();
        private BienRepositoryImpl _bienRepository = new BienRepositoryImpl();
        private ContratRepositoryImpl _contratRepository = new ContratRepositoryImpl();
        private PaiementRepositoryImpl _paiementRepository = new PaiementRepositoryImpl();
        private ProprietaireServiceImpl _proprietaireService;
        private LocataireServiceImpl _locataireService;
        private BienServiceImpl _bienService;
        private ContratServiceImpl _contratService;
        private PaiementServiceImpl _paiementService;

        public ServiceTests()
        {
            _proprietaireService = new ProprietaireServiceImpl(_proprietaireRepository, _bienRepository);
            _locataireService = new LocataireServiceImpl(_locataireRepository, _contratRepository);
            _bienService = new BienServiceImpl(_bienRepository, _proprietaireRepository, _contratRepository);
            _contratService = new ContratServiceImpl(_contratRepository, _bienRepository, _locataireRepository);
            _paiementService = new PaiementServiceImpl(_paiementRepository, _contratRepository);
        }

        [Fact]
        public void AjouterBienAvecProprietaireInexistantEchoue()
        {
            Assert.Throws<NotFoundException>(() =>
                _bienService.AjouterMaison("Akwa", "Maison", 100000, 55, 1, false));
        }

        [Fact]
        public void AjouterBienAvecLoyerNulEchoue()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Assert.Throws<ValidationException>(() =>
                _bienService.AjouterMaison("Akwa", "Maison", 0, proprietaire.Id, 1, false));
        }

        [Fact]
        public void CreerContratVerifieLeBienEtLeLocataire()
        {
            Assert.Throws<NotFoundException>(() => _contratService.CreerContrat(
                50, 50, DateTime.Today, DateTime.Today.AddMonths(1), 100000));
            Proprietaire proprietaire = AjouterProprietaire();
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            Assert.Throws<NotFoundException>(() => _contratService.CreerContrat(
                maison.Id, 50, DateTime.Today, DateTime.Today.AddMonths(1), 100000));
        }

        [Fact]
        public void CreerContratRefuseUnBienDejaOccupe()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire1 = AjouterLocataire("One");
            Locataire locataire2 = AjouterLocataire("Two");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            _contratService.CreerContrat(maison.Id, locataire1.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);
            Assert.Throws<BusinessRuleException>(() => _contratService.CreerContrat(
                maison.Id, locataire2.Id, DateTime.Today, DateTime.Today.AddMonths(1), 100000));
        }

        [Fact]
        public void CreerContratRefuseDesDatesDansLeMauvaisOrdre()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            Assert.Throws<ValidationException>(() => _contratService.CreerContrat(
                maison.Id, locataire.Id, DateTime.Today, DateTime.Today, 100000));
        }

        [Fact]
        public void ResilierContratRendLeBienDisponible()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            ContratLocation contrat = _contratService.CreerContrat(maison.Id, locataire.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);
            _contratService.ResilierContrat(contrat.Id);
            Assert.True(_bienService.EstDisponible(maison.Id));
            Assert.Equal(GestionImmobiliereGroup3.Enums.StatutContrat.Resilie,
                _contratService.ConsulterContrat(contrat.Id).Statut);
        }

        [Fact]
        public void BienReferenceParUnContratNePeutPasEtreSupprime()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            _contratService.CreerContrat(maison.Id, locataire.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);
            Assert.Throws<BusinessRuleException>(() => _bienService.SupprimerBien(maison.Id));
        }

        [Fact]
        public void EnregistrerPaiementVerifieMontantEtStatutContrat()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            ContratLocation contrat = _contratService.CreerContrat(maison.Id, locataire.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);
            Assert.Throws<ValidationException>(() =>
                _paiementService.EnregistrerPaiement(contrat.Id, 0, DateTime.Today));
            _paiementService.EnregistrerPaiement(contrat.Id, 50000, DateTime.Today);
            Assert.Equal(50000, _paiementService.CalculerTotalContrat(contrat.Id));
            _contratService.ResilierContrat(contrat.Id);
            Assert.Throws<BusinessRuleException>(() =>
                _paiementService.EnregistrerPaiement(contrat.Id, 50000, DateTime.Today));
        }

        [Fact]
        public void ProprietaireEtLocataireReferencesNePeuventPasEtreSupprimes()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            _contratService.CreerContrat(maison.Id, locataire.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);
            Assert.Throws<BusinessRuleException>(() => _proprietaireService.SupprimerProprietaire(proprietaire.Id));
            Assert.Throws<BusinessRuleException>(() => _locataireService.SupprimerLocataire(locataire.Id));
        }


        [Fact]
        public void EnregistrerPaiementAvecContratInexistantEchoue()
        {
            Assert.Throws<NotFoundException>(() =>
                _paiementService.EnregistrerPaiement(50, 50000, DateTime.Today));
        }

        [Fact]
        public void CloturerContratRendLeBienDisponible()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            ContratLocation contrat = _contratService.CreerContrat(maison.Id, locataire.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);

            _contratService.CloturerContrat(contrat.Id);

            Assert.True(_bienService.EstDisponible(maison.Id));
            Assert.Equal(GestionImmobiliereGroup3.Enums.StatutContrat.Termine,
                _contratService.ConsulterContrat(contrat.Id).Statut);
        }

        [Fact]
        public void StatistiquesRetournentLesComptesEtLeTotal()
        {
            Proprietaire proprietaire = AjouterProprietaire();
            Locataire locataire = AjouterLocataire("One");
            Maison maison = _bienService.AjouterMaison("Akwa", "Maison", 100000,
                proprietaire.Id, 1, false);
            ContratLocation contrat = _contratService.CreerContrat(maison.Id, locataire.Id,
                DateTime.Today, DateTime.Today.AddMonths(1), 100000);
            _paiementService.EnregistrerPaiement(contrat.Id, 25000, DateTime.Today);
            StatistiqueServiceImpl service = new StatistiqueServiceImpl(_bienRepository,
                _proprietaireRepository, _locataireRepository, _paiementRepository);
            Statistiques statistiques = service.ConsulterStatistiques();
            Assert.Equal(1, statistiques.NombreTotalBiens);
            Assert.Equal(0, statistiques.NombreBiensDisponibles);
            Assert.Equal(1, statistiques.NombreBiensOccupes);
            Assert.Equal(1, statistiques.NombreProprietaires);
            Assert.Equal(1, statistiques.NombreLocataires);
            Assert.Equal(25000, statistiques.MontantTotalPaiements);
        }

        private Proprietaire AjouterProprietaire()
        {
            return _proprietaireService.AjouterProprietaire(
                "Doe", "Jane", "600000000", "jane@example.com");
        }

        private Locataire AjouterLocataire(string nom)
        {
            return _locataireService.AjouterLocataire(
                nom, "John", "699000000", "john@example.com");
        }
    }
}
