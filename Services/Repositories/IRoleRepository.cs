using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role> GetByIdAsync(int id);
        Task<Role> GetByNomAsync(string nom);
        Task<Role> CreateAsync(Role role);
        Task<Role> UpdateAsync(Role role);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByNomAsync(string nom);
        Task<IEnumerable<Utilisateur>> GetUtilisateursAsync(int idRole);
        Task<bool> ToggleStatutAsync(int id);
    }
}
