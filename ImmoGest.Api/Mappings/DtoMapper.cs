using GestionImmobiliereGroup3.Models;
using GestionImmobiliereGroup3.Api.DTOs;

namespace GestionImmobiliereGroup3.Api.Mappings
{
    // Convertit les modèles métier en objets adaptés aux réponses HTTP.
    public static class DtoMapper
    {
        // Convertit une maison ou un appartement en DTO.
        public static BienResponseDto ToDto(BienImmobilier bien)
        {
            BienResponseDto dto = new BienResponseDto();
            dto.Id = bien.Id;
            dto.Type = bien.GetType().Name;
            dto.Adresse = bien.Adresse;
            dto.Description = bien.Description;
            dto.Loyer = bien.Loyer;
            dto.Statut = bien.Statut;
            dto.ProprietaireId = bien.Proprietaire.Id;

            if (bien.GetType() == typeof(Maison))
            {
                Maison maison = (Maison)bien;
                dto.NombreEtages = maison.NombreEtages;
                dto.AvecJardin = maison.AvecJardin;
            }

            if (bien.GetType() == typeof(Appartement))
            {
                Appartement appartement = (Appartement)bien;
                dto.Etage = appartement.Etage;
                dto.AvecAscenseur = appartement.AvecAscenseur;
            }

            return dto;
        }

        // Convertit un propriétaire en DTO.
        public static ProprietaireResponseDto ToDto(Proprietaire proprietaire)
        {
            ProprietaireResponseDto dto = new ProprietaireResponseDto();
            dto.Id = proprietaire.Id;
            dto.Nom = proprietaire.Nom;
            dto.Prenom = proprietaire.Prenom;
            dto.Telephone = proprietaire.Telephone;
            dto.Email = proprietaire.Email;
            return dto;
        }

        // Convertit un locataire en DTO.
        public static LocataireResponseDto ToDto(Locataire locataire)
        {
            LocataireResponseDto dto = new LocataireResponseDto();
            dto.Id = locataire.Id;
            dto.Nom = locataire.Nom;
            dto.Prenom = locataire.Prenom;
            dto.Telephone = locataire.Telephone;
            dto.Email = locataire.Email;
            return dto;
        }

        // Convertit un contrat en DTO sans exposer les objets liés.
        public static ContratResponseDto ToDto(ContratLocation contrat)
        {
            ContratResponseDto dto = new ContratResponseDto();
            dto.Id = contrat.Id;
            dto.BienId = contrat.Bien.Id;
            dto.LocataireId = contrat.Locataire.Id;
            dto.DateDebut = contrat.DateDebut;
            dto.DateFin = contrat.DateFin;
            dto.Loyer = contrat.Loyer;
            dto.Statut = contrat.Statut;
            return dto;
        }

        // Convertit un paiement en DTO sans exposer le contrat complet.
        public static PaiementResponseDto ToDto(Paiement paiement)
        {
            PaiementResponseDto dto = new PaiementResponseDto();
            dto.Id = paiement.Id;
            dto.ContratId = paiement.Contrat.Id;
            dto.Montant = paiement.Montant;
            dto.DatePaiement = paiement.DatePaiement;
            return dto;
        }

        // Convertit les statistiques métier en DTO.
        public static StatistiquesResponseDto ToDto(Statistiques statistiques)
        {
            StatistiquesResponseDto dto = new StatistiquesResponseDto();
            dto.NombreTotalBiens = statistiques.NombreTotalBiens;
            dto.NombreBiensDisponibles = statistiques.NombreBiensDisponibles;
            dto.NombreBiensOccupes = statistiques.NombreBiensOccupes;
            dto.NombreProprietaires = statistiques.NombreProprietaires;
            dto.NombreLocataires = statistiques.NombreLocataires;
            dto.MontantTotalPaiements = statistiques.MontantTotalPaiements;
            return dto;
        }
    }
}
