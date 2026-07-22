using System.ComponentModel.DataAnnotations;

namespace akademiaAPI.Models.DTOs
{
    /// <summary>
    /// DTO pour demander une réinitialisation de mot de passe
    /// </summary>
    public class DemanderResetMotDePasseRequest
    {
        /// <summary>
        /// Email de l'utilisateur qui a oublié son mot de passe
        /// </summary>
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO pour réinitialiser le mot de passe avec le code de récupération
    /// </summary>
    public class ReinitialiserMotDePasseRequest
    {
        /// <summary>
        /// Email de l'utilisateur
        /// </summary>
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Code de récupération reçu par email
        /// </summary>
        [Required(ErrorMessage = "Le code de récupération est requis")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Le code doit contenir exactement 6 chiffres")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Le code doit contenir uniquement des chiffres")]
        public string CodeRecuperation { get; set; } = string.Empty;

        /// <summary>
        /// Nouveau mot de passe
        /// </summary>
        [Required(ErrorMessage = "Le nouveau mot de passe est requis")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir entre 6 et 100 caractères")]
        public string NouveauMotDePasse { get; set; } = string.Empty;

        /// <summary>
        /// Confirmation du nouveau mot de passe
        /// </summary>
        [Required(ErrorMessage = "La confirmation du mot de passe est requise")]
        [Compare("NouveauMotDePasse", ErrorMessage = "Les mots de passe ne correspondent pas")]
        public string ConfirmationMotDePasse { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO de réponse pour la demande de réinitialisation
    /// </summary>
    public class DemanderResetMotDePasseResponse
    {
        /// <summary>
        /// Indique si la demande a été traitée avec succès
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Message de confirmation ou d'erreur
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Durée de validité du code en minutes
        /// </summary>
        public int DureeValiditeMinutes { get; set; }

        /// <summary>
        /// Date d'expiration du code (pour information)
        /// </summary>
        public DateTime? DateExpiration { get; set; }
    }

    /// <summary>
    /// DTO de réponse pour la réinitialisation du mot de passe
    /// </summary>
    public class ReinitialiserMotDePasseResponse
    {
        /// <summary>
        /// Indique si la réinitialisation a réussi
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Message de confirmation ou d'erreur
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Informations de l'utilisateur (si succès)
        /// </summary>
        public UtilisateurInfo? Utilisateur { get; set; }
    }

    /// <summary>
    /// DTO pour vérifier la validité d'un code de récupération
    /// </summary>
    public class VerifierCodeRecuperationRequest
    {
        /// <summary>
        /// Email de l'utilisateur
        /// </summary>
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Code de récupération à vérifier
        /// </summary>
        [Required(ErrorMessage = "Le code de récupération est requis")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "Le code doit contenir exactement 6 chiffres")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Le code doit contenir uniquement des chiffres")]
        public string CodeRecuperation { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO de réponse pour la vérification du code
    /// </summary>
    public class VerifierCodeRecuperationResponse
    {
        /// <summary>
        /// Indique si le code est valide
        /// </summary>
        public bool EstValide { get; set; }

        /// <summary>
        /// Message explicatif
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Durée de vie restante en minutes (si valide)
        /// </summary>
        public int? DureeVieRestanteMinutes { get; set; }

        /// <summary>
        /// Date d'expiration (si valide)
        /// </summary>
        public DateTime? DateExpiration { get; set; }
    }
}
