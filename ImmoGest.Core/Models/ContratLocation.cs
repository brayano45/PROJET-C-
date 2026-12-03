using GestionImmobiliereGroup3.Enums;

namespace GestionImmobiliereGroup3.Models
{
    // Représente la location d'un bien par un locataire pendant une période donnée.
    public class ContratLocation
    {
        // Identifiant du contrat.
        public int Id { get; }

        // Le bien concerné par le contrat.
        public BienImmobilier Bien { get; }

        // Le locataire signataire.
        public Locataire Locataire { get; }

        // Premier jour de validité du contrat.
        public DateTime DateDebut { get; }

        // Dernier jour prévu du contrat.
        public DateTime DateFin { get; }

        // Loyer mensuel prévu dans le contrat.
        public decimal Loyer { get; }

        // État actuel du contrat.
        public StatutContrat Statut { get; private set; }

        // Crée un contrat actif. La validité des dates, du loyer et des références
        // est contrôlée par la couche Service.
        public ContratLocation(int id, BienImmobilier bien, Locataire locataire,
            DateTime dateDebut, DateTime dateFin, decimal loyer)
        {
            Id = id;
            Bien = bien;
            Locataire = locataire;
            DateDebut = dateDebut;
            DateFin = dateFin;
            Loyer = loyer;
            Statut = StatutContrat.Actif;
        }

        // Retourne vrai lorsque le contrat a encore le statut actif.
        public bool EstActif()
        {
            return Statut == StatutContrat.Actif;
        }

        // Enregistre la résiliation anticipée du contrat.
        public void Resilier()
        {
            Statut = StatutContrat.Resilie;
        }

        // Enregistre la fin normale du contrat.
        public void Terminer()
        {
            Statut = StatutContrat.Termine;
        }
    }
}
