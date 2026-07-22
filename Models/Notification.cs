using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace akademiaAPI.Models
{
    public class Notification
    {
        [Key]
        public int IdNotification { get; set; }

        [Required]
        [MaxLength(200)]
        public string Titre { get; set; } = string.Empty;
        public bool Statut { get; set; } = true;

        [Required]
        [MaxLength(1000)]
        public string Contenu { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string TypeNotification { get; set; } = string.Empty; // "INFO", "WARNING", "ERROR", "SUCCESS"

        [Required]
        public bool EstLue { get; set; } = false;

        [Required]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        public DateTime? DateLecture { get; set; }

        [MaxLength(100)]
        public string? LienAction { get; set; }

        [MaxLength(50)]
        public string? Icone { get; set; }

        [Required]
        public bool EstActive { get; set; } = true;

        // Cl�s �trang�res
        public int? IdExpediteur { get; set; }
        public int? IdDestinataire { get; set; }
        public int? IdSite { get; set; }
        public int? IdPromotion { get; set; }
        public int? IdEtudiant { get; set; }
        public int? IdCours { get; set; }
        public int? IdAnneeAccademique { get; set; }

        // Attributs de navigation
        [JsonIgnore]
        [ValidateNever]
        public virtual Utilisateur? Expediteur { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public virtual Utilisateur? Destinataire { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Site? Site { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Promotion? Promotion { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Etudiant? Etudiant { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public Cours? Cours { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public AnneeAccademique? AnneeAccademique { get; set; }
    }
}
