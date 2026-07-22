using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class UserDeviceService : IUserDeviceRepository
    {
        private readonly akademiaDbContext _context;

        public UserDeviceService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UserDevice>> GetAllAsync()
        {
            return await _context.UserDevices
                .Include(ud => ud.Utilisateur)
                .Where(ud => ud.Statut == true)
                .OrderByDescending(ud => ud.DateEnregistrement)
                .ToListAsync();
        }

        public async Task<UserDevice?> GetByIdAsync(int id)
        {
            return await _context.UserDevices
                .Include(ud => ud.Utilisateur)
                .Where(ud => ud.Statut == true)
                .FirstOrDefaultAsync(ud => ud.IdUserDevice == id);
        }

        public async Task<IEnumerable<UserDevice>> GetByUtilisateurIdAsync(int idUtilisateur)
        {
            return await _context.UserDevices
                .Where(ud => ud.IdUtilisateur == idUtilisateur)
                .Where(ud => ud.Statut == true)
                .OrderByDescending(ud => ud.DateDerniereUtilisation)
                .ToListAsync();
        }

        public async Task<UserDevice?> GetByFcmTokenAsync(string fcmToken)
        {
            return await _context.UserDevices
                .Include(ud => ud.Utilisateur)
                .FirstOrDefaultAsync(ud => ud.FcmToken == fcmToken);
        }

        public async Task<UserDevice> CreateAsync(UserDevice userDevice)
        {
            userDevice.DateEnregistrement = DateTime.Now;
            userDevice.DateDerniereUtilisation = DateTime.Now;
            userDevice.Statut = true;

            _context.UserDevices.Add(userDevice);
            await _context.SaveChangesAsync();
            return userDevice;
        }

        /// <summary>
        /// Crée ou met à jour un device pour un utilisateur
        /// ✅ CORRIGÉ: Recherche par UserId + DeviceType pour permettre plusieurs devices par utilisateur
        /// ✅ CORRIGÉ: Validation des données pour éviter les valeurs "string" par défaut
        /// </summary>
        public async Task<UserDevice> CreateOrUpdateAsync(int idUtilisateur, string fcmToken, string? deviceType, string? deviceModel, string? osVersion)
        {
            // 🚨 VALIDATION: Rejeter les valeurs par défaut "string"
            if (string.IsNullOrWhiteSpace(fcmToken) || fcmToken == "string" || fcmToken == "null")
            {
                throw new ArgumentException("FCM Token invalide", nameof(fcmToken));
            }

            if (string.IsNullOrWhiteSpace(deviceType) || deviceType == "string" || deviceType == "null")
            {
                throw new ArgumentException("Device Type invalide", nameof(deviceType));
            }

            // ✅ CORRIGÉ: Chercher par UserId + DeviceType (au lieu de FCM Token uniquement)
            // Cela permet à un utilisateur d'avoir plusieurs devices (ex: Android + iOS)
            var existingDevice = await _context.UserDevices
                .FirstOrDefaultAsync(ud => ud.IdUtilisateur == idUtilisateur && ud.DeviceType == deviceType);

            if (existingDevice != null)
            {
                // Mettre à jour le device existant pour ce type
                existingDevice.FcmToken = fcmToken; // Le token peut changer
                existingDevice.DeviceModel = deviceModel ?? existingDevice.DeviceModel;
                existingDevice.OsVersion = osVersion ?? existingDevice.OsVersion;
                existingDevice.DateDerniereUtilisation = DateTime.Now;
                existingDevice.Statut = true;

                await _context.SaveChangesAsync();
                return existingDevice;
            }
            else
            {
                // Créer un nouveau device pour ce type
                var newDevice = new UserDevice
                {
                    IdUtilisateur = idUtilisateur,
                    FcmToken = fcmToken,
                    DeviceType = deviceType,
                    DeviceModel = deviceModel ?? "Unknown",
                    OsVersion = osVersion ?? "Unknown",
                    DateEnregistrement = DateTime.Now,
                    DateDerniereUtilisation = DateTime.Now,
                    Statut = true
                };

                _context.UserDevices.Add(newDevice);
                await _context.SaveChangesAsync();
                return newDevice;
            }
        }

        public async Task<UserDevice?> UpdateAsync(UserDevice userDevice)
        {
            var existingDevice = await _context.UserDevices.FindAsync(userDevice.IdUserDevice);
            if (existingDevice == null)
                return null;

            _context.Entry(existingDevice).CurrentValues.SetValues(userDevice);
            existingDevice.DateDerniereUtilisation = DateTime.Now;
            await _context.SaveChangesAsync();
            return existingDevice;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var device = await _context.UserDevices.FindAsync(id);
            if (device == null)
                return false;

            _context.UserDevices.Remove(device);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByFcmTokenAsync(string fcmToken)
        {
            var device = await _context.UserDevices
                .FirstOrDefaultAsync(ud => ud.FcmToken == fcmToken);
            
            if (device == null)
                return false;

            _context.UserDevices.Remove(device);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.UserDevices.AnyAsync(ud => ud.IdUserDevice == id);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var device = await _context.UserDevices.FindAsync(id);
            if (device == null)
                return false;

            device.Statut = !device.Statut;
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Récupère tous les tokens FCM actifs d'un utilisateur
        /// </summary>
        public async Task<List<string>> GetActiveTokensByUtilisateurIdAsync(int idUtilisateur)
        {
            return await _context.UserDevices
                .Where(ud => ud.IdUtilisateur == idUtilisateur)
                .Where(ud => ud.Statut == true)
                .Select(ud => ud.FcmToken)
                .ToListAsync();
        }

        /// <summary>
        /// Récupère tous les tokens FCM actifs des utilisateurs ayant un rôle spécifique
        /// </summary>
        public async Task<List<string>> GetActiveTokensByRoleAsync(int idRole)
        {
            return await _context.UserDevices
                .Where(ud => ud.Utilisateur.IdRole == idRole)
                .Where(ud => ud.Statut == true)
                .Where(ud => ud.Utilisateur.Statut == true)
                .Select(ud => ud.FcmToken)
                .Distinct()
                .ToListAsync();
        }

        /// <summary>
        /// Récupère tous les tokens FCM actifs des utilisateurs d'une université
        /// </summary>
        public async Task<List<string>> GetActiveTokensByUniversiteAsync(int idUniversite)
        {
            return await _context.UserDevices
                .Where(ud => ud.Utilisateur.IdUniversite == idUniversite)
                .Where(ud => ud.Statut == true)
                .Where(ud => ud.Utilisateur.Statut == true)
                .Select(ud => ud.FcmToken)
                .Distinct()
                .ToListAsync();
        }

        /// <summary>
        /// Désactive les anciens devices d'un utilisateur (garde seulement le device actuel actif)
        /// Utile pour éviter d'envoyer des notifications à d'anciens devices
        /// </summary>
        public async Task<bool> DeactivateOldDevicesAsync(int idUtilisateur, string currentFcmToken)
        {
            var oldDevices = await _context.UserDevices
                .Where(ud => ud.IdUtilisateur == idUtilisateur)
                .Where(ud => ud.FcmToken != currentFcmToken)
                .ToListAsync();

            foreach (var device in oldDevices)
            {
                device.Statut = false;
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}

