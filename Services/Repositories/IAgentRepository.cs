using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour la gestion des Agents (personnel non-enseignant)
    /// </summary>
    public interface IAgentRepository
    {
        // CRUD DE BASE
        Task<IEnumerable<Agent>> GetAllAsync();
        Task<Agent> GetByIdAsync(int id);
        Task<Agent> GetByMatriculeAsync(string matricule);
        Task<Agent> CreateAsync(Agent agent);
        Task<Agent> UpdateAsync(Agent agent);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        // RECHERCHES SPÉCIFIQUES
        Task<IEnumerable<Agent>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<Agent>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Agent>> GetByTypeAgentAsync(string typeAgent);
        Task<IEnumerable<Agent>> GetByFonctionAsync(string fonction);
        Task<IEnumerable<Agent>> GetByDepartementAsync(string departement);
        Task<IEnumerable<Agent>> GetByTypeContratAsync(string typeContrat);
        Task<IEnumerable<Agent>> GetByEmailAsync(string email);
        Task<IEnumerable<Agent>> GetByTelephoneAsync(string telephone);

        // RECHERCHES AVANCÉES
        Task<IEnumerable<Agent>> SearchAsync(string searchTerm);
        Task<IEnumerable<Agent>> GetActifsAsync(); // Agents avec Statut = true
        Task<IEnumerable<Agent>> GetInactifsAsync(); // Agents avec Statut = false
        Task<IEnumerable<Agent>> GetByDateEmbaucheRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<Agent>> GetContratExpirantAsync(DateTime dateReference, int joursAvance);

        // STATISTIQUES
        Task<int> CountByTypeAsync(string typeAgent);
        Task<int> CountByUniversiteAsync(int idUniversite);
        Task<int> CountBySiteAsync(int idSite);
        Task<Dictionary<string, int>> GetStatistiquesByTypeAsync();

        // BULK OPERATIONS
        Task<List<Agent>> CreateBulkAsync(List<Agent> agents);
        Task<bool> UpdateBulkAsync(List<Agent> agents);

        // GESTION DU COMPTE UTILISATEUR
        Task<Agent> CreateWithUserAccountAsync(Agent agent, string? motDePasse = null);
    }
}

