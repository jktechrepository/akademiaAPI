using akademiaAPI.Models;
using akademiaAPI.Models.Pagination;

namespace akademiaAPI.Services.Repositories
{
    public interface IEtudiantRepository
    {
        Task<IEnumerable<Etudiant>> GetAllAsync();
        
        // 🚀 OPTIMISATION: Version paginée de GetAll
        Task<PagedList<Etudiant>> GetAllPagedAsync(PaginationParameters parameters);
        
        Task<Etudiant> GetByIdAsync(int id);
        Task<Etudiant> GetByReferenceAsync(Guid reference);
        Task<Etudiant> GetBySerialNumberAsync(string serialNumber);
        Task<IEnumerable<Etudiant>> GetByUniversiteIdAsync(int idUniversite);
        Task<Etudiant> CreateAsync(Etudiant Etudiant);
        Task<Etudiant> UpdateAsync(Etudiant Etudiant);
        Task<Etudiant> UpdateSerialNumberAsync(int id, string serialNumber);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByReferenceAsync(Guid reference);

        // Méthodes de recherche par critères
        Task<IEnumerable<Etudiant>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<Etudiant>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Etudiant>> GetByStatutAsync(bool statut);

        // Méthodes pour récupérer les données associées
        Task<IEnumerable<Note>> GetNotesAsync(int idEtudiant);
        Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idEtudiant);
        Task<IEnumerable<Paiement>> GetPaiementsAsync(int idEtudiant);
      //  Task<IEnumerable<Presence>> GetPresencesAsync(int idEtudiant);
        Task<IEnumerable<Document>> GetDocumentsAsync(int idEtudiant);
        Task<bool> ToggleStatutAsync(int id);
    }
}
