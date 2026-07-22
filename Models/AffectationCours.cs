using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class AffectationCours
    {
        [Key]
        public int IdAffectationCours { get; set; }
        
        [Required]
        public int IdEnseignant { get; set; }
        
        [Required]
        public int IdCours { get; set; }
        
        [Required]
        public int IdAnneeAccademique { get; set; }
        
        [Required]
        public DateTime DateAffectation { get; set; } = DateTime.Now;
        
        public DateTime? DateFinAffectation { get; set; }
        
        [Required]
        public bool Statut { get; set; } = true; // True = Actif, False = Inactif
        
        [MaxLength(500)]
        public string? Commentaire { get; set; }

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Enseignant Enseignant { get; set; }
        
        [JsonIgnore]
        [ValidateNever]
        public Cours Cours { get; set; }
        
        [JsonIgnore]
        [ValidateNever]
        public AnneeAccademique AnneeAccademique { get; set; }
    }
}
