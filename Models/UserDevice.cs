using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Représente un appareil (device) d'un utilisateur pour les notifications push Firebase
    /// </summary>
    public class UserDevice
    {
        [Key]
        public int IdUserDevice { get; set; }

        [Required]
        [ForeignKey("Utilisateur")]
        public int IdUtilisateur { get; set; }

        [Required]
        [MaxLength(500)]
        public string FcmToken { get; set; } // Token Firebase Cloud Messaging (MySQL index-safe)

        [MaxLength(100)]
        public string? DeviceType { get; set; } // Android, iOS, Web

        [MaxLength(100)]
        public string? DeviceModel { get; set; } // Ex: iPhone 12, Samsung Galaxy S21

        [MaxLength(100)]
        public string? OsVersion { get; set; } // Ex: Android 12, iOS 15.2

        [MaxLength(50)]
        public string? DefaultDevice { get; set; } // true = appareil par défaut, false/null = appareil secondaire

        public bool Statut { get; set; } = true; // true = actif, false = inactif/déconnecté

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateEnregistrement { get; set; } = DateTime.Now;

        [JsonIgnore]
        public DateTime? DateDerniereUtilisation { get; set; }

        // Navigation
        [JsonIgnore]
        [ValidateNever]
        public Utilisateur Utilisateur { get; set; }
    }
}

