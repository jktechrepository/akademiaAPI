using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface INotificationRepository
    {
        Task<IEnumerable<Notification>> GetAllAsync();
        Task<Notification> GetByIdAsync(int id);
        Task<IEnumerable<Notification>> GetByDestinataireAsync(int idDestinataire);
        Task<IEnumerable<Notification>> GetByExpediteurAsync(int idExpediteur);
        Task<IEnumerable<Notification>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Notification>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<Notification>> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<Notification>> GetByCoursAsync(int idCours);
        Task<IEnumerable<Notification>> GetByTypeAsync(string typeNotification);
        Task<IEnumerable<Notification>> GetNonLuesAsync(int idDestinataire);
        Task<IEnumerable<Notification>> GetLuesAsync(int idDestinataire);
        Task<IEnumerable<Notification>> GetByDateCreationAsync(DateTime date);
        Task<IEnumerable<Notification>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<Notification> CreateAsync(Notification notification);
        Task<Notification> UpdateAsync(Notification notification);
        Task<bool> MarquerCommeLueAsync(int idNotification);
        Task<bool> MarquerCommeNonLueAsync(int idNotification);
        Task<bool> MarquerToutesCommeLuesAsync(int idDestinataire);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<int> GetNombreNonLuesAsync(int idDestinataire);
        Task<bool> ToggleStatutAsync(int id);
    }
}
