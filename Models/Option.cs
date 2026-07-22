using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Option
    {
        [Key]
        public int IdOption { get; set; }
        [Required]
        [MaxLength(100)]
        public string NomOption { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        public int IdDepartement { get; set; }

        // Attibuts Technique
        [JsonIgnore]
        public DateTime DateCreation { get; set; }

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Departement Departement { get; set; }
        
        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Promotion> Promotions { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Frais> Frais { get; set; }
    }
}
