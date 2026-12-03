namespace GestionImmobiliereGroup3.Models
{
    // Regroupe les chiffres principaux de l'activité de l'agence.
    public class Statistiques
    {
        // Nombre de biens enregistrés.
        public int NombreTotalBiens { get; private set; }
        // Nombre de biens qui peuvent être loués.
        public int NombreBiensDisponibles { get; private set; }
        // Nombre de biens actuellement occupés.
        public int NombreBiensOccupes { get; private set; }
        // Nombre de propriétaires enregistrés.
        public int NombreProprietaires { get; private set; }
        // Nombre de locataires enregistrés.
        public int NombreLocataires { get; private set; }
        // Somme de tous les paiements enregistrés.
        public decimal MontantTotalPaiements { get; private set; }

        // Rassemble les valeurs calculées par le service des statistiques.
        public Statistiques(int nombreTotalBiens, int nombreBiensDisponibles,
            int nombreBiensOccupes, int nombreProprietaires,
            int nombreLocataires, decimal montantTotalPaiements)
        {
            NombreTotalBiens = nombreTotalBiens;
            NombreBiensDisponibles = nombreBiensDisponibles;
            NombreBiensOccupes = nombreBiensOccupes;
            NombreProprietaires = nombreProprietaires;
            NombreLocataires = nombreLocataires;
            MontantTotalPaiements = montantTotalPaiements;
        }
    }
}
