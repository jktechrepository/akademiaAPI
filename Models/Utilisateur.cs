using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace akademiaAPI.Models
{
    public class Utilisateur : Adresse
    {
        [Key]
        public int IdUtilisateur { get; set; }
        public Guid ReferenceUtilisateur { get; set; }
        [Required]
        [MaxLength(100)]
        public string? NomUtilisateur { get; set; }
        public string? PostNomUtilisateur { get; set; }
        public string? PrenomUtilisateur { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        
       // [Required]
       // [MaxLength(50)]
        public string? DefaultUsername { get; set; } // Username unique auto-généré
        
        public string? PhotoUrl { get; set; }
        public string? LieuNaissance { get; set; }
        public DateTime? DateNaissance { get; set; }
        public string? Genre { get; set; }

      //  [Required]
        public string? MotDePasseHash { get; set; }
        public bool Statut { get; set; } = true;
        [ForeignKey("Role")]
        public int IdRole { get; set; }
        [ForeignKey("Universite")]
        public int? IdUniversite { get; set; }

        [ForeignKey("Etudiant")]
        public int? IdEtudiant { get; set; }

        [ForeignKey("Enseignant")]
        public int? IdEnseignant { get; set; }

        [ForeignKey("Agent")]
        public int? IdAgent { get; set; }

        // Attributs Techniques
        [JsonIgnore]
        public DateTime DateCreation { get; set; } = DateTime.Now;
        [JsonIgnore]
        public bool IsConnecte { get; set; } = false; // Par defaut, l'utilisateur n'est pas connecte
        [JsonIgnore]
        public bool DoitChangerMotDePasse { get; set; } = false; // Indique si l'utilisateur doit changer son mot de passe
       

        [ValidateNever]
        public Universite? Universite { get; set; }

        [ValidateNever]
        public Etudiant? Etudiant { get; set; }

        [ValidateNever]
        public Enseignant? Enseignant { get; set; }

        [ValidateNever]
        public Agent? Agent { get; set; }

        [ValidateNever]
        public Role Role { get; set; }

        /// <summary>
        /// Collection des rôles de l'utilisateur (multi-rôle)
        /// </summary>
        [JsonIgnore]
        [ValidateNever]
        public ICollection<UserRole>? UserRoles { get; set; }

        /// <summary>
        /// Rôles de l'utilisateur (propriété calculée pour faciliter l'accès)
        /// </summary>
        [NotMapped]
        public IEnumerable<Role>? Roles
        {
            get
            {
                return UserRoles?
                    .Where(ur => ur.Statut)
                    .Select(ur => ur.Role)
                    .Where(r => r != null && r.Statut)
                    .Cast<Role>();
            }
        }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Paiement>? Paiements { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Notification>? NotificationsEnvoyees { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Notification>? NotificationsRecues { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Document> Documents { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Note> Notes { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<Message> MessagesEnvoyes { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<Message> MessagesRecus { get; set; }
        [JsonIgnore]
        [ValidateNever]
        public ICollection<GroupeMessage> GroupeMessages { get; set; }

        [JsonIgnore]
        [ValidateNever]
        public ICollection<UserDevice> UserDevices { get; set; }

    }
}
