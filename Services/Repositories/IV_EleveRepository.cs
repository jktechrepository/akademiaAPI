using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IV_EtudiantRepository
    {
        Task<IEnumerable<V_Etudiant>> GetAllAsync();
        Task<V_Etudiant> GetByIdAsync(int id);
        Task<V_Etudiant> GetByReferenceAsync(Guid reference);
        Task<V_Etudiant> GetByMatriculeAsync(string matricule);
        Task<IEnumerable<V_Etudiant>> GetBySiteAsync(int idSite);
        Task<IEnumerable<V_Etudiant>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<V_Etudiant>> GetByStatutAsync(bool statut);
        Task<IEnumerable<V_Etudiant>> GetByGenreAsync(string genre);
        Task<IEnumerable<V_Etudiant>> GetByNationaliteAsync(string nationalite);
        Task<IEnumerable<V_Etudiant>> GetByProvinceAsync(string province);
        Task<IEnumerable<V_Etudiant>> GetByVilleAsync(string ville);
        Task<IEnumerable<V_Etudiant>> GetByCommuneAsync(string commune);
        Task<IEnumerable<V_Etudiant>> GetByTuteurNameAsync(string nomTuteur);
        Task<IEnumerable<V_Etudiant>> GetByDateCreationAsync(DateTime date);
        Task<IEnumerable<V_Etudiant>> GetByDateCreationRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<V_Etudiant>> GetByDateNaissanceAsync(DateTime dateNaissance);
        Task<IEnumerable<V_Etudiant>> GetByDateNaissanceRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<V_Etudiant>> GetByNomCompletAsync(string nomComplet);
        Task<IEnumerable<V_Etudiant>> GetByNomAsync(string nom);
        Task<IEnumerable<V_Etudiant>> GetByPrenomAsync(string prenom);
        Task<IEnumerable<V_Etudiant>> GetByLieuNaissanceAsync(string lieuNaissance);
        Task<IEnumerable<V_Etudiant>> GetByDepartementAsync(int idDepartement);
        Task<IEnumerable<V_Etudiant>> GetByOptionAsync(int idOption);
        Task<IEnumerable<V_Etudiant>> GetByStatutTuteurAsync(bool statutTuteur);
        Task<IEnumerable<V_Etudiant>> GetByTelephoneTuteurAsync(string telephoneTuteur);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByReferenceAsync(Guid reference);
        Task<bool> ExistsByMatriculeAsync(string matricule);
        Task<int> GetCountAsync();
        Task<int> GetCountBySiteAsync(int idSite);
        Task<int> GetCountByPromotionAsync(int idPromotion);
        Task<int> GetCountByTuteurAsync(int idTuteur);
        Task<int> GetCountByStatutAsync(bool statut);
        Task<int> GetCountByGenreAsync(string genre);
    }
}
