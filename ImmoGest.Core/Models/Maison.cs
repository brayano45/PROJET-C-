namespace GestionImmobiliereGroup3.Models
{
    // Un bien immobilier de type maison.
    public class Maison : BienImmobilier
    {
        // Nombre d'étages de la maison.
        public int NombreEtages { get; private set; }

        // Indique si la maison dispose d'un jardin.
        public bool AvecJardin { get; private set; }

        // Crée une maison avec ses informations générales et particulières.
        public Maison(int id, string adresse, string description, decimal loyer,
            Proprietaire proprietaire, int nombreEtages, bool avecJardin)
            : base(id, adresse, description, loyer, proprietaire)
        {
            NombreEtages = nombreEtages;
            AvecJardin = avecJardin;
        }

        // Met à jour les caractéristiques propres à la maison.
        public void ModifierCaracteristiques(int nombreEtages, bool avecJardin)
        {
            NombreEtages = nombreEtages;
            AvecJardin = avecJardin;
        }
    }
}
