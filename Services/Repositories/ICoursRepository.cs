using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface ICoursRepository
    {
        Task<IEnumerable<Cours>> GetAllAsync();
        Task<IEnumerable<Cours>> GetAllBySiteAsync(int idSite);
        Task<IEnumerable<Cours>> GetAllByEnseignantAsync(int idEnseignant, int idUniversite);
        Task<IEnumerable<Cours>> GetAllByUniversiteAsync(int idUniversite);
        Task<Cours> GetByIdAsync(int id);
        Task<IEnumerable<Cours>> GetByPromotionAsync(int idPromotion);
        // Task<IEnumerable<Cours>> GetByProfesseurAsync(int idProfesseur); // Supprimé car nous utilisons maintenant AffectationCours
        Task<Cours> CreateAsync(Cours cours);
        Task<Cours> UpdateAsync(Cours cours);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Note>> GetNotesAsync(int idCours);
        Task<IEnumerable<Evaluation>> GetEvaluationsAsync(int idCours);
        Task<IEnumerable<RessourcePedagogique>> GetRessourcesAsync(int idCours);
        Task<bool> ToggleStatutAsync(int id);
    }
}
