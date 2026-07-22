using akademiaAPI.Models.DTOs;

namespace akademiaAPI.Services.Repositories
{
    public interface IEtudiantParSiteRepository
    {
        Task<IEnumerable<EtudiantParSiteDTO>> GetAllAsync();
        Task<EtudiantParSiteDTO?> GetByIdAsync(int idEtudiant);
        Task<IEnumerable<EtudiantParSiteDTO>> GetBySiteAsync(int idSite);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByFaculteAsync(int idFaculte);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByOptionAsync(int idOption);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByStatutAsync(bool statut);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByGenreAsync(string genre);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByAgeRangeAsync(int minAge, int maxAge);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByProvinceAsync(string province);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByVilleAsync(string ville);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByCommuneAsync(string commune);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByTuteurNameAsync(string nomTuteur);
        Task<IEnumerable<EtudiantParSiteDTO>> GetByTuteurContactAsync(string contact);
        Task<IEnumerable<EtudiantParSiteDTO>> SearchAsync(string searchTerm);
        Task<int> GetCountBySiteAsync(int idSite);
        Task<int> GetCountByPromotionAsync(int idPromotion);
        Task<int> GetCountByFaculteAsync(int idFaculte);
    }
}
