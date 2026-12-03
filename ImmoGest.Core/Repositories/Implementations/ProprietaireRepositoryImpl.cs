using GestionImmobiliereGroup3.Repositories;
using System.Collections.Generic;
using System.Linq;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories.Implementations
{
    // Garde les propriétaires en mémoire pendant l'exécution de l'application.
    public class ProprietaireRepositoryImpl : IProprietaireRepository
    {
        private List<Proprietaire> _proprietaires;
        private int _dernierId;

        public ProprietaireRepositoryImpl()
        {
            _proprietaires = new List<Proprietaire>();
            _dernierId = 0;
        }

        // Incrémente le compteur et retourne le nouvel identifiant.
        public int GenererId()
        {
            _dernierId++;
            return _dernierId;
        }

        // Ajoute le propriétaire à la collection conservée par ce repository.
        public void Ajouter(Proprietaire proprietaire)
        {
            _proprietaires.Add(proprietaire);
        }

        // Retourne le propriétaire correspondant à l'identifiant, ou null s'il est absent.
        public Proprietaire? TrouverParId(int id)
        {
            return _proprietaires.FirstOrDefault(proprietaire => proprietaire.Id == id);
        }

        // Retourne tous les propriétaires de la liste.
        public List<Proprietaire> TrouverTous()
        {
            return _proprietaires;
        }

        // Retourne les propriétaires dont le nom contient le texte recherché.
        public List<Proprietaire> RechercherParNom(string nom)
        {
            List<Proprietaire> resultats = new List<Proprietaire>();

            foreach (Proprietaire proprietaire in _proprietaires)
            {
                if (proprietaire.Nom.Contains(nom))
                {
                    resultats.Add(proprietaire);
                }
            }

            return resultats;
        }

        // Vérifie si la collection contient un propriétaire avec cet identifiant.
        public bool Existe(int id)
        {
            return _proprietaires.Any(proprietaire => proprietaire.Id == id);
        }

        // Remplace le propriétaire qui a le même identifiant.
        public void Modifier(Proprietaire proprietaire)
        {
            for (int i = 0; i < _proprietaires.Count; i++)
            {
                if (_proprietaires[i].Id == proprietaire.Id)
                {
                    _proprietaires[i] = proprietaire;
                    return;
                }
            }
        }

        // Retire de la collection le propriétaire correspondant à l'identifiant.
        public void Supprimer(int id)
        {
            for (int i = _proprietaires.Count - 1; i >= 0; i--)
            {
                if (_proprietaires[i].Id == id)
                {
                    _proprietaires.RemoveAt(i);
                }
            }
        }
    }
}
