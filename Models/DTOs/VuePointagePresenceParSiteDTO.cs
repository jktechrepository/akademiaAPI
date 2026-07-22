using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.DTOs
{
    public class VuePointagePresenceParSiteDTO
    {
        // Présence
        public int IdPresence { get; set; }
        public DateTime? DateDuJour { get; set; }
        public TimeSpan? HeureArrivee { get; set; }
        public TimeSpan? HeureDepart { get; set; }
        public string? StatutPresence { get; set; }
        public string? Longitute { get; set; }
        public string? Latitude { get; set; }
        public DateTime? DateCreationPresence { get; set; }

        // Étudiant
        public int IdEtudiant { get; set; }
        public Guid ReferenceEtudiant { get; set; }
        public string? Prenom { get; set; }
        public string? Nom { get; set; }
        public string? Postnom { get; set; }
        public string? NomCompletFormat { get; set; }
        public string? Genre { get; set; }
        public DateTime? DateNaissance { get; set; }
        public int? Age { get; set; }
        public string? LieuNaissance { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Nationalite { get; set; }
        public string? Matricule { get; set; }
        public string? ProvinceEtudiant { get; set; }
        public string? VilleEtudiant { get; set; }
        public string? CommuneEtudiant { get; set; }
        public string? QuartierEtudiant { get; set; }
        public string? AvenueEtudiant { get; set; }
        public string? NumeroEtudiant { get; set; }
        public string? TelephoneEtudiant { get; set; }
        public string? EmailEtudiant { get; set; }
        public string? StatutEtudiant { get; set; }
        public DateTime? DateCreationEtudiant { get; set; }

        // Séance
        public int IdSeance { get; set; }
        public DateTime? DateSeance { get; set; }
        public TimeSpan? HeureDebut { get; set; }
        public TimeSpan? HeureFin { get; set; }
        public string? TypeSeance { get; set; }
        public string? Theme { get; set; }
        public DateTime? DateCreationSeance { get; set; }

        // Cours
        public int IdCours { get; set; }
        public string? NomCours { get; set; }
        public int? Ponderation { get; set; }
        public DateTime? DateCreationCours { get; set; }

        // Promotion
        public int IdPromotion { get; set; }
        public string? NomPromotion { get; set; }
        public string? DescriptionPromotion { get; set; }
        public DateTime? DateCreationPromotion { get; set; }

        // Faculté
        public int IdFaculte { get; set; }
        public string? NomFaculte { get; set; }
        public string? DescriptionFaculte { get; set; }
        public DateTime? DateCreationFaculte { get; set; }

        // Département
        public int IdDepartement { get; set; }
        public string? NomDepartement { get; set; }
        public DateTime? DateCreationDepartement { get; set; }

        // Option
        public int IdOption { get; set; }
        public string? NomOption { get; set; }
        public DateTime? DateCreationOption { get; set; }

        // Tuteur
        public int IdTuteur { get; set; }
        public string? NomTuteur { get; set; }
        public string? TelephoneTuteur { get; set; }
        public string? EmailTuteur { get; set; }
        public string? TelephoneRepresentant { get; set; }
        public string? StatutTuteur { get; set; }
        public DateTime? DateCreationTuteur { get; set; }

        // Horaire
        public int IdHoraire { get; set; }
        public string? NomVacation { get; set; }
        public DateTime? DateCreationHoraire { get; set; }

        // Site
        public int IdSite { get; set; }
        public string? NomSite { get; set; }
        public string? TypeSite { get; set; }
        public string? ProvinceSite { get; set; }
        public string? VilleSite { get; set; }
        public string? CommuneSite { get; set; }
        public DateTime? DateCreationSite { get; set; }
    }
}