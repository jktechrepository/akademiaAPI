using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class NotificationService : INotificationRepository
    {
        private readonly akademiaDbContext _context;
        private readonly ISignalRNotificationService? _signalRService;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(
            akademiaDbContext context,
            ILogger<NotificationService> logger,
            ISignalRNotificationService? signalRService = null)
        {
            _context = context;
            _logger = logger;
            _signalRService = signalRService;
        }

        public async Task<IEnumerable<Notification>> GetAllAsync()
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<Notification> GetByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(n => n.IdNotification == id);
        }

        public async Task<IEnumerable<Notification>> GetByDestinataireAsync(int idDestinataire)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdDestinataire == idDestinataire)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByExpediteurAsync(int idExpediteur)
        {
            return await _context.Notifications
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdExpediteur == idExpediteur)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetBySiteAsync(int idSite)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdSite == idSite)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByCoursAsync(int idCours)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdCours == idCours)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByTypeAsync(string typeNotification)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.TypeNotification == typeNotification)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetNonLuesAsync(int idDestinataire)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdDestinataire == idDestinataire && !n.EstLue)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetLuesAsync(int idDestinataire)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdDestinataire == idDestinataire && n.EstLue)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByDateCreationAsync(DateTime date)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.DateCreation.Date == date.Date)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.DateCreation >= dateDebut && n.DateCreation <= dateFin)
                .Where(e => e.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<Notification> CreateAsync(Notification notification)
        {
            notification.DateCreation = DateTime.Now;
            notification.EstLue = false;
            notification.EstActive = true;
            
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            
            // 🔔 SignalR: Envoyer la notification en temps réel
            try
            {
                if (_signalRService != null && notification.IdDestinataire.HasValue)
                {
                    // Recharger avec les includes pour SignalR
                    var notificationComplete = await _context.Notifications
                        .Include(n => n.Expediteur)
                        .Include(n => n.Destinataire)
                        .Include(n => n.Site)
                        .Include(n => n.Promotion)
                        .Include(n => n.Etudiant)
                        .Include(n => n.Cours)
                        .Include(n => n.AnneeAccademique)
                        .FirstOrDefaultAsync(n => n.IdNotification == notification.IdNotification);
                    
                    if (notificationComplete != null)
                    {
                        await _signalRService.SendNotificationToUserAsync(
                            notification.IdDestinataire.Value,
                            notificationComplete);
                        
                        _logger.LogInformation($"Notification {notification.IdNotification} sent via SignalR to user {notification.IdDestinataire}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error sending notification {notification.IdNotification} via SignalR");
                // Ne pas faire échouer la création de notification si SignalR échoue
            }
            
            return notification;
        }

        public async Task<Notification> UpdateAsync(Notification notification)
        {
            var existingNotification = await _context.Notifications.FindAsync(notification.IdNotification);
            if (existingNotification == null)
                return null;

            _context.Entry(existingNotification).CurrentValues.SetValues(notification);
            await _context.SaveChangesAsync();
            return existingNotification;
        }

        public async Task<bool> MarquerCommeLueAsync(int idNotification)
        {
            var notification = await _context.Notifications.FindAsync(idNotification);
            if (notification == null)
                return false;

            notification.EstLue = true;
            notification.DateLecture = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarquerCommeNonLueAsync(int idNotification)
        {
            var notification = await _context.Notifications.FindAsync(idNotification);
            if (notification == null)
                return false;

            notification.EstLue = false;
            notification.DateLecture = null;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarquerToutesCommeLuesAsync(int idDestinataire)
        {
            var notifications = await _context.Notifications
                .Where(n => n.IdDestinataire == idDestinataire && !n.EstLue)
                .ToListAsync();

            if (!notifications.Any())
                return true;

            foreach (var notification in notifications)
            {
                notification.EstLue = true;
                notification.DateLecture = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return false;

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Notifications.AnyAsync(n => n.IdNotification == id);
        }

        public async Task<int> GetNombreNonLuesAsync(int idDestinataire)
        {
            return await _context.Notifications
                .Where(e => e.Statut == true)
                .CountAsync(n => n.IdDestinataire == idDestinataire && !n.EstLue);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return false;

            notification.Statut = !notification.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
