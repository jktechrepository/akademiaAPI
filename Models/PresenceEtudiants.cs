using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class PresenceEtudiants
    {
        [Key]
        public int IdPresenceEtudiants { get; set; }
        [Required]
        public int IdEtudiant { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        [DisplayFormat(DataFormatString = @"hh\:mm")]
        public TimeSpan HeureArrivee { get; set; }

        [Required]
        public DateTime DateDuJour { get; set; }
        [Required]
        [MaxLength(20)]
        public string StatutPresence { get; set; } //Present, Absent, Justifie
        public string Longitute { get; set; }
        public string Latitude { get; set; }
        [Required]
        public int IdSeance { get; set; }

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

       
        [JsonIgnore]
        [ValidateNever]
        public Etudiant Etudiant { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Seance Seance { get; set; }
    }
}
