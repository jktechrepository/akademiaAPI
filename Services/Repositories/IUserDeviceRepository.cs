using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IUserDeviceRepository
    {
        Task<IEnumerable<UserDevice>> GetAllAsync();
        Task<UserDevice?> GetByIdAsync(int id);
        Task<IEnumerable<UserDevice>> GetByUtilisateurIdAsync(int idUtilisateur);
        Task<UserDevice?> GetByFcmTokenAsync(string fcmToken);
        Task<UserDevice> CreateAsync(UserDevice userDevice);
        Task<UserDevice> CreateOrUpdateAsync(int idUtilisateur, string fcmToken, string? deviceType, string? deviceModel, string? osVersion);
        Task<UserDevice?> UpdateAsync(UserDevice userDevice);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteByFcmTokenAsync(string fcmToken);
        Task<bool> ExistsAsync(int id);
        Task<bool> ToggleStatutAsync(int id);
        Task<List<string>> GetActiveTokensByUtilisateurIdAsync(int idUtilisateur);
        Task<List<string>> GetActiveTokensByRoleAsync(int idRole);
        Task<List<string>> GetActiveTokensByUniversiteAsync(int idUniversite);
        Task<bool> DeactivateOldDevicesAsync(int idUtilisateur, string currentFcmToken);
    }
}

