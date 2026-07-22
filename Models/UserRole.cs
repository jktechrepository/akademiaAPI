using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Table de liaison pour la relation many-to-many entre Utilisateur et Role
    /// Permet à un utilisateur d'avoir plusieurs rôles
    /// </summary>
    public class UserRole
    {
        [Key]
        public int IdUtilisateurRole { get; set; }

        [Required]
        [ForeignKey("Utilisateur")]
        public int IdUtilisateur { get; set; }

        [Required]
        [ForeignKey("Role")]
        public int IdRole { get; set; }

        /// <summary>
        /// Indique si ce rôle est le rôle principal de l'utilisateur
        /// Un utilisateur peut avoir un seul rôle principal
        /// </summary>
        public bool IsPrimary { get; set; } = false;

        /// <summary>
        /// Date d'attribution du rôle
        /// </summary>
        [JsonIgnore]
        public DateTime DateAttribution { get; set; } = DateTime.Now;

        /// <summary>
        /// Statut actif du rôle pour cet utilisateur
        /// </summary>
        public bool Statut { get; set; } = true;

        // Navigation properties
        [JsonIgnore]
        public Utilisateur? Utilisateur { get; set; }

        [JsonIgnore]
        public Role? Role { get; set; }
    }
}

