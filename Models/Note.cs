using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Note
    {
        [Key]
        public int IdNote { get; set; }
        [Required]
        [MaxLength(50)]
        public string Session { get; set; } // Session ou Periode
        [Required]
        [Range(0, 100)]
        public double NoteObtenue { get; set; }
        [MaxLength(500)]
        public string Appréciation { get; set; }
        [Required]
        public DateTime DateEvaluation { get; set; }
        [Required]
        public int IdProfesseur { get; set; }    
        [Required]
        public int IdEtudiant { get; set; }
        [Required]
        public int IdCours { get; set; }
        [Required]
        public int IdAnneeAccademique { get; set; }
        public bool Statut { get; set; } = true;

        // Attributs Techniques
        [JsonIgnore]
        public DateTime? DateCreation { get; set; }

        // Attributs de Navigation
        [JsonIgnore]
        [ValidateNever]
        public Etudiant Etudiant { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Cours Cours { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public AnneeAccademique AnneeAccademique { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Utilisateur Professeur { get; set; }
    }
}
