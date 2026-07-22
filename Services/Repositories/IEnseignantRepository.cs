using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IEnseignantRepository
    {
        Task<IEnumerable<Enseignant>> GetAllAsync();
        Task<Enseignant> GetByIdAsync(int id);
        Task<Enseignant> GetByMatriculeAsync(string matricule);
        Task<IEnumerable<Enseignant>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<Enseignant>> GetBySpecialiteAsync(string specialite);

        Task<IEnumerable<Enseignant>> GetByTypeEngagementAsync(string typeEngagement);
        Task<IEnumerable<Enseignant>> GetByStatutAsync(bool statut);
        Task<Enseignant> CreateAsync(Enseignant enseignant);
        Task<Enseignant> UpdateAsync(Enseignant enseignant);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByMatriculeAsync(string matricule);
        Task<bool> ToggleStatutAsync(int id);
    }
}
