using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;

namespace akademiaAPI.Services.Repositories
{
    public interface IInscriptionRepository
    {
        string GenerateMatriculeEtudiant(string nomSite, CreateInscriptionDto inscriptionDto);
        Task<IEnumerable<Inscription>> GetAllAsync();
        Task<Inscription> GetByIdAsync(int id);
        Task<IEnumerable<Inscription>> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<Inscription>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Inscription>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<Inscription>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<Inscription>> GetByAnneeAccademiqueAsync(int idAnneeAccademique);
        Task<InscriptionResult> CreateInscriptionAsync(CreateInscriptionDto inscriptionDto);
        Task<Inscription> UpdateAsync(Inscription inscription);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ToggleStatutAsync(int id);
    }
}
