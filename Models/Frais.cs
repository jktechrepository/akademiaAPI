using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.CodeAnalysis;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Frais
    {
        [Key]
        public int IdFrais { get; set; }
        [Required]
        [MaxLength(200)]
        public string LibelleFrais { get; set; }
        [Required]
        [Range(0, double.MaxValue)]
        public double Montant { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        [MaxLength(10)]
        public string Devise { get; set; }

        public string? TypeFrais { get; set; }  // Inscription, Scolaires, Transport, Cantine, Uniforme

        public string? Periodicite { get; set; }  // Unique, Mensuel, Trimestriel, Annuel

        public string? Description { get; set; } //(optionnel)


        public int? IdFaculte { get; set; }
        public int? IdSite { get; set; }
        public int? IdDepartement { get; set; }
        public int? IdOption { get; set; }
        public int? IdPromotion { get; set; }

        // Attributs Technique
        [JsonIgnore]
        public DateTime DateCreation { get; set; }

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Faculte? Faculte { get; set; }
        
        [JsonIgnore]
        [ValidateNever]
        public Site? Site { get; set; }
        
        [JsonIgnore]
        [ValidateNever]
        public Departement? Departement { get; set; }
        
        [JsonIgnore]
        [ValidateNever]
        public Option? Option { get; set; }
        
        [JsonIgnore]
        [ValidateNever]
        public Promotion? Promotion { get; set; }
        
        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Paiement> Paiements { get; set; }
    }
}
