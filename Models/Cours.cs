using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Cours
    { 
        [Key]
        public int IdCours { get; set; }
        [Required]
        [MaxLength(100)]
        public string? NomCours { get; set; }
        [Range(1, 10)]
        public int? Ponderation { get; set; }
        public bool Statut { get; set; } = true;

        // Clé étrangère vers Faculte
        [Required]
        public int IdFaculte { get; set; }
        
        // Attributs Technique
        [JsonIgnore]
        public DateTime? DateCreation { get; set; }
        
        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<AffectationCours> AffectationsCours { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Note> Notes { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Evaluation> Evaluations { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<RessourcePedagogique> RessourcesPedagogiques { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Notification> Notifications { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<CoursPromotion> CoursPromotions { get; set; }
        
        // Navigation vers Faculte
        [JsonIgnore]
        [ValidateNever]
        public Faculte? Faculte { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Seance> Seances { get; set; }
    }
}
