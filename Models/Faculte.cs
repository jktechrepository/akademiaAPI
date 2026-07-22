using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Faculte
    {
        [Key]
        public int IdFaculte { get; set; }
        [Required]
        public string? NomFaculte { get; set; }
        public bool Statut { get; set; } = true;
        public int? IdSite { get; set; }

        //Attributs Techniques
        [JsonIgnore]
        public DateTime? DateCreation { get; set; } = DateTime.Now;


        //Attributs de Navigation
        [JsonIgnore]
        [ValidateNever]
        public Site? Site { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Promotion>? Promotions { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Frais>? Frais { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Departement>? Departements { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Cours>? Cours { get; set; }

    }
}
