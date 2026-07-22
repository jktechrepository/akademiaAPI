using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Modèle pour gérer les préférences de notification des utilisateurs
    /// </summary>
    public class NotificationPreference
    {
        [Key]
        public int IdPreference { get; set; }

        /// <summary>
        /// ID de l'utilisateur
        /// </summary>
        [Required]
        public int IdUtilisateur { get; set; }

        /// <summary>
        /// Type de notification (ex: "note", "message", "paiement", "seance", "presence", etc.)
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string TypeNotification { get; set; } = string.Empty;

        /// <summary>
        /// Activer les notifications via Base de Données (in-app)
        /// </summary>
        public bool ActiverBDD { get; set; } = true;

        /// <summary>
        /// Activer les notifications push (Firebase FCM)
        /// </summary>
        public bool ActiverPush { get; set; } = true;

        /// <summary>
        /// Activer les notifications temps réel (SignalR)
        /// </summary>
        public bool ActiverSignalR { get; set; } = true;

        /// <summary>
        /// Activer les notifications email
        /// </summary>
        public bool ActiverEmail { get; set; } = false;

        /// <summary>
        /// Activer les notifications SMS
        /// </summary>
        public bool ActiverSMS { get; set; } = false;

        /// <summary>
        /// Fréquence de notification (immédiat, quotidien, hebdomadaire)
        /// </summary>
        [MaxLength(20)]
        public string? Frequence { get; set; } = "immediat"; // immediat, quotidien, hebdomadaire

        /// <summary>
        /// Heure de début pour les notifications (pour éviter les notifications tardives)
        /// </summary>
        public TimeSpan? HeureDebut { get; set; } = new TimeSpan(8, 0, 0); // 8h00 par défaut

        /// <summary>
        /// Heure de fin pour les notifications (heures silencieuses)
        /// </summary>
        public TimeSpan? HeureFin { get; set; } = new TimeSpan(22, 0, 0); // 22h00 par défaut

        /// <summary>
        /// Activer les notifications le week-end
        /// </summary>
        public bool ActiverWeekend { get; set; } = false;

        /// <summary>
        /// Date de création
        /// </summary>
        public DateTime DateCreation { get; set; } = DateTime.Now;

        /// <summary>
        /// Date de dernière modification
        /// </summary>
        public DateTime? DateModification { get; set; }

        /// <summary>
        /// Statut (soft delete)
        /// </summary>
        public bool Statut { get; set; } = true;

        // Navigation
        [ForeignKey("IdUtilisateur")]
        [JsonIgnore]
        public virtual Utilisateur? Utilisateur { get; set; }
    }
}

