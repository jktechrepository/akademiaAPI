using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IPromotionRepository
    {
        Task<IEnumerable<Promotion>> GetAllAsync();
        Task<Promotion> GetByIdAsync(int id);
        Task<Promotion> GetByNomAsync(string nom);
        Task<IEnumerable<Promotion>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Promotion>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<Promotion>> GetByDepartementAsync(int idDepartement);
        Task<IEnumerable<Promotion>> GetByOptionAsync(int idOption);
        Task<IEnumerable<Promotion>> GetWithoutDepartementAsync();
        Task<IEnumerable<Promotion>> GetWithoutOptionAsync();
        //Task<IEnumerable<Promotion>> GetByStatutAsync(bool statut);
        Task<Promotion> CreateAsync(Promotion Promotion);
        Task<Promotion> UpdateAsync(Promotion Promotion);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByNomAsync(string nom);
        Task<IEnumerable<Etudiant>> GetEtudiantsAsync(int idPromotion);
        Task<IEnumerable<Cours>> GetCoursAsync(int idPromotion);
        Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idPromotion);
      //  Task<IEnumerable<Frais>> GetFraisAsync(int idPromotion);
        Task<IEnumerable<Evaluation>> GetEvaluationsAsync(int idPromotion);
        Task<bool> ToggleStatutAsync(int id);
        Task<IEnumerable<Promotion>> GetByStatutAsync(bool statut);
        Task<IEnumerable<Promotion>> GetByFaculteAsync(int idFaculte);
        Task<IEnumerable<Frais>> GetFraisAsync(int idPromotion);
    }
}
