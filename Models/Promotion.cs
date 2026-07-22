using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    public class Promotion
    {
        [Key]
        public int IdPromotion { get; set; }
        [Required]
        [MaxLength(100)]
        public string? NomPromotion { get; set; }
        public bool Statut { get; set; } = true;
        public string? Niveau { get; set; } // ex: Licence, Master, Doctorat
        public int? IdFaculte { get; set; }
        public int? IdDepartement { get; set; }
        public int? IdOption { get; set; }

        // Attributs Techniques
        [JsonIgnore]
        public DateTime? DateCreation { get; set; }

        // Attributs de Navigation
        [JsonIgnore]
        [ValidateNever]
        public Faculte? Faculte { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Departement? Departement { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Option? Option { get; set; }
        
        // Collections
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Etudiant> Etudiants { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Inscription> Inscriptions { get; set; }


        [JsonIgnore]
        [ValidateNever]
        public ICollection<Evaluation> Evaluations { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Notification> Notifications { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Horaire> Horaires { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Frais> Frais { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<CoursPromotion> CoursPromotions { get; set; }
    }
}
