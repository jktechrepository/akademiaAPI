using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IAnneeAccademiqueRepository
    {
        Task<IEnumerable<AnneeAccademique>> GetAllAsync();
        Task<AnneeAccademique> GetByIdAsync(int id);
        Task<AnneeAccademique> GetByLibelleAsync(string libelle);
        Task<IEnumerable<AnneeAccademique>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<AnneeAccademique>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<AnneeAccademique>> GetActivesAsync();
        Task<AnneeAccademique> GetAnneeCouranteAsync(int idUniversite);
        Task<AnneeAccademique> CreateAsync(AnneeAccademique anneeAccademique);
        Task<AnneeAccademique> UpdateAsync(AnneeAccademique anneeAccademique);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByLibelleAsync(string libelle);
        Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idAnneeAccademique);
        Task<IEnumerable<Note>> GetNotesAsync(int idAnneeAccademique);
        Task<IEnumerable<Notification>> GetNotificationsAsync(int idAnneeAccademique);
        Task<bool> ToggleStatutAsync(int id);
    }
}
