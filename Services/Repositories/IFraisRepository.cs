using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IFraisRepository
    {
        Task<IEnumerable<Frais>> GetAllAsync();
        Task<IEnumerable<Frais>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Frais>> GetByUniversiteAsync(int idUniversite);        Task<Frais> GetByIdAsync(int id);
        Task<Frais> GetByLibelleFraisAsync(string libelleFrais);
        Task<IEnumerable<Frais>> GetByFaculteAsync(int idFaculte);
        Task<IEnumerable<Frais>> GetByDepartementAsync(int idDepartement);
        Task<IEnumerable<Frais>> GetByOptionAsync(int idOption);
        Task<IEnumerable<Frais>> GetByPromotionAsync(int idPromotion);
       // Task<IEnumerable<Frais>> GetByTypeAsync(string type);
      //  Task<IEnumerable<Frais>> GetByMontantAsync(decimal montant);
      //  Task<IEnumerable<Frais>> GetByStatutAsync(bool statut);
        Task<Frais> CreateAsync(Frais frais);
        Task<Frais> UpdateAsync(Frais frais);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByLibelleFraisAsync(string libelleFrais);
        Task<IEnumerable<Paiement>> GetPaiementsAsync(int idFrais);
        Task<bool> ToggleStatutAsync(int id);
    }
}
