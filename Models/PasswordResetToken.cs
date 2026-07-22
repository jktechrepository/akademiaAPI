using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Modèle pour stocker les tokens de réinitialisation de mot de passe
    /// </summary>
    public class PasswordResetToken
    {
        [Key]
        public int IdToken { get; set; }

        /// <summary>
        /// Code de réinitialisation (6 chiffres)
        /// </summary>
        [Required]
        [MaxLength(6)]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Email de l'utilisateur qui demande la réinitialisation
        /// </summary>
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// ID de l'utilisateur (clé étrangère)
        /// </summary>
        [Required]
        public int IdUtilisateur { get; set; }

        /// <summary>
        /// Date et heure de création du token
        /// </summary>
        public DateTime DateCreation { get; set; } = DateTime.Now;

        /// <summary>
        /// Date et heure d'expiration du token (par défaut 15 minutes)
        /// </summary>
        public DateTime DateExpiration { get; set; }

        /// <summary>
        /// Indique si le token a été utilisé
        /// </summary>
        public bool EstUtilise { get; set; } = false;

        /// <summary>
        /// Date et heure d'utilisation du token (si utilisé)
        /// </summary>
        public DateTime? DateUtilisation { get; set; }

        /// <summary>
        /// Adresse IP de la demande de réinitialisation (pour sécurité)
        /// </summary>
        [MaxLength(45)] // IPv6 max length
        public string? AdresseIP { get; set; }

        /// <summary>
        /// User-Agent du navigateur/appareil (pour sécurité)
        /// </summary>
        [MaxLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// Relation avec l'utilisateur
        /// </summary>
        [ForeignKey("IdUtilisateur")]
        public virtual Utilisateur Utilisateur { get; set; } = null!;

        /// <summary>
        /// Vérifie si le token est encore valide (non expiré et non utilisé)
        /// </summary>
        public bool EstValide => !EstUtilise && DateTime.Now < DateExpiration;

        /// <summary>
        /// Vérifie si le token est expiré
        /// </summary>
        public bool EstExpire => DateTime.Now >= DateExpiration;

        /// <summary>
        /// Durée de vie restante du token
        /// </summary>
        public TimeSpan DureeVieRestante => EstExpire ? TimeSpan.Zero : DateExpiration - DateTime.Now;
    }
}
