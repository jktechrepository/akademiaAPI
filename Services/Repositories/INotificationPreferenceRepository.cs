using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour la gestion des préférences de notification
    /// </summary>
    public interface INotificationPreferenceRepository
    {
        /// <summary>
        /// Récupère toutes les préférences d'un utilisateur
        /// </summary>
        Task<IEnumerable<NotificationPreference>> GetByUtilisateurAsync(int idUtilisateur);

        /// <summary>
        /// Récupère une préférence spécifique pour un type de notification
        /// </summary>
        Task<NotificationPreference?> GetByUtilisateurAndTypeAsync(int idUtilisateur, string typeNotification);

        /// <summary>
        /// Crée ou met à jour une préférence
        /// </summary>
        Task<NotificationPreference> CreateOrUpdateAsync(NotificationPreference preference);

        /// <summary>
        /// Supprime une préférence
        /// </summary>
        Task<bool> DeleteAsync(int idPreference);

        /// <summary>
        /// Vérifie si une notification doit être envoyée selon les préférences
        /// </summary>
        Task<bool> ShouldSendNotificationAsync(int idUtilisateur, string typeNotification, string canal);

        /// <summary>
        /// Récupère les préférences par défaut pour un type de notification
        /// </summary>
        NotificationPreference GetDefaultPreference(int idUtilisateur, string typeNotification);
    }
}

