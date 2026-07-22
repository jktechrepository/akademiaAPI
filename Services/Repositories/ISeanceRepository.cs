using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface ISeanceRepository
    {
        Task<IEnumerable<Seance>> GetAllAsync();
        Task<Seance?> GetByIdAsync(int id);
        Task<Seance> CreateAsync(Seance seance);
        Task<Seance?> UpdateAsync(int id, Seance seance);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Seance>> GetByCoursIdAsync(int coursId);
        Task<IEnumerable<Seance>> GetByDateAsync(DateTime date);
        Task<IEnumerable<Seance>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<Seance>> GetSeancesByEtudiantAsync(int idEtudiant);
        Task<bool> ToggleStatutAsync(int id);
    }
}
