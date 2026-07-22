using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class FaculteService : IFaculteRepository
    {
        private readonly akademiaDbContext _context;

        public FaculteService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Faculte>> GetAllAsync()
        {
            return await _context.Facultes
                .Include(d => d.Site)
                .Include(d => d.Promotions)
                .Where(d => d.Statut == true)
                .OrderBy(d => d.NomFaculte)
                .ToListAsync();
        }
        public async Task<Faculte> GetByIdAsync(int id)
        {
            return await _context.Facultes
                .Include(d => d.Site)
                .Include(d => d.Promotions)
                .Where(d => d.Statut == true)
                .FirstOrDefaultAsync(d => d.IdFaculte == id);
        }
        public async Task<Faculte> GetByNomAsync(string nom)
        {
            return await _context.Facultes
                .Include(d => d.Site)
                .Include(d => d.Promotions)
                .Where(d => d.Statut == true)
                .FirstOrDefaultAsync(d => d.NomFaculte == nom);
        }
        public async Task<IEnumerable<Faculte>> GetBySiteAsync(int idSite)
        {
            return await _context.Facultes
                .Include(d => d.Promotions)
                .Where(d => d.IdSite == idSite)
                .Where(d => d.Statut == true)
                .OrderBy(d => d.NomFaculte)
                .ToListAsync();
        }

        // GetByUniversiteAsync
        public async Task<IEnumerable<Faculte>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Facultes
                .Where(d => d.Site.IdUniversite == idUniversite)
                .Where(d => d.Statut == true)
                .OrderBy(d => d.NomFaculte)
                .ToListAsync();
        }

        public async Task<Faculte> CreateAsync(Faculte faculte)
        {
            faculte.DateCreation = DateTime.Now;
            
            _context.Facultes.Add(faculte);
            await _context.SaveChangesAsync();
            return faculte;
        }
        public async Task<Faculte> UpdateAsync(Faculte faculte)
        {
            var existingFaculte = await _context.Facultes.FindAsync(faculte.IdFaculte);
            if (existingFaculte == null)
                return null;

            _context.Entry(existingFaculte).CurrentValues.SetValues(faculte);
            await _context.SaveChangesAsync();
            return existingFaculte;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var faculte = await _context.Facultes.FindAsync(id);
            if (faculte == null)
                return false;

            _context.Facultes.Remove(faculte);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Facultes.AnyAsync(d => d.IdFaculte == id);
        }
        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Facultes.AnyAsync(d => d.NomFaculte == nom);
        }
        public async Task<bool> ExistsByNomAndSiteAsync(string nom, int idSite)
        {
            return await _context.Facultes.AnyAsync(d => d.NomFaculte == nom && d.IdSite == idSite);
        }
        public async Task<IEnumerable<Promotion>> GetPromotionsAsync(int idFaculte)
        {
            return await _context.Promotions
                .Include(c => c.Departement)
                .Include(c => c.Option)
                .Where(c => c.IdFaculte == idFaculte)
                .OrderBy(c => c.NomPromotion)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }
        public async Task<IEnumerable<Faculte>> GetByStatutAsync(bool statut)
        {
            return await _context.Facultes
                .Include(f => f.Site)
                .Include(f => f.Promotions)
                .Where(f => f.Statut == statut)
                .ToListAsync();
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var faculte = await _context.Facultes.FindAsync(id);
            if (faculte == null)
                return false;

            faculte.Statut = !faculte.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
