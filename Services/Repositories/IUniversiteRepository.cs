using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IUniversiteRepository
    {
        Task<IEnumerable<Universite>> GetAllAsync();
        Task<Universite?> GetByIdAsync(int id);
        Task<Universite> CreateAsync(Universite universite);
        Task<Universite?> UpdateAsync(int id, Universite universite);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<Universite?> GetByNomAsync(string nom);
        Task<bool> ExistsByNomAsync(string nom);
        Task<IEnumerable<Utilisateur>> GetUtilisateursAsync(int idUniversite);
        Task<IEnumerable<Utilisateur>> GetAdminUsersAsync(int idUniversite);
        Task<bool> ToggleStatutAsync(int id);
    }
}
