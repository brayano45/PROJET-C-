using GestionImmobiliereGroup3.Repositories;
using System.Collections.Generic;
using System.Linq;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories.Implementations
{
    // Garde les locataires en mémoire pendant l'exécution de l'application.
    public class LocataireRepositoryImpl : ILocataireRepository
    {
        private List<Locataire> _locataires;
        private int _dernierId;

        public LocataireRepositoryImpl()
        {
            _locataires = new List<Locataire>();
            _dernierId = 0;

            Ajouter(new Locataire(GenererId(), "Nana", "Alice", "670000001", "alice@example.com"));
            Ajouter(new Locataire(GenererId(), "Fouda", "Jean", "670000002", "jean@example.com"));
            Ajouter(new Locataire(GenererId(), "Meka", "Sophie", "670000003", "sophie@example.com"));
            Ajouter(new Locataire(GenererId(), "Talla", "Eric", "670000004", "eric@example.com"));
            Ajouter(new Locataire(GenererId(), "Etoa", "Julie", "670000005", "julie@example.com"));
        }

        // Incrémente le compteur et retourne le nouvel identifiant.
        public int GenererId()
        {
            _dernierId++;
            return _dernierId;
        }

        // Ajoute le locataire à la collection conservée par ce repository.
        public void Ajouter(Locataire locataire)
        {
            _locataires.Add(locataire);
        }

        // Retourne le locataire correspondant à l'identifiant, ou null s'il est absent.
        public Locataire? TrouverParId(int id)
        {
            return _locataires.FirstOrDefault(locataire => locataire.Id == id);
        }

        // Retourne tous les locataires de la liste.
        public List<Locataire> TrouverTous()
        {
            return _locataires;
        }

        // Retourne les locataires dont le nom contient le texte recherché.
        public List<Locataire> RechercherParNom(string nom)
        {
            List<Locataire> resultats = new List<Locataire>();

            foreach (Locataire locataire in _locataires)
            {
                if (locataire.Nom.Contains(nom))
                {
                    resultats.Add(locataire);
                }
            }

            return resultats;
        }

        // Vérifie si la collection contient un locataire avec cet identifiant.
        public bool Existe(int id)
        {
            return _locataires.Any(locataire => locataire.Id == id);
        }

        // Remplace le locataire qui a le même identifiant.
        public void Modifier(Locataire locataire)
        {
            for (int i = 0; i < _locataires.Count; i++)
            {
                if (_locataires[i].Id == locataire.Id)
                {
                    _locataires[i] = locataire;
                    return;
                }
            }
        }

        // Retire de la collection le locataire correspondant à l'identifiant.
        public void Supprimer(int id)
        {
            for (int i = _locataires.Count - 1; i >= 0; i--)
            {
                if (_locataires[i].Id == id)
                {
                    _locataires.RemoveAt(i);
                }
            }
        }
    }
}
