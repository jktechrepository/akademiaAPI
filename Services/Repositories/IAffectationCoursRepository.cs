using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IAffectationCoursRepository
    {
        Task<IEnumerable<AffectationCours>> GetAllAsync();
        Task<AffectationCours?> GetByIdAsync(int id);
        Task<AffectationCours> CreateAsync(AffectationCours affectationCours);
        Task<AffectationCours> UpdateAsync(AffectationCours affectationCours);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        
        // Méthodes spécifiques
        Task<IEnumerable<AffectationCours>> GetByEnseignantAsync(int idEnseignant);
        Task<IEnumerable<AffectationCours>> GetByCoursAsync(int idCours);
        Task<IEnumerable<AffectationCours>> GetByAnneeAccademiqueAsync(int idAnneeAccademique);
        Task<IEnumerable<AffectationCours>> GetByEnseignantAndAnneeAccademiqueAsync(int idEnseignant, int idAnneeAccademique);
        Task<IEnumerable<AffectationCours>> GetByCoursAndAnneeAccademiqueAsync(int idCours, int idAnneeAccademique);
        Task<IEnumerable<AffectationCours>> GetActivesAsync();
        Task<IEnumerable<AffectationCours>> GetActivesByEnseignantAsync(int idEnseignant);
        Task<IEnumerable<AffectationCours>> GetActivesByCoursAsync(int idCours);
        Task<bool> ExistsActiveAffectationAsync(int idEnseignant, int idCours, int idAnneeAccademique);
        Task<bool> ToggleStatutAsync(int id);
    }
}
