using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IDepartementRepository
    {
        Task<IEnumerable<Departement>> GetAllAsync();
        Task<Departement> GetByIdAsync(int id);
        Task<Departement> GetByNomAsync(string nom);
        Task<IEnumerable<Departement>> GetAllBySiteAsync(int id);
        Task<IEnumerable<Departement>> GetAllByUniversiteAsync(int id);
        Task<IEnumerable<Departement>> GetByStatutAsync(bool statut);
        Task<Departement> CreateAsync(Departement departement);
        Task<Departement> UpdateAsync(Departement departement);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByNomAsync(string nom);
        Task<IEnumerable<Promotion>> GetPromotionsAsync(int idDepartement);
        Task<bool> ToggleStatutAsync(int id);
        Task<IEnumerable<Departement>> GetByFaculteAsync(int idFaculte);
    }
}
