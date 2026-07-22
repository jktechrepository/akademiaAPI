using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour le service SignalR de notifications en temps réel
    /// </summary>
    public interface ISignalRNotificationService
    {
        /// <summary>
        /// Envoyer une notification en temps réel à un utilisateur spécifique
        /// </summary>
        Task SendNotificationToUserAsync(int userId, Notification notification);

        /// <summary>
        /// Envoyer une notification en temps réel à plusieurs utilisateurs
        /// </summary>
        Task SendNotificationToUsersAsync(List<int> userIds, Notification notification);

        /// <summary>
        /// Envoyer une notification à tous les utilisateurs d'un site
        /// </summary>
        Task SendNotificationToSiteAsync(int siteId, Notification notification);

        /// <summary>
        /// Envoyer une notification à tous les utilisateurs d'une promotion
        /// </summary>
        Task SendNotificationToPromotionAsync(int promotionId, Notification notification);

        /// <summary>
        /// Envoyer une notification à tous les utilisateurs d'une université
        /// </summary>
        Task SendNotificationToUniversiteAsync(int universiteId, Notification notification);

        /// <summary>
        /// Envoyer une notification à tous les utilisateurs connectés
        /// </summary>
        Task SendNotificationToAllAsync(Notification notification);

        /// <summary>
        /// Envoyer une notification personnalisée à un utilisateur
        /// </summary>
        Task SendCustomNotificationAsync(int userId, string title, string message, string type = "info");

        /// <summary>
        /// Notifier un changement de statut (présence, paiement, etc.)
        /// </summary>
        Task NotifyStatusChangeAsync(int userId, string entityType, int entityId, string newStatus);

        /// <summary>
        /// Notifier un nouveau message
        /// </summary>
        Task NotifyNewMessageAsync(int recipientId, int senderId, string senderName, string messageContent);

        /// <summary>
        /// Notifier une nouvelle note publiée
        /// </summary>
        Task NotifyNewGradeAsync(int studentId, string courseName, decimal? grade);
    }
}

