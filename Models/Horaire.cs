using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Horaire
    {
        [Key]
        public int IdHoraire { get; set; }
        [Required]
        public TimeOnly HeureDebut { get; set; }
        [Required]
        public TimeOnly HeureFin { get; set; }
        public TimeOnly HeureDebutPause { get; set; }
        public TimeOnly HeureFinPause { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        public int IdPromotion { get; set; }

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Promotion Promotion { get; set; }

        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<PresenceEtudiants> Presences { get; set; }
    }
}
