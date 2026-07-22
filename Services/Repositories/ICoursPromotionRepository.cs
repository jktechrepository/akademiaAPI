using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface ICoursPromotionRepository
    {
        // CRUD Operations
        Task<IEnumerable<CoursPromotion>> GetAllAsync();
        Task<CoursPromotion?> GetByIdAsync(int id);
        Task<CoursPromotion> CreateAsync(CoursPromotion coursPromotion);
        Task<CoursPromotion> UpdateAsync(CoursPromotion coursPromotion);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        // Specific queries
        Task<IEnumerable<CoursPromotion>> GetByCoursAsync(int idCours);
        Task<IEnumerable<CoursPromotion>> GetByPromotionAsync(int idPromotion);
        Task<CoursPromotion?> GetByCoursAndPromotionAsync(int idCours, int idPromotion);
        Task<IEnumerable<CoursPromotion>> GetActiveAsync();
        Task<IEnumerable<CoursPromotion>> GetInactiveAsync();

        // Bulk operations
        Task<IEnumerable<CoursPromotion>> CreateMultipleAsync(IEnumerable<CoursPromotion> coursPromotions);
        Task<bool> DeleteByCoursAsync(int idCours);
        Task<bool> DeleteByPromotionAsync(int idPromotion);
        Task<bool> ActivateAsync(int id);
        Task<bool> DeactivateAsync(int id);
        Task<bool> ToggleStatutAsync(int id);
    }
}
