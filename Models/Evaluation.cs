using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Evaluation
    {
        [Key]
        public int IdEvaluation { get; set; }
        public string? TypeEvaluation { get; set; } //
        public double Coefficient { get; set; }
        public int IdCours { get; set; }
        public int IdPromotion { get; set; }
        public bool Statut { get; set; } = true;

        // Attributs Techniques
        [JsonIgnore]
        public DateTime? DateCreation { get; set; }


        // Attributs de Navigation
        [JsonIgnore]
        [ValidateNever]
        public Cours? Course { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Promotion? Promotion { get; set; }
    }
}
