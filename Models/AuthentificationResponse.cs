using System.Text.Json.Serialization;

namespace akademiaAPI.Models
{
    /// <summary>
    /// Réponse retournée lors d'une authentification réussie avec JWT
    /// </summary>
    public class AuthentificationResponse
    {
        /// <summary>
        /// Indique si l'authentification a réussi
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Message descriptif
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Le JWT Access Token
        /// </summary>
        public string? AccessToken { get; set; }

        /// <summary>
        /// Le Refresh Token (valide 12 heures)
        /// </summary>
        public string? RefreshToken { get; set; }

        /// <summary>
        /// Type de token (toujours "Bearer")
        /// </summary>
        public string TokenType { get; set; } = "Bearer";

        /// <summary>
        /// Durée de validité du token en secondes
        /// </summary>
        public int ExpiresIn { get; set; }

        /// <summary>
        /// Date d'expiration du token
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Informations de l'utilisateur authentifié
        /// </summary>
        /// 
        //public UtilisateurAuthInfo? Utilisateur { get; set; }
        public Utilisateur? Utilisateur { get; set; }
      //  public Universite? universite { get; set; }
      //  public Site? Site { get; set; }
      //  public Role? Role { get; set; }


        /// <summary>
        /// Indique si l'utilisateur doit changer son mot de passe
        /// </summary>
        public bool DoitChangerMotDePasse { get; set; }

        /// <summary>
        /// Liste des permissions de l'utilisateur (ex: "Utilisateur.Create", "Note.Read")
        /// </summary>
        [JsonPropertyName("permissions")]
        [System.Text.Json.Serialization.JsonPropertyOrder(1)]
        public List<string>? Permissions { get; set; }

        /// <summary>
        /// Liste de tous les rôles de l'utilisateur (multi-rôle)
        /// </summary>
        [JsonPropertyName("roles")]
        [System.Text.Json.Serialization.JsonPropertyOrder(2)]
        public List<Role>? Roles { get; set; }

        /// <summary>
        /// Rôle principal de l'utilisateur
        /// </summary>
        [JsonPropertyName("primaryRole")]
        [System.Text.Json.Serialization.JsonPropertyOrder(3)]
        public Role? PrimaryRole { get; set; }
    }

    /// <summary>
    /// Informations de l'utilisateur authentifié (pour JWT)
    /// </summary>
    public class UtilisateurAuthInfo
    {
        public int IdUtilisateur { get; set; }
        public int? IdEnseignant { get; set; }
        public int? IdEtudiant { get; set; }
        public Guid ReferenceUtilisateur { get; set; }
        public string NomComplet { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Telephone { get; set; }
        public string? PhotoUrl { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int IdRole { get; set; }
        public int? IdUniversite { get; set; }
        public string? NomUniversite { get; set; }
    }
}

