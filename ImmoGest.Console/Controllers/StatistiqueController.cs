using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Services;

namespace GestionImmobiliereGroup3.ConsoleApp.Controllers
{
    // Demande au service les statistiques à afficher.
    public class StatistiqueController
    {
        private IStatistiqueService _service;
        public StatistiqueController(IStatistiqueService service) { _service = service; }
        // Retourne les statistiques de l’agence.
        public Statistiques ConsulterStatistiques() { return _service.ConsulterStatistiques(); }
    }
}
