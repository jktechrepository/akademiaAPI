using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.DTOs
{
    public class VuePaiementsFraisParSiteDTO
    {
        // Paiement
        public int IdPaiement { get; set; }
        public DateTime? DatePaiement { get; set; }
        public double? Montant { get; set; }
        public string? Devise { get; set; }
        public string? ModePaiement { get; set; }
        public string? StatutPaiement { get; set; }
        public string? ReferenceTransaction { get; set; }
        public string? JustificatifUrl { get; set; }
        public string? CommentairePaiement { get; set; }
        public DateTime? DateEnregistrement { get; set; }
        public string? ReferencePaiemenet { get; set; }
        public DateTime? DateCreationPaiement { get; set; }

        // Étudiant
        public int IdEtudiant { get; set; }
        public Guid ReferenceEtudiant { get; set; }
        public string? Prenom { get; set; }
        public string? Nom { get; set; }
        public string? Postnom { get; set; }
        public string? NomCompletFormat { get; set; }
        public string? NomCompletOriginal { get; set; }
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

        // Frais
        public int IdFrais { get; set; }
        public string? LibelleFrais { get; set; }
        public double? MontantFrais { get; set; }
        public DateTime? DateEcheance { get; set; }
        public string? TypeFrais { get; set; }
        public string? StatutFrais { get; set; }
        public DateTime? DateCreationFrais { get; set; }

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
        public string? StatutTuteur { get; set; }
        public DateTime? DateCreationTuteur { get; set; }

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