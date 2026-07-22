using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO pour la déconnexion
    /// </summary>
    public class DeconnecterRequest
    {
        // Pas de paramètres nécessaires, le token est dans le header Authorization
    }

    /// <summary>
    /// DTO pour le changement de mot de passe (format mis à jour)
    /// </summary>
    public class ChangerMotDePasseRequestV2
    {
        [Required(ErrorMessage = "L'ancien mot de passe est requis")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nouveau mot de passe est requis")]
        [MinLength(6, ErrorMessage = "Le nouveau mot de passe doit contenir au moins 6 caractères")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmation du mot de passe est requise")]
        [Compare("NewPassword", ErrorMessage = "La confirmation du mot de passe ne correspond pas")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO pour la réinitialisation d'un seul utilisateur
    /// </summary>
    public class ReinitialiserUnRequest
    {
        [Required(ErrorMessage = "L'ID de l'utilisateur est requis")]
        public int IdUtilisateur { get; set; }
    }

    /// <summary>
    /// DTO pour la réinitialisation en masse
    /// </summary>
    public class ReinitialiserMasseRequest
    {
        [Required(ErrorMessage = "L'ID de l'école est requis")]
        public int IdEcole { get; set; }

        [Required(ErrorMessage = "L'ID du rôle est requis")]
        public int IdRole { get; set; }
    }

    /// <summary>
    /// DTO pour le refresh token
    /// </summary>
    public class RefreshTokenRequest
    {
        [Required(ErrorMessage = "Le refresh token est requis")]
        public string RefreshToken { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO pour la révocation de token
    /// </summary>
    public class RevokeTokenRequest
    {
        [Required(ErrorMessage = "Le refresh token est requis")]
        public string RefreshToken { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? DeviceInfo { get; set; }
    }

    /// <summary>
    /// DTO pour la confirmation du mot de passe oublié
    /// </summary>
    public class MotDePasseOublieConfirmerRequest
    {
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le token est requis")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nouveau mot de passe est requis")]
        [MinLength(6, ErrorMessage = "Le nouveau mot de passe doit contenir au moins 6 caractères")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "La confirmation du mot de passe est requise")]
        [Compare("NewPassword", ErrorMessage = "La confirmation du mot de passe ne correspond pas")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}

