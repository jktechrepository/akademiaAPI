using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IPaiementRepository
    {
        Task<IEnumerable<Paiement>> GetAllAsync();
        Task<Paiement> GetByIdAsync(int id);
        Task<Paiement> GetByReferenceAsync(string reference);
        Task<IEnumerable<Paiement>> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<Paiement>> GetByUtilisateurAsync(int idUtilisateur);
        Task<IEnumerable<Paiement>> GetByFraisAsync(int idFrais);
        Task<IEnumerable<Paiement>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Paiement>> GetByUniversiteAsync(int idSite);
        Task<IEnumerable<Paiement>> GetByModePaiementAsync(string modePaiement);
        Task<IEnumerable<Paiement>> GetByStatutAsync(string statut);
        Task<IEnumerable<Paiement>> GetByDatePaiementAsync(DateTime date);
        Task<IEnumerable<Paiement>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<Paiement> CreateAsync(Paiement paiement);
        Task<Paiement> UpdateAsync(Paiement paiement);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByReferenceAsync(string reference);
        Task<bool> ToggleStatutAsync(int id);
    }
}
