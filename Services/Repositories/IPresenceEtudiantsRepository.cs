using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IPresenceEtudiantsRepository
    {
        Task<IEnumerable<PresenceEtudiants>> GetAllAsync();
        Task<PresenceEtudiants> GetByIdAsync(int id);
        Task<PresenceEtudiants> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<PresenceEtudiants>> GetBySeanceAsync(int IdSeance);
        Task<IEnumerable<PresenceEtudiants>> GetByCoursAsync(int idCours);
        Task<IEnumerable<PresenceEtudiants>> GetByDateAsync(DateTime date);
        Task<IEnumerable<PresenceEtudiants>> GetByEtudiantAndDateAsync(int idEtudiant, DateTime date);
        Task<bool> ExistsForStudentSeanceDateAsync(int idEtudiant, int idSeance, DateTime date);
        Task<PresenceEtudiants> CreateAsync(PresenceEtudiants presence);
        Task<PresenceEtudiants> UpdateAsync(PresenceEtudiants presence);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<PresenceEtudiants>> GetBySiteAsync(int idSite);
        Task<IEnumerable<PresenceEtudiants>> GetByUniversiteAsync(int idUniversite);
        Task<bool> ToggleStatutAsync(int id);
    }
}

