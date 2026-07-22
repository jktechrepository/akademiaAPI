using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace akademiaAPI.Models
{
    public class CoursPromotion
    {
        [Key]
        public int IdCoursPromotion { get; set; }

        [Required]
        public int IdCours { get; set; }

        [Required]
        public int IdPromotion { get; set; }

        [Required]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        [Required]
        public bool Statut { get; set; } = true;

        // Navigation Properties
        [JsonIgnore]
        [ValidateNever]
        public Cours Cours { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Promotion Promotion { get; set; }
    }
}
