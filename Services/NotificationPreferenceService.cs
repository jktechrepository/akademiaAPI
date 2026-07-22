using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour la gestion des préférences de notification
    /// </summary>
    public class NotificationPreferenceService : INotificationPreferenceRepository
    {
        private readonly akademiaDbContext _context;
        private readonly ILogger<NotificationPreferenceService> _logger;

        public NotificationPreferenceService(
            akademiaDbContext context,
            ILogger<NotificationPreferenceService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<NotificationPreference>> GetByUtilisateurAsync(int idUtilisateur)
        {
            return await _context.NotificationPreferences
                .Where(p => p.IdUtilisateur == idUtilisateur && p.Statut)
                .OrderBy(p => p.TypeNotification)
                .ToListAsync();
        }

        public async Task<NotificationPreference?> GetByUtilisateurAndTypeAsync(int idUtilisateur, string typeNotification)
        {
            return await _context.NotificationPreferences
                .FirstOrDefaultAsync(p => 
                    p.IdUtilisateur == idUtilisateur && 
                    p.TypeNotification == typeNotification && 
                    p.Statut);
        }

        public async Task<NotificationPreference> CreateOrUpdateAsync(NotificationPreference preference)
        {
            var existing = await GetByUtilisateurAndTypeAsync(preference.IdUtilisateur, preference.TypeNotification);

            if (existing != null)
            {
                // Mise à jour
                existing.ActiverBDD = preference.ActiverBDD;
                existing.ActiverPush = preference.ActiverPush;
                existing.ActiverSignalR = preference.ActiverSignalR;
                existing.ActiverEmail = preference.ActiverEmail;
                existing.ActiverSMS = preference.ActiverSMS;
                existing.Frequence = preference.Frequence;
                existing.HeureDebut = preference.HeureDebut;
                existing.HeureFin = preference.HeureFin;
                existing.ActiverWeekend = preference.ActiverWeekend;
                existing.DateModification = DateTime.Now;

                await _context.SaveChangesAsync();
                _logger.LogInformation("Préférence de notification mise à jour pour l'utilisateur {UserId}, type: {Type}", 
                    preference.IdUtilisateur, preference.TypeNotification);
                return existing;
            }
            else
            {
                // Création
                preference.DateCreation = DateTime.Now;
                preference.Statut = true;
                _context.NotificationPreferences.Add(preference);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Préférence de notification créée pour l'utilisateur {UserId}, type: {Type}", 
                    preference.IdUtilisateur, preference.TypeNotification);
                return preference;
            }
        }

        public async Task<bool> DeleteAsync(int idPreference)
        {
            var preference = await _context.NotificationPreferences.FindAsync(idPreference);
            if (preference == null)
                return false;

            preference.Statut = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ShouldSendNotificationAsync(int idUtilisateur, string typeNotification, string canal)
        {
            var preference = await GetByUtilisateurAndTypeAsync(idUtilisateur, typeNotification);
            
            // Si aucune préférence, utiliser les valeurs par défaut
            if (preference == null)
            {
                var defaultPref = GetDefaultPreference(idUtilisateur, typeNotification);
                preference = defaultPref;
            }

            // Vérifier le canal
            bool canalActif = canal.ToLower() switch
            {
                "bdd" or "in-app" => preference.ActiverBDD,
                "push" or "fcm" => preference.ActiverPush,
                "signalr" or "realtime" => preference.ActiverSignalR,
                "email" => preference.ActiverEmail,
                "sms" => preference.ActiverSMS,
                _ => true // Par défaut, autoriser
            };

            if (!canalActif)
                return false;

            // Vérifier les heures silencieuses
            var maintenant = DateTime.Now;
            var heureActuelle = maintenant.TimeOfDay;
            var estWeekend = maintenant.DayOfWeek == DayOfWeek.Saturday || maintenant.DayOfWeek == DayOfWeek.Sunday;

            if (estWeekend && !preference.ActiverWeekend)
                return false;

            if (preference.HeureDebut.HasValue && preference.HeureFin.HasValue)
            {
                if (heureActuelle < preference.HeureDebut.Value || heureActuelle > preference.HeureFin.Value)
                    return false;
            }

            return true;
        }

        public NotificationPreference GetDefaultPreference(int idUtilisateur, string typeNotification)
        {
            // Préférences par défaut selon le type
            bool activerPush = typeNotification.ToLower() switch
            {
                "seance" or "cours" => true,  // Les séances sont importantes
                "paiement" => true,            // Les paiements sont importants
                "note" => true,                // Les notes sont importantes
                _ => true                      // Par défaut, activer
            };

            return new NotificationPreference
            {
                IdUtilisateur = idUtilisateur,
                TypeNotification = typeNotification,
                ActiverBDD = true,
                ActiverPush = activerPush,
                ActiverSignalR = true,
                ActiverEmail = false,
                ActiverSMS = false,
                Frequence = "immediat",
                HeureDebut = new TimeSpan(8, 0, 0),
                HeureFin = new TimeSpan(22, 0, 0),
                ActiverWeekend = false,
                Statut = true
            };
        }
    }
}

