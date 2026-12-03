using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Services
{
    // Décrit l'opération qui rassemble les statistiques de l'agence.
    public interface IStatistiqueService
    {
        // Retourne le nombre de biens, de propriétaires, de locataires et le total payé.
        Statistiques ConsulterStatistiques();
    }
}
