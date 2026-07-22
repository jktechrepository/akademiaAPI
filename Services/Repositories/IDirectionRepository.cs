using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IFaculteRepository
    {
        Task<IEnumerable<Faculte>> GetAllAsync();
        Task<Faculte> GetByIdAsync(int id);
        Task<Faculte> GetByNomAsync(string nom);
        Task<IEnumerable<Faculte>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Faculte>> GetByUniversiteAsync(int idUniversite);
        Task<Faculte> CreateAsync(Faculte Faculte);
        Task<Faculte> UpdateAsync(Faculte Faculte);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByNomAsync(string nom);
        Task<bool> ExistsByNomAndSiteAsync(string nom, int idSite);
        Task<IEnumerable<Promotion>> GetPromotionsAsync(int idFaculte);
        Task<bool> ToggleStatutAsync(int id);
        Task<IEnumerable<Faculte>> GetByStatutAsync(bool statut);
    }
}
