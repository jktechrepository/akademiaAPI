using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.DTOs
{
    public class CreateInscriptionDto
    {
        // Données de l'inscription
        [Required]
        public string Type { get; set; } // "Inscription" ou "Réinscription"
        
        [Required]
        public int IdSite { get; set; }
        
        [Required]
        public int IdPromotion { get; set; }
        
        [Required]
        public int IdAnneeAccademique { get; set; }
        
        [Required]
        public DateTime DateInscription { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string StatutInscription { get; set; } = "En attente";

        // Données de l'élève
        [Required]
        public string NomEtudiant { get; set; }
        
        [Required]
        public string PostnomEtudiant { get; set; }
        
        [Required]
        public string PrenomEtudiant { get; set; }
        public string? PhotoEtudiantUrl { get; set; }
        public string? MatriculeEtudiant { get; set; }
        public string? EmailEtudiant { get; set; }

        [Required]
        public string GenreEtudiant { get; set; }
        
        [Required]
        public DateTime DateNaissanceEtudiant { get; set; }
        
        [Required]
        public string LieuNaissanceEtudiant { get; set; }
        
        [Required]
        public string NationaliteEtudiant { get; set; }
        public string? ProvinceEtudiant { get; set; }
        public string? VilleEtudiant { get; set; }
        public string? CommuneEtudiant { get; set; }
        public string? QuartierEtudiant { get; set; }
        public string? AvenueEtudiant { get; set; }
        public string? NumeroEtudiant { get; set; }
        public string? CommentaireEtudiant { get; set; }


        // Données du tuteur (simplifiées)
        public string? NomCompletTuteur { get; set; }
        public string? TelephoneTuteur { get; set; }

        // Pour les cas de réinscription
        public int? IdEtudiantExistant { get; set; }
    }
}
