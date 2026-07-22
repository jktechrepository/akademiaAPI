using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour le service d'envoi d'emails
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Envoie un email de bienvenue avec les identifiants de connexion
        /// </summary>
        /// <param name="email">Adresse email du destinataire</param>
        /// <param name="nomComplet">Nom complet de l'utilisateur</param>
        /// <param name="defaultUsername">Username par défaut généré</param>
        /// <param name="telephone">Numéro de téléphone</param>
        /// <param name="motDePasseParDefaut">Mot de passe par défaut (en clair)</param>
        /// <param name="role">Rôle de l'utilisateur</param>
        /// <param name="nomUniversite">Nom de l'université</param>
        /// <returns>True si l'email a été envoyé avec succès, False sinon</returns>
        Task<bool> SendWelcomeEmailAsync(
            string email, 
            string nomComplet, 
            string defaultUsername,
            string telephone,
            string motDePasseParDefaut, 
            string role, 
            string nomUniversite);

        /// <summary>
        /// Envoie un email de réinitialisation de mot de passe
        /// </summary>
        Task<bool> SendPasswordResetEmailAsync(string email, string nomComplet, string resetToken);

        /// <summary>
        /// Envoie un email de confirmation de changement de mot de passe
        /// </summary>
        Task<bool> SendPasswordChangedConfirmationEmailAsync(string email, string nomComplet, DateTime dateChangement, string adresseIP = null);
    }
}

