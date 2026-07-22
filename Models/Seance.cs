using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Seance
    {
        [Key]
        public int IdSeance { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        public DateTime? DateSeance { get; set; }
        
        [DisplayFormat(DataFormatString = @"hh\:mm", ApplyFormatInEditMode = true)]
        public TimeSpan HeureDebut { get; set; }
        [DisplayFormat(DataFormatString = @"hh\:mm", ApplyFormatInEditMode = true)]
        public TimeSpan HeureFin { get; set; }

        public string? TypeSeance { get; set; } // Cours, TD, TP
        public string? Theme { get; set; }

        [Required]
        public int? IdCours { get; set; }

        //Attributs Techniques
        [JsonIgnore]
        public DateTime? DateCreation { get; set; } = DateTime.Now;


        //Attributs de Navigation
        [JsonIgnore]
        [ValidateNever]
        public Cours? Cours { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<PresenceEtudiants> Presences { get; set; } = new List<PresenceEtudiants>();
    }
}
