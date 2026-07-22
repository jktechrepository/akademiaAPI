using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Modèle unifié pour le pointage de présence du personnel
    /// Gère à la fois les Enseignants et les Agents
    /// </summary>
    public class PresenceAgents
    {
        [Key]
        public int IdPresenceAgents { get; set; }

        // RÉFÉRENCE POLYMORPHE (Enseignant OU Agent)
        [ForeignKey("Enseignant")]
        public int? IdEnseignant { get; set; }

        [ForeignKey("Agent")]
        public int? IdAgent { get; set; }

        [Required]
        [MaxLength(20)]
        public string TypePersonnel { get; set; } // "Enseignant" ou "Agent"

        // INFORMATIONS DE POINTAGE
        [Required]
        public DateTime DatePresence { get; set; }

        [Required]
        [DisplayFormat(DataFormatString = @"hh\:mm")]
        public TimeSpan HeureArrivee { get; set; }

        [DisplayFormat(DataFormatString = @"hh\:mm")]
        public TimeSpan? HeureDepart { get; set; } // Null si pas encore pointé le départ

        [Required]
        [MaxLength(20)]
        public string StatutPresence { get; set; }
        // Valeurs: "Present", "Absent", "Retard", "Congé", "Permission", 
        //          "Mission", "Maladie", "Formation"

        [MaxLength(500)]
        public string? Motif { get; set; } // Justification si absent/retard/permission

        // GÉOLOCALISATION
        public string? Longitude { get; set; }
        public string? Latitude { get; set; }

        // MODE DE POINTAGE
        [MaxLength(30)]
        public string? ModePointage { get; set; } 
        // Valeurs: "Badge", "Biométrique", "Manuel", "QRCode", "Mobile", "Web"

        public string? ReferencePointage { get; set; } // ID du badge, empreinte digitale, etc.

        // SITE DE POINTAGE
        [ForeignKey("Site")]
        public int? IdSite { get; set; }

        // VALIDATION PAR SUPERVISEUR
        public bool EstValide { get; set; } = true; // Par défaut validé

        public int? IdValidateur { get; set; } // ID de l'utilisateur qui a validé

        public DateTime? DateValidation { get; set; }

        [MaxLength(500)]
        public string? CommentaireValidateur { get; set; }

        // CALCULS AUTOMATIQUES
        public int? MinutesTravaillees { get; set; } // Calculé: HeureDepart - HeureArrivee

        public int? MinutesRetard { get; set; } // Si arrivé après heure prévue

        public bool EstJustifie { get; set; } = false; // Si absence/retard est justifié

        // DOCUMENTS JUSTIFICATIFS
        public string? DocumentJustificatifUrl { get; set; } // Certificat médical, autorisation, etc.

        // STATUT ET DATES TECHNIQUES
        public bool Statut { get; set; } = true;

        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        [JsonIgnore]
        public DateTime? DateModification { get; set; }

        // PROPRIÉTÉS DE NAVIGATION
        [JsonIgnore]
        [ValidateNever]
        public Enseignant? Enseignant { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Agent? Agent { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Site? Site { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public Utilisateur? Validateur { get; set; }
    }
}

