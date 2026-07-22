using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Enseignant : Adresse
    {
        [Key]
        public int IdEnseignant { get; set; }
        [Required]
        [MaxLength(50)]
        public string Matricule { get; set; }
        [Required]
        [MaxLength(100)]
        public string Nom { get; set; }
        [Required]
        [MaxLength(100)]
        public string Postnom { get; set; }
        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; }
        [Required]
        [MaxLength(10)]
        public string Genre { get; set; }
        [Required]
        public DateTime DateNaissance { get; set; }
        public string? TelephoneEnseignant { get; set; }
        public string? EmailEnseignant { get; set; }
        public bool Statut { get; set; } = true;
        [MaxLength(20)]
        public string EtatCivil { get; set; }

        public string? Specialite { get; set; }

        public string? TypeEngagement { get; set; } = "Visiteur"; // Permanant, Contractuel, Visiteur


        // [ValidateNever]
        // public IFormFile? Image { get; set; }


        public string? PhotoUrl { get; set; }
        public int? IdUniversite { get; set; }

       

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Universite? Universite { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Utilisateur? Utilisateur { get; set; }

        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<AffectationCours> AffectationsCours { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<PresenceAgents>? PresencesPersonnel { get; set; }
    }
}
