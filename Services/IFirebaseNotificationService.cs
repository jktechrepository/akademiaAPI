using akademiaAPI.Models;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Interface pour le service de notifications Firebase Cloud Messaging
    /// Permet le mocking dans les tests unitaires
    /// </summary>
    public interface IFirebaseNotificationService
    {
        /// <summary>
        /// Envoie une notification push à un utilisateur spécifique
        /// </summary>
        Task<bool> EnvoyerNotificationAUtilisateurAsync(
            int idUtilisateur, 
            string titre, 
            string corps, 
            Dictionary<string, string>? donnees = null);

        /// <summary>
        /// Envoie une notification push à tous les utilisateurs d'un rôle
        /// Retourne le nombre de destinataires ayant reçu la notification
        /// </summary>
        Task<int> EnvoyerNotificationParRoleAsync(
            int idRole, 
            string titre, 
            string corps, 
            Dictionary<string, string>? donnees = null);

        /// <summary>
        /// Envoie une notification push à tous les utilisateurs d'une université
        /// Retourne le nombre de destinataires ayant reçu la notification
        /// </summary>
        Task<int> EnvoyerNotificationParUniversiteAsync(
            int idUniversite, 
            string titre, 
            string corps, 
            Dictionary<string, string>? donnees = null);

        /// <summary>
        /// Envoie une notification push à un token FCM spécifique
        /// </summary>
        Task<bool> EnvoyerNotificationATokenAsync(
            string fcmToken, 
            string titre, 
            string corps, 
            Dictionary<string, string>? donnees = null);

        /// <summary>
        /// Envoie une notification push avancée avec image et actions
        /// </summary>
        Task<bool> EnvoyerNotificationAvanceeAsync(
            string fcmToken,
            string titre,
            string corps,
            string? imageUrl = null,
            string? clickAction = null,
            Dictionary<string, string>? donnees = null,
            string? sound = null,
            string? badge = null);
    }
}

