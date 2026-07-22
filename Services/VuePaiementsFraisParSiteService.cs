using akademiaAPI.Data;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class VuePaiementsFraisParSiteService : IVuePaiementsFraisParSiteRepository
    {
        private readonly akademiaDbContext _context;

        public VuePaiementsFraisParSiteService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetAllAsync()
        {
            return await _context.VuePaiementsFraisParSite
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<VuePaiementsFraisParSiteDTO?> GetByIdAsync(int idPaiement)
        {
            return await _context.VuePaiementsFraisParSite
                .FirstOrDefaultAsync(p => p.IdPaiement == idPaiement);
        }

        // Filtres par ?cole
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetBySiteAsync(int idSite)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdSite == idSite)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetBySiteNameAsync(string nomSite)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomSite.Contains(nomSite))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTypeSiteAsync(string typeSite)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.TypeSite == typeSite)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par ?l?ve
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdEtudiant == idEtudiant)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantReferenceAsync(Guid referenceEtudiant)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.ReferenceEtudiant == referenceEtudiant)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantMatriculeAsync(string matricule)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.Matricule.Contains(matricule))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantNameAsync(string nomEtudiant)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomCompletFormat.Contains(nomEtudiant) || p.NomCompletOriginal.Contains(nomEtudiant))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantGenreAsync(string genre)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.Genre == genre)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByEtudiantStatutAsync(bool statut)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.StatutEtudiant == statut.ToString())
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par Promotion
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdPromotion == idPromotion)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByPromotionNameAsync(string nomPromotion)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomPromotion.Contains(nomPromotion))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par Departement
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDepartementAsync(int idDepartement)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdDepartement == idDepartement)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDepartementNameAsync(string nomDepartement)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomDepartement.Contains(nomDepartement))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par Faculte
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdFaculte == idFaculte)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFaculteNameAsync(string nomFaculte)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomFaculte.Contains(nomFaculte))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par option
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByOptionAsync(int idOption)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdOption == idOption)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByOptionNameAsync(string nomOption)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomOption.Contains(nomOption))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par tuteur
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTuteurNameAsync(string nomTuteur)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomTuteur.Contains(nomTuteur))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }


        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTuteurContactAsync(string contact)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.TelephoneTuteur == contact)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByTuteurStatutAsync(bool statut)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.StatutTuteur == statut.ToString())
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par frais
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFraisAsync(int idFrais)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdFrais == idFrais)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFraisLibelleAsync(string libelleFrais)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.LibelleFrais.Contains(libelleFrais))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByFraisMontantRangeAsync(double minMontant, double maxMontant)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.MontantFrais >= minMontant && p.MontantFrais <= maxMontant)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par paiement
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByPaiementStatutAsync(string statut)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.StatutPaiement == statut)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByModePaiementAsync(string modePaiement)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.ModePaiement == modePaiement)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDeviseAsync(string devise)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.Devise == devise)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByMontantRangeAsync(double minMontant, double maxMontant)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.Montant >= minMontant && p.Montant <= maxMontant)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDatePaiementRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.DatePaiement >= dateDebut && p.DatePaiement <= dateFin)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByDatePaiementAsync(DateTime datePaiement)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.DatePaiement.Value.Date == datePaiement.Date)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByReferenceTransactionAsync(string referenceTransaction)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.ReferenceTransaction.Contains(referenceTransaction))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Filtres par localisation
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByProvinceAsync(string province)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.ProvinceEtudiant == province || p.ProvinceSite == province)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByVilleAsync(string ville)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.VilleEtudiant == ville || p.VilleSite == ville)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> GetByCommuneAsync(string commune)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.CommuneEtudiant == commune || p.CommuneSite == commune)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Recherche g?n?rale
        public async Task<IEnumerable<VuePaiementsFraisParSiteDTO>> SearchAsync(string searchTerm)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.NomCompletFormat.Contains(searchTerm) ||
                           p.Matricule.Contains(searchTerm) ||
                           p.NomSite.Contains(searchTerm) ||
                           p.NomPromotion.Contains(searchTerm) ||
                           p.NomTuteur.Contains(searchTerm) ||
                           p.LibelleFrais.Contains(searchTerm) ||
                           p.ReferenceTransaction.Contains(searchTerm))
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        // Comptages
        public async Task<int> GetCountBySiteAsync(int idSite)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.IdSite == idSite);
        }

        public async Task<int> GetCountByPromotionAsync(int idPromotion)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.IdPromotion == idPromotion);
        }

        public async Task<int> GetCountByDepartementAsync(int idDepartement)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.IdDepartement == idDepartement);
        }

        public async Task<int> GetCountByFaculteAsync(int idFaculte)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.IdFaculte == idFaculte);
        }

        public async Task<int> GetCountByTuteurAsync(int idTuteur)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.IdTuteur == idTuteur);
        }

        public async Task<int> GetCountByFraisAsync(int idFrais)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.IdFrais == idFrais);
        }

        public async Task<int> GetCountByPaiementStatutAsync(string statut)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.StatutPaiement == statut);
        }

        public async Task<int> GetCountByModePaiementAsync(string modePaiement)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.ModePaiement == modePaiement);
        }

        public async Task<int> GetCountByDatePaiementRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePaiementsFraisParSite
                .CountAsync(p => p.DatePaiement >= dateDebut && p.DatePaiement <= dateFin);
        }

        // Statistiques
        public async Task<double> GetTotalMontantBySiteAsync(int idSite)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.IdSite == idSite && p.Montant.HasValue)
                .SumAsync(p => p.Montant.Value);
        }

        public async Task<double> GetTotalMontantByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.DatePaiement >= dateDebut && p.DatePaiement <= dateFin && p.Montant.HasValue)
                .SumAsync(p => p.Montant.Value);
        }

        public async Task<double> GetTotalMontantByPaiementStatutAsync(string statut)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.StatutPaiement == statut && p.Montant.HasValue)
                .SumAsync(p => p.Montant.Value);
        }

        public async Task<double> GetTotalMontantByModePaiementAsync(string modePaiement)
        {
            return await _context.VuePaiementsFraisParSite
                .Where(p => p.ModePaiement == modePaiement && p.Montant.HasValue)
                .SumAsync(p => p.Montant.Value);
        }
    }
}
