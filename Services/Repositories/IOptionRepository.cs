using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IOptionRepository
    {
        Task<IEnumerable<Option>> GetAllAsync();
        Task<Option> GetByIdAsync(int id);
        Task<Option> GetByNomAsync(string nom);
        Task<IEnumerable<Option>> GetByDepartementAsync(int idDepartement);
        Task<IEnumerable<Option>> GetByFaculteAsync(int idDepartement);
        Task<IEnumerable<Option>> GetBySiteAsync(int idDepartement);
        Task<IEnumerable<Option>> GetByUniversiteAsync(int idDepartement);
        // Task<IEnumerable<Option>> GetByCycleEnseignementAsync(string cycle);
        Task<Option> CreateAsync(Option option);
        Task<Option> UpdateAsync(Option option);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByNomAsync(string nom);
        Task<IEnumerable<Promotion>> GetPromotionsAsync(int idOption);
        Task<bool> ToggleStatutAsync(int id);
    }
}
