using akademiaAPI.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Universite
    {
        [Key]
        public int IdUniversite { get; set; }
        public bool Statut { get; set; } = true;
        [Required]
        public string? NomUniversite { get; set; }
        public string? Description { get; set; }
        public string? Logo { get; set; }
        public string? Telephone { get; set; }
        public string? EmailContact { get; set; }
        public string? SiteWeb { get; set; }

        //Attributs Techniques
        [JsonIgnore]
        public DateTime? DateCreation { get; set; } = DateTime.Now;

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Site>? Sites { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Utilisateur> Utilisateurs { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<AnneeAccademique> AnneeAccademiques { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Enseignant> Enseignants { get; set; }
    }
}
