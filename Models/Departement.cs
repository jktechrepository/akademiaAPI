using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Departement
    {
        [Key]
        public int IdDepartement { get; set; }
        [Required]
        [MaxLength(100)]
        public string NomDepartement { get; set; }
      
        public int? IdFaculte { get; set; }
        public bool Statut { get; set; } = true;

        // Attributs Technique
        [JsonIgnore]
        public DateTime DateCreation { get; set; }

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Faculte? Faculte { get; set; }
        
        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Option> Options { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Promotion> Promotions { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Frais> Frais { get; set; }
    }
}
