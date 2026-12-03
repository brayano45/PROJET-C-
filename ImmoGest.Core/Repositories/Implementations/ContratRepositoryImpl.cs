using GestionImmobiliereGroup3.Repositories;
using System.Collections.Generic;
using System.Linq;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories.Implementations
{
    // Garde les contrats en mémoire pendant l'exécution de l'application.
    public class ContratRepositoryImpl : IContratRepository
    {
        private List<ContratLocation> _contrats;
        private int _dernierId;

        public ContratRepositoryImpl()
        {
            _contrats = new List<ContratLocation>();
            _dernierId = 0;
        }

        // Incrémente le compteur et retourne le nouvel identifiant.
        public int GenererId()
        {
            _dernierId++;
            return _dernierId;
        }

        // Ajoute le contrat à la collection conservée par ce repository.
        public void Ajouter(ContratLocation contrat)
        {
            _contrats.Add(contrat);
        }

        // Retourne le contrat correspondant à l'identifiant, ou null s'il est absent.
        public ContratLocation? TrouverParId(int id)
        {
            return _contrats.FirstOrDefault(contrat => contrat.Id == id);
        }

        // Retourne tous les contrats de la liste.
        public List<ContratLocation> TrouverTous()
        {
            return _contrats;
        }

        // Retourne les contrats qui concernent le bien indiqué.
        public List<ContratLocation> TrouverParBien(int bienId)
        {
            List<ContratLocation> resultats = new List<ContratLocation>();

            foreach (ContratLocation contrat in _contrats)
            {
                if (contrat.Bien.Id == bienId)
                {
                    resultats.Add(contrat);
                }
            }

            return resultats;
        }

        // Retourne les contrats signés par le locataire indiqué.
        public List<ContratLocation> TrouverParLocataire(int locataireId)
        {
            List<ContratLocation> resultats = new List<ContratLocation>();

            foreach (ContratLocation contrat in _contrats)
            {
                if (contrat.Locataire.Id == locataireId)
                {
                    resultats.Add(contrat);
                }
            }

            return resultats;
        }

        // Vérifie si la collection contient un contrat avec cet identifiant.
        public bool Existe(int id)
        {
            return _contrats.Any(contrat => contrat.Id == id);
        }

        // Vérifie si le bien indiqué possède déjà un contrat actif.
        public bool ExisteContratActifPourBien(int bienId)
        {
            return _contrats.Any(contrat =>
                contrat.Bien.Id == bienId &&
                contrat.Statut == StatutContrat.Actif);
        }

        // Remplace le contrat qui a le même identifiant.
        public void Modifier(ContratLocation contrat)
        {
            for (int i = 0; i < _contrats.Count; i++)
            {
                if (_contrats[i].Id == contrat.Id)
                {
                    _contrats[i] = contrat;
                    return;
                }
            }
        }
    }
}
