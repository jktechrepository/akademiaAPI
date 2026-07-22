using akademiaAPI.Data;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class EtudiantParSiteService : IEtudiantParSiteRepository
    {
        private readonly akademiaDbContext _context;

        public EtudiantParSiteService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetAllAsync()
        {
            return await _context.EtudiantParSite
                .OrderBy(e => e.NomCompletEtudiant)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<EtudiantParSiteDTO?> GetByIdAsync(int idEtudiant)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.IdEtudiant == idEtudiant);
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetBySiteAsync(int idSite)
        {
            return await _context.EtudiantParSite
                .Where(e => e.IdSite == idSite)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.EtudiantParSite
                .Where(e => e.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.EtudiantParSite
                .Where(e => e.IdFaculte == idFaculte)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByOptionAsync(int idOption)
        {
            return await _context.EtudiantParSite
                .Where(e => e.IdOption == idOption)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByTuteurNameAsync(string nomTuteur)
        {
            return await _context.EtudiantParSite
                .Where(e => e.NomCompletTuteur.Contains(nomTuteur))
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByStatutAsync(bool statut)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Statut == statut)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByGenreAsync(string genre)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Genre == genre)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByAgeRangeAsync(int minAge, int maxAge)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Age >= minAge && e.Age <= maxAge)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByProvinceAsync(string province)
        {
            return await _context.EtudiantParSite
                .Where(e => e.ProvinceEtudiant == province)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByVilleAsync(string ville)
        {
            return await _context.EtudiantParSite
                .Where(e => e.VilleEtudiant == ville)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByCommuneAsync(string commune)
        {
            return await _context.EtudiantParSite
                .Where(e => e.CommuneEtudiant == commune)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> GetByTuteurContactAsync(string contact)
        {
            return await _context.EtudiantParSite
                .Where(e => e.TelephoneTuteur == contact)
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<IEnumerable<EtudiantParSiteDTO>> SearchAsync(string searchTerm)
        {
            return await _context.EtudiantParSite
                .Where(e => e.NomCompletEtudiant.Contains(searchTerm) ||
                           e.Matricule.Contains(searchTerm) ||
                           e.NomSite.Contains(searchTerm) ||
                           e.NomPromotion.Contains(searchTerm))
                .Where(e => e.Statut == true)
                .OrderBy(e => e.NomCompletEtudiant)
                .ToListAsync();
        }

        public async Task<int> GetCountBySiteAsync(int idSite)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Statut == true)
                .CountAsync(e => e.IdSite == idSite);
        }

        public async Task<int> GetCountByPromotionAsync(int idPromotion)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Statut == true)
                .CountAsync(e => e.IdPromotion == idPromotion);
        }

        public async Task<int> GetCountByFaculteAsync(int idFaculte)
        {
            return await _context.EtudiantParSite
                .Where(e => e.Statut == true)
                .CountAsync(e => e.IdFaculte == idFaculte);
        }
    }
}
