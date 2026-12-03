namespace GestionImmobiliereGroup3.Models
{
    // Un bien immobilier de type appartement.
    public class Appartement : BienImmobilier
    {
        // Étage auquel se trouve l'appartement.
        public int Etage { get; private set; }

        // Indique si l'immeuble dispose d'un ascenseur.
        public bool AvecAscenseur { get; private set; }

        // Crée un appartement avec ses informations générales et particulières.
        public Appartement(int id, string adresse, string description, decimal loyer,
            Proprietaire proprietaire, int etage, bool avecAscenseur)
            : base(id, adresse, description, loyer, proprietaire)
        {
            Etage = etage;
            AvecAscenseur = avecAscenseur;
        }

        // Met à jour les caractéristiques propres à l'appartement.
        public void ModifierCaracteristiques(int etage, bool avecAscenseur)
        {
            Etage = etage;
            AvecAscenseur = avecAscenseur;
        }
    }
}
