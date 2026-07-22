using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.DTOs
{
    public class EtudiantParSiteDTO
    {
        // �l�ve
        public int IdEtudiant { get; set; }
        public Guid ReferenceEtudiant { get; set; }
        public string? NomCompletEtudiant { get; set; }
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
        public string? Commentaire { get; set; }
        public bool Statut { get; set; }

        // Promotion
        public int? IdPromotion { get; set; }
        public string? NomPromotion { get; set; }

        // Faculte
        public int? IdFaculte { get; set; }
        public string? NomFaculte { get; set; }

        // Option
        public int? IdOption { get; set; }
        public string? NomOption { get; set; }

        // Tuteur
        public string? NomCompletTuteur { get; set; }
        public string? TelephoneTuteur { get; set; }

        // �cole
        public int? IdSite { get; set; }
        public string? NomSite { get; set; }
        public string? Slogan { get; set; }
        public string? Longitute { get; set; }
        public string? Latitude { get; set; }
        public string? Type { get; set; }
        public string? LogoUrl { get; set; }
        public string? TelephoneSite { get; set; }
        public string? EmailContact { get; set; }
        public string? SiteWeb { get; set; }
        //public int? CapaciteEtudiant { get; set; }
        //public int? NombreSalles { get; set; }
        public string? Description { get; set; }
        public string? ProvinceSite { get; set; }
        public string? VilleSite { get; set; }
        public string? CommuneSite { get; set; }
        public string? QuartierSite { get; set; }
        public string? AvenueSite { get; set; }
        public string? NumeroSite { get; set; }
    }
}
