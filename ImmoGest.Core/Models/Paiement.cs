namespace GestionImmobiliereGroup3.Models
{
    // Un versement enregistré pour un contrat de location.
    public class Paiement
    {
        // Identifiant attribué au paiement.
        public int Id { get; }

        // Le contrat auquel ce paiement est rattaché.
        public ContratLocation Contrat { get; }

        // Somme versée par le locataire.
        public decimal Montant { get; }

        // Date à laquelle le paiement a été enregistré.
        public DateTime DatePaiement { get; }

        // Crée un paiement. Le service vérifie que le contrat existe et que le montant est positif.
        public Paiement(int id, ContratLocation contrat, decimal montant, DateTime datePaiement)
        {
            Id = id;
            Contrat = contrat;
            Montant = montant;
            DatePaiement = datePaiement;
        }

        // Indique si le montant versé est strictement supérieur à zéro.
        public bool EstMontantValide()
        {
            return Montant > 0;
        }
    }
}
