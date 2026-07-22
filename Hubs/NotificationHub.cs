using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace akademiaAPI.Hubs
{
    /// <summary>
    /// Hub SignalR pour la gestion des notifications en temps réel
    /// </summary>
    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly ILogger<NotificationHub> _logger;

        public NotificationHub(ILogger<NotificationHub> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Appelé lorsqu'un client se connecte au hub
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            if (!string.IsNullOrEmpty(userId))
            {
                // Ajouter l'utilisateur à un groupe basé sur son ID
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
                
                _logger.LogInformation($"User {userName} (ID: {userId}) connected to NotificationHub. ConnectionId: {Context.ConnectionId}");
            }

            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Appelé lorsqu'un client se déconnecte du hub
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"user_{userId}");
                
                _logger.LogInformation($"User {userName} (ID: {userId}) disconnected from NotificationHub. ConnectionId: {Context.ConnectionId}");
            }

            if (exception != null)
            {
                _logger.LogError(exception, $"User {userName} disconnected with error");
            }

            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Permet à un utilisateur de rejoindre un groupe (site, promotion, etc.)
        /// </summary>
        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
            
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            _logger.LogInformation($"User {userName} joined group: {groupName}");
            
            await Clients.Caller.SendAsync("JoinedGroup", groupName);
        }

        /// <summary>
        /// Permet à un utilisateur de quitter un groupe
        /// </summary>
        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
            
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            _logger.LogInformation($"User {userName} left group: {groupName}");
            
            await Clients.Caller.SendAsync("LeftGroup", groupName);
        }

        /// <summary>
        /// Marquer une notification comme lue
        /// </summary>
        public async Task MarkNotificationAsRead(int notificationId)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            _logger.LogInformation($"User {userId} marked notification {notificationId} as read");
            
            // Le service appellera cette méthode pour confirmer
            await Clients.Caller.SendAsync("NotificationMarkedAsRead", notificationId);
        }

        /// <summary>
        /// Obtenir le statut de connexion
        /// </summary>
        public async Task GetConnectionStatus()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            await Clients.Caller.SendAsync("ConnectionStatus", new
            {
                Connected = true,
                UserId = userId,
                UserName = userName,
                ConnectionId = Context.ConnectionId,
                Timestamp = DateTime.UtcNow
            });
        }
    }
}

