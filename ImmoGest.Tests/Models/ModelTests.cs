using System;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;
using Xunit;

namespace GestionImmobiliereGroup3.Tests.Models
{
    public class ModelTests
    {
        [Fact]
        public void BienEstDisponiblePuisPeutEtreOccupe()
        {
            Proprietaire proprietaire = new Proprietaire(1, "Doe", "Jane", "600000000", "jane@example.com");
            Maison maison = new Maison(1, "Akwa", "Maison", 100000, proprietaire, 1, true);
            Assert.True(maison.EstDisponible());
            maison.MarquerOccupe();
            Assert.Equal(StatutBien.Occupe, maison.Statut);
            maison.MarquerDisponible();
            Assert.Equal(StatutBien.Disponible, maison.Statut);
        }

        [Fact]
        public void ContratPeutEtreResilie()
        {
            Proprietaire proprietaire = new Proprietaire(1, "Doe", "Jane", "600000000", "jane@example.com");
            Locataire locataire = new Locataire(1, "Smith", "John", "699000000", "john@example.com");
            Maison maison = new Maison(1, "Akwa", "Maison", 100000, proprietaire, 1, false);
            ContratLocation contrat = new ContratLocation(1, maison, locataire,
                new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), 100000);
            Assert.True(contrat.EstActif());
            contrat.Resilier();
            Assert.Equal(StatutContrat.Resilie, contrat.Statut);
        }

        [Fact]
        public void PaiementVerifieQueLeMontantEstPositif()
        {
            Proprietaire proprietaire = new Proprietaire(1, "Doe", "Jane", "600000000", "jane@example.com");
            Locataire locataire = new Locataire(1, "Smith", "John", "699000000", "john@example.com");
            Maison maison = new Maison(1, "Akwa", "Maison", 100000, proprietaire, 1, false);
            ContratLocation contrat = new ContratLocation(1, maison, locataire,
                new DateTime(2026, 1, 1), new DateTime(2026, 12, 31), 100000);
            Paiement paiement = new Paiement(1, contrat, 50000, DateTime.Today);
            Paiement paiementNul = new Paiement(2, contrat, 0, DateTime.Today);
            Assert.True(paiement.EstMontantValide());
            Assert.False(paiementNul.EstMontantValide());
        }
    }
}
