using GestionImmobiliereGroup3.Enums;
using System.Text.Json.Serialization;

namespace GestionImmobiliereGroup3.Models
{
    // Définit les informations communes à tous les biens gérés par l'agence.
    // Un bien concret est une maison ou un appartement.
    [JsonDerivedType(typeof(Maison))]
    [JsonDerivedType(typeof(Appartement))]
    public abstract class BienImmobilier
    {
        // Identifiant attribué au bien lors de sa création.
        public int Id { get; }

        // Adresse à laquelle se trouve le bien.
        public string Adresse { get; private set; }

        // Description utile à sa présentation aux locataires.
        public string Description { get; private set; }

        // Loyer mensuel demandé pour ce bien.
        public decimal Loyer { get; private set; }

        // État de disponibilité actuel du bien.
        public StatutBien Statut { get; private set; }

        // Le propriétaire auquel le bien est rattaché.
        public Proprietaire Proprietaire { get; }

        // Initialise les informations communes d'un bien. Les validations concernant
        // les identifiants, le propriétaire et les valeurs sont effectuées par les services.
        protected BienImmobilier(int id, string adresse, string description, decimal loyer, Proprietaire proprietaire)
        {
            Id = id;
            Adresse = adresse;
            Description = description;
            Loyer = loyer;
            Proprietaire = proprietaire;
            Statut = StatutBien.Disponible;
        }

        // Retourne vrai lorsque le bien peut être loué.
        public bool EstDisponible()
        {
            return Statut == StatutBien.Disponible;
        }

        // Indique que le bien est occupé par un contrat actif.
        public void MarquerOccupe()
        {
            Statut = StatutBien.Occupe;
        }

        // Rend le bien disponible après la fin ou la résiliation du contrat.
        public void MarquerDisponible()
        {
            Statut = StatutBien.Disponible;
        }

        // Remplace l'adresse, la description et le loyer du bien.
        public void ModifierInformations(string adresse, string description, decimal loyer)
        {
            Adresse = adresse;
            Description = description;
            Loyer = loyer;
        }
    }
}
