using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class FraisService : IFraisRepository
    {
        private readonly akademiaDbContext _context;

        public FraisService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Frais>> GetAllAsync()
        {
            return await _context.Frais
                .Include(f => f.Faculte)
                .Include(f => f.Site)
                .Include(f => f.Departement)
                .Include(f => f.Option)
                .Include(f => f.Promotion)
                .Include(f => f.Paiements)
                .Where(f => f.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }
        public async Task<IEnumerable<Frais>> GetBySiteAsync(int idSite)
        {
            return await _context.Frais
                .Include(f => f.Site)
                .Include(f => f.Faculte)
                .Include(f => f.Departement)
                .Include(f => f.Option)
                .Include(f => f.Promotion)
                .Where(f => f.IdSite == idSite)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Frais>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Frais
                .Include(f => f.Site)
                .Include(f => f.Faculte)
                .Include(f => f.Departement)
                .Include(f => f.Option)
                .Include(f => f.Promotion)
                .Where(f => f.Site.IdUniversite == idUniversite)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }

        // GetByUniversiteAsync
        public async Task<IEnumerable<Frais>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.Frais
                .Include(f => f.Faculte)
                .Include(f => f.Site)
                .Include(f => f.Departement)
                .Include(f => f.Option)
                .Include(f => f.Promotion)
                .Where(f => f.IdFaculte == idFaculte)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }
        public async Task<IEnumerable<Frais>> GetByDepartementAsync(int idDepartement)
        {
            return await _context.Frais
                .Include(f => f.Departement)
                .Include(f => f.Faculte)
                .Include(f => f.Site)
                .Include(f => f.Option)
                .Include(f => f.Promotion)
                .Where(f => f.IdDepartement == idDepartement)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }
        public async Task<IEnumerable<Frais>> GetByOptionAsync(int idOption)
        {
            return await _context.Frais
                .Include(f => f.Option)
                .Include(f => f.Faculte)
                .Include(f => f.Site)
                .Include(f => f.Departement)
                .Include(f => f.Promotion)
                .Where(f => f.IdOption == idOption)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }
        public async Task<IEnumerable<Frais>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.Frais
                .Include(f => f.Promotion)
                .Include(f => f.Faculte)
                .Include(f => f.Site)
                .Include(f => f.Departement)
                .Include(f => f.Option)
                .Where(f => f.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }
        public async Task<Frais> GetByIdAsync(int id)
        {
            return await _context.Frais
                .Include(f => f.Faculte)
                .Include(f => f.Site)
                .Include(f => f.Departement)
                .Include(f => f.Option)
                .Include(f => f.Promotion)
                .Include(f => f.Paiements)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(f => f.IdFrais == id);
        }
        public async Task<Frais> GetByLibelleFraisAsync(string libelleFrais)
        {
            return await _context.Frais
                .Include(f => f.Faculte)
                .Include(f => f.Paiements)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(f => f.LibelleFrais == libelleFrais);
        }

        //public async Task<IEnumerable<Frais>> GetByTypeAsync(string type)
        //{
        //    return await _context.Frais
        //        .Include(f => f.Promotion)
        //        .Include(f => f.Paiements)
        //        .Where(f => f.Type == type)
        //        .OrderByDescending(f => f.DateCreation)
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<Frais>> GetByMontantAsync(double montant)
        {
            return await _context.Frais
                .Include(f => f.Faculte)
                .Include(f => f.Paiements)
                .Where(f => f.Montant == montant)
                .Where(e => e.Statut == true)
                .OrderByDescending(f => f.DateCreation)
                .ToListAsync();
        }

        //public async Task<IEnumerable<Frais>> GetByStatutAsync(bool statut)
        //{
        //    return await _context.Frais
        //        .Include(f => f.Promotion)
        //        .Include(f => f.Paiements)
        //        .Where(f => f.Statut == statut)
        //        .OrderByDescending(f => f.DateCreation)
        //        .ToListAsync();
        //}
        public async Task<Frais> CreateAsync(Frais frais)
        {
            frais.DateCreation = DateTime.Now;
            
            _context.Frais.Add(frais);
            await _context.SaveChangesAsync();
            return frais;
        }
        public async Task<Frais> UpdateAsync(Frais frais)
        {
            var existingFrais = await _context.Frais.FindAsync(frais.IdFrais);
            if (existingFrais == null)
                return null;

            _context.Entry(existingFrais).CurrentValues.SetValues(frais);
            await _context.SaveChangesAsync();
            return existingFrais;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var frais = await _context.Frais.FindAsync(id);
            if (frais == null)
                return false;

            _context.Frais.Remove(frais);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Frais.AnyAsync(f => f.IdFrais == id);
        }
        public async Task<bool> ExistsByLibelleFraisAsync(string libelleFrais)
        {
            return await _context.Frais.AnyAsync(f => f.LibelleFrais == libelleFrais);
        }
        public async Task<IEnumerable<Paiement>> GetPaiementsAsync(int idFrais)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Where(p => p.IdFrais == idFrais)
                .Where(e => e.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var frais = await _context.Frais.FindAsync(id);
            if (frais == null)
                return false;

            frais.Statut = !frais.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
