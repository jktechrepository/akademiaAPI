using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Inscription
    {
        [Key]
        public int IdInscription { get; set; }
        public string Type  { get; set; } // Inscription ou Réinscription
        [Required]
        public int IdEtudiant { get; set; }
        public bool Statut { get; set; } = true;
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
        public string StatutInscription { get; set; } //En attente, Annullé, Confirmé

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Etudiant Etudiant { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Promotion Promotion { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Site Site { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public AnneeAccademique AnneeAccademique { get; set; }
    }
}
