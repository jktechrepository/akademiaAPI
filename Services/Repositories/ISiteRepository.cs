using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface ISiteRepository
    {
        Task<IEnumerable<Site>> GetAllAsync();

        Task<Site> GetByIdAsync(int id);

        Task<IEnumerable<Site>> GetByIdUniversiteAsync(int id);
        Task<Site> GetByNomAsync(string nom);
       // Task<Site> GetByCodeAsync(string code);
       // Task<IEnumerable<Site>> GetByStatutAsync(bool statut);
        Task<Site> CreateAsync(Site site);
        Task<Site> UpdateAsync(Site site);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByNomAsync(string nom);
     //   Task<bool> ExistsByCodeAsync(string code);
        Task<IEnumerable<Promotion>> GetPromotionsAsync(int idSite);
        Task<IEnumerable<Utilisateur>> GetUtilisateursAsync(int idSite);
        Task<IEnumerable<Departement>> GetDepartementsAsync(int idSite);
        Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idSite);
        Task<IEnumerable<GroupeMessage>> GetGroupesMessagesAsync(int idSite);
        Task<bool> ToggleStatutAsync(int id);
        Task<IEnumerable<Site>> GetByTypeAsync(string type);
        Task<IEnumerable<Site>> GetByProvinceAsync(string province);
        Task<IEnumerable<Site>> GetByVilleAsync(string ville);
        Task<IEnumerable<Site>> GetByCommuneAsync(string commune);
        Task<IEnumerable<Site>> GetByStatutAsync(bool statut);
        Task<IEnumerable<Site>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<Faculte>> GetFacultesAsync(int idSite);
        Task<IEnumerable<GroupeMessage>> GetGroupeMessagesAsync(int idSite);
    }
}
