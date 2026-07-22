using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Role
    {
        [Key]
        [JsonPropertyName("idRole")]
        public int IdRole { get; set; }
        
        [JsonPropertyName("nom")]
        public string Nom { get; set; } //Enseignant, Etudiant, Parent, Bailleur, AutrePersonnel, 
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("niveau")]
        public int? Niveau { get; set; }
        
        [JsonPropertyName("statut")]
        public bool Statut { get; set; } = true;


        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Utilisateur> Utilisateurs { get; set; }
    }
}
