using GestionImmobiliereGroup3.Repositories;
using System.Collections.Generic;
using System.Linq;
using GestionImmobiliereGroup3.Enums;
using GestionImmobiliereGroup3.Models;

namespace GestionImmobiliereGroup3.Repositories.Implementations
{
    // Garde les biens en mémoire pendant l'exécution de l'application.
    public class BienRepositoryImpl : IBienRepository
    {
        private List<BienImmobilier> _biens;
        private int _dernierId;

        public BienRepositoryImpl(IProprietaireRepository proprietaireRepository)
        {
            _biens = new List<BienImmobilier>();
            _dernierId = 0;

            // Les biens référencent les propriétaires du même repository.
            Proprietaire paul = proprietaireRepository.TrouverParId(1)!;
            Proprietaire marie = proprietaireRepository.TrouverParId(2)!;
            Proprietaire luc = proprietaireRepository.TrouverParId(3)!;
            Proprietaire anne = proprietaireRepository.TrouverParId(4)!;

            Ajouter(new Appartement(GenererId(), "Akwa, Douala", "Studio", 50000, paul, 1, false));
            Ajouter(new Appartement(GenererId(), "Bonamoussadi, Douala", "Deux pièces", 85000, paul, 2, false));
            Ajouter(new Appartement(GenererId(), "Makepe, Douala", "Trois pièces", 120000, paul, 3, true));
            Ajouter(new Appartement(GenererId(), "Bastos, Yaoundé", "Appartement meublé", 180000, marie, 2, true));
            Ajouter(new Appartement(GenererId(), "Mvan, Yaoundé", "Studio", 45000, luc, 0, false));
            Ajouter(new Appartement(GenererId(), "Essos, Yaoundé", "Deux chambres", 90000, anne, 1, false));

            Ajouter(new Maison(GenererId(), "Logpom, Douala", "Maison familiale", 150000, paul, 1, true));
            Ajouter(new Maison(GenererId(), "Bonaberi, Douala", "Maison de plain-pied", 100000, paul, 0, false));
            Ajouter(new Maison(GenererId(), "Odza, Yaoundé", "Villa avec jardin", 250000, marie, 1, true));
            Ajouter(new Maison(GenererId(), "Nkoabang, Yaoundé", "Maison de trois chambres", 130000, luc, 0, true));
            Ajouter(new Maison(GenererId(), "Kribi centre", "Maison proche de la plage", 200000, anne, 1, true));
        }

        // Incrémente le compteur et retourne le nouvel identifiant.
        public int GenererId()
        {
            _dernierId++;
            return _dernierId;
        }

        // Ajoute le bien à la collection conservée par ce repository.
        public void Ajouter(BienImmobilier bien)
        {
            _biens.Add(bien);
        }

        // Retourne le bien correspondant à l'identifiant, ou null s'il est absent.
        public BienImmobilier? TrouverParId(int id)
        {
            return _biens.FirstOrDefault(bien => bien.Id == id);
        }

        // Retourne tous les biens de la liste.
        public List<BienImmobilier> TrouverTous()
        {
            return _biens;
        }

        // Retourne les biens qui correspondent aux critères renseignés.
        // type peut être "Maison" ou "Appartement". Les critères peuvent être combinés.
        public List<BienImmobilier> Rechercher(
            string? type = null,
            string? adresse = null,
            StatutBien? statut = null)
        {
            // Cette liste recevra les biens qui correspondent à la recherche.
            List<BienImmobilier> resultats = new List<BienImmobilier>();

            // On examine chaque bien de la collection.
            foreach (BienImmobilier bien in _biens)
            {
                // Si aucun type n'est demandé, tous les types conviennent.
                // Sinon, le type demandé doit correspondre à la classe du bien :
                // "Maison" ou "Appartement".
                bool correspondAuType =
                    type == null || type == "" || bien.GetType().Name == type;

                // Si aucune adresse n'est indiquée, toutes les adresses conviennent.
                // Sinon, l'adresse du bien doit contenir le texte recherché.
                bool correspondALAdresse =
                    adresse == null || adresse == "" || bien.Adresse.Contains(adresse);

                // Si aucun statut n'est demandé, tous les statuts conviennent.
                // Sinon, le statut du bien doit correspondre au statut demandé.
                bool correspondAuStatut =
                    !statut.HasValue || bien.Statut == statut.Value;

                // On ajoute le bien seulement si les trois critères correspondent.
                if (correspondAuType && correspondALAdresse && correspondAuStatut)
                {
                    resultats.Add(bien);
                }
            }

            // On retourne la liste des biens trouvés. Elle peut être vide.
            return resultats;
        }

        // Retourne les biens rattachés au propriétaire indiqué.
        public List<BienImmobilier> TrouverParProprietaire(int proprietaireId)
        {
            List<BienImmobilier> resultats = new List<BienImmobilier>();

            foreach (BienImmobilier bien in _biens)
            {
                if (bien.Proprietaire.Id == proprietaireId)
                {
                    resultats.Add(bien);
                }
            }

            return resultats;
        }

        // Vérifie si la collection contient un bien avec cet identifiant.
        public bool Existe(int id)
        {
            return _biens.Any(bien => bien.Id == id);
        }

        // Remplace le bien qui a le même identifiant.
        public void Modifier(BienImmobilier bien)
        {
            for (int i = 0; i < _biens.Count; i++)
            {
                if (_biens[i].Id == bien.Id)
                {
                    _biens[i] = bien;
                    return;
                }
            }
        }

        // Retire de la collection le bien correspondant à l'identifiant.
        public void Supprimer(int id)
        {
            for (int i = _biens.Count - 1; i >= 0; i--)
            {
                if (_biens[i].Id == id)
                {
                    _biens.RemoveAt(i);
                }
            }
        }

        // Marque le bien comme occupé s'il existe dans la collection.
        public void MarquerOccupe(int id)
        {
            BienImmobilier? bien = TrouverParId(id);

            if (bien != null)
            {
                bien.MarquerOccupe();
            }
        }

        // Marque le bien comme disponible s'il existe dans la collection.
        public void MarquerDisponible(int id)
        {
            BienImmobilier? bien = TrouverParId(id);

            if (bien != null)
            {
                bien.MarquerDisponible();
            }
        }
    }
}
