using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Modèle représentant un agent (personnel administratif, technique, sécurité, etc.)
    /// Distinct des Enseignants qui sont du personnel académique
    /// </summary>
    public class Agent : Adresse
    {
        [Key]
        public int IdAgent { get; set; }

        [Required]
        [MaxLength(50)]
        public string Matricule { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nom { get; set; }

        [Required]
        [MaxLength(100)]
        public string Postnom { get; set; }

        [Required]
        [MaxLength(100)]
        public string Prenom { get; set; }

        [Required]
        [MaxLength(10)]
        public string Genre { get; set; } // M, F

        [Required]
        public DateTime DateNaissance { get; set; }

        public string? LieuNaissance { get; set; }

        public string? Telephone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(20)]
        public string? EtatCivil { get; set; } // Célibataire, Marié(e), Divorcé(e), Veuf(ve)

        // 👔 INFORMATIONS SPÉCIFIQUES AUX AGENTS
        [Required]
        [MaxLength(50)]
        public string TypeAgent { get; set; }
        // Valeurs possibles: "Administratif", "Technique", "Sécurité", "Comptabilité", 
        //                    "RH", "Secrétariat", "Maintenance", "Bibliothèque", "Laboratoire", "Autre"

        [MaxLength(100)]
        public string? Fonction { get; set; } // Directeur, Secrétaire, Comptable, Technicien, etc.

        [MaxLength(100)]
        public string? Departement { get; set; } // RH, Finances, IT, Services Généraux, etc.

        [MaxLength(50)]
        public string? TypeContrat { get; set; } // Permanent, CDD, CDI, Stagiaire, Temporaire

        public DateTime? DateEmbauche { get; set; }

        public DateTime? DateFinContrat { get; set; } // Pour les CDD

        public string? NumeroContrat { get; set; }

        public string? PhotoUrl { get; set; }

        // RELATIONS
        [ForeignKey("Universite")]
        public int? IdUniversite { get; set; }

        [ForeignKey("Site")]
        public int? IdSite { get; set; } // Agent peut être affecté à un site spécifique

        // INFORMATIONS COMPLÉMENTAIRES
        public string? Competences { get; set; } // Compétences techniques, certifications

        public string? NiveauEtudes { get; set; } // Niveau d'études

        public string? Diplome { get; set; }

        public string? NumeroSecuriteSociale { get; set; }

        public string? NumeroIdentiteNationale { get; set; }

        public string? ContactUrgence { get; set; } // Nom + Téléphone

        public string? Commentaire { get; set; }

        // STATUT ET DATES TECHNIQUES
        public bool Statut { get; set; } = true;

        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        [JsonIgnore]
        public DateTime? DateModification { get; set; }

        // PROPRIÉTÉS DE NAVIGATION
        [JsonIgnore]
        [ValidateNever]
        public Universite? Universite { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Site? Site { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Utilisateur? Utilisateur { get; set; }

        // COLLECTIONS
        [JsonIgnore]
        [ValidateNever]
        public ICollection<PresenceAgents>? PresencesPersonnel { get; set; }
    }
}

