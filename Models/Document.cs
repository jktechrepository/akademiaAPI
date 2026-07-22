using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Document
    {
        [Key]
        public int IdDocument { get; set; }
        [Required]
        public int IdEtudiant { get; set; }
        [Required]
        [MaxLength(100)]
        public string TypeDocument { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        public int IdUtilisateur { get; set; }
        
        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;
        
        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Utilisateur Utilisateur { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Etudiant Etudiant { get; set; }
    }
}
