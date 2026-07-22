using akademiaAPI.Models.DTOs;

namespace akademiaAPI.Services.Repositories
{
    public interface IVuePaiementsFraisParSiteRepository
    {
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetAllAsync();
        Task<VuePaiementsFraisParSiteDTO?> GetByIdAsync(int idPaiement);

        // Filtres par �cole
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetBySiteAsync(int idSite);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetBySiteNameAsync(string nomSite);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTypeSiteAsync(string typeSite);

        // Filtres par �l�ve
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantReferenceAsync(Guid referenceEtudiant);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantMatriculeAsync(string matricule);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantNameAsync(string nomEtudiant);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantGenreAsync(string genre);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantStatutAsync(bool statut);

        // Filtres par Promotion
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByPromotionAsync(int idPromotion);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByPromotionNameAsync(string nomPromotion);

        // Filtres par Departement
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDepartementAsync(int idDepartement);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDepartementNameAsync(string nomDepartement);

        // Filtres par Faculte
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFaculteAsync(int idFaculte);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFaculteNameAsync(string nomFaculte);

        // Filtres par option
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByOptionAsync(int idOption);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByOptionNameAsync(string nomOption);

        // Filtres par tuteur
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTuteurNameAsync(string nomTuteur);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTuteurContactAsync(string contact);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTuteurStatutAsync(bool statut);

        // Filtres par frais
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFraisAsync(int idFrais);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFraisLibelleAsync(string libelleFrais);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFraisMontantRangeAsync(double minMontant, double maxMontant);

        // Filtres par paiement
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByPaiementStatutAsync(string statut);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByModePaiementAsync(string modePaiement);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDeviseAsync(string devise);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByMontantRangeAsync(double minMontant, double maxMontant);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDatePaiementRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDatePaiementAsync(DateTime datePaiement);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByReferenceTransactionAsync(string referenceTransaction);

        // Filtres par localisation
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByProvinceAsync(string province);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByVilleAsync(string ville);
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByCommuneAsync(string commune);

        // Recherche g�n�rale
        Task<IEnumerable<VuePaiementsFraisParSiteDTO>> SearchAsync(string searchTerm);

        // Comptages
        Task<int> GetCountBySiteAsync(int idSite);
        Task<int> GetCountByPromotionAsync(int idPromotion);
        Task<int> GetCountByDepartementAsync(int idDepartement);
        Task<int> GetCountByFaculteAsync(int idFaculte);
        Task<int> GetCountByTuteurAsync(int idTuteur);
        Task<int> GetCountByFraisAsync(int idFrais);
        Task<int> GetCountByPaiementStatutAsync(string statut);
        Task<int> GetCountByModePaiementAsync(string modePaiement);
        Task<int> GetCountByDatePaiementRangeAsync(DateTime dateDebut, DateTime dateFin);

        // Statistiques
        Task<double> GetTotalMontantBySiteAsync(int idSite);
        Task<double> GetTotalMontantByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<double> GetTotalMontantByPaiementStatutAsync(string statut);
        Task<double> GetTotalMontantByModePaiementAsync(string modePaiement);
    }
}
