using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class DepartementService : IDepartementRepository
    {
        private readonly akademiaDbContext _context;

        public DepartementService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Departement>> GetAllAsync()
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .Where(s => s.Statut == true)
                .OrderBy(s => s.NomDepartement)
                .ToListAsync();
        }

        public async Task<Departement> GetByIdAsync(int id)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .Where(s => s.Statut == true)
                .FirstOrDefaultAsync(s => s.IdDepartement == id);
        }

        public async Task<Departement> GetByNomAsync(string nom)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .Where(s => s.Statut == true)
                .FirstOrDefaultAsync(s => s.NomDepartement == nom);
        }

        public async Task<IEnumerable<Departement>> GetAllBySiteAsync(int id)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .ThenInclude(s => s.Faculte.Site)
                .Where(s => s.Statut == true)
                .Where(s => s.Faculte.Site.IdSite == id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Departement>> GetAllByUniversiteAsync(int id)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .ThenInclude(s => s.Faculte.Site.Universite)
                .Where(s => s.Statut == true)
                .Where(s => s.Faculte.Site.Universite.IdUniversite == id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Departement>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .Where(s => s.IdFaculte == idFaculte)
                .Where(s => s.Statut == true)
                .OrderBy(s => s.NomDepartement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Departement>> GetByCycleEnseignementAsync(string cycle)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .Where(s => s.Statut == true)
                .OrderBy(s => s.NomDepartement)
                .ToListAsync();
        }
        public async Task<Departement> CreateAsync(Departement departement)
        {
            departement.DateCreation = DateTime.Now;
            
            _context.Departements.Add(departement);
            await _context.SaveChangesAsync();
            return departement;
        }
        public async Task<Departement> UpdateAsync(Departement departement)
        {
            var existingDepartement = await _context.Departements.FindAsync(departement.IdDepartement);
            if (existingDepartement == null)
                return null;

            _context.Entry(existingDepartement).CurrentValues.SetValues(departement);
            await _context.SaveChangesAsync();
            return existingDepartement;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var departement = await _context.Departements.FindAsync(id);
            if (departement == null)
                return false;

            _context.Departements.Remove(departement);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Departements.AnyAsync(s => s.IdDepartement == id);
        }
        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Departements.AnyAsync(s => s.NomDepartement == nom);
        }
        public async Task<IEnumerable<Option>> GetOptionsAsync(int idDepartement)
        {
            return await _context.Options
                .Include(o => o.Promotions)
                .Where(o => o.IdDepartement == idDepartement)
                .Where(s => s.Statut == true)
                .OrderBy(o => o.NomOption)
                .ToListAsync();
        }
        public async Task<IEnumerable<Promotion>> GetPromotionsAsync(int idDepartement)
        {
            return await _context.Promotions
               // .Include(c => c.Site)
                .Include(c => c.Option)
                .Where(c => c.IdDepartement == idDepartement)
                  .Where(s => s.Statut == true)
                .OrderBy(c => c.NomPromotion)
                .ToListAsync();
        }
        public async Task<IEnumerable<Departement>> GetByStatutAsync(bool statut)
        {
            return await _context.Departements
                .Include(d => d.Faculte)
                .Include(d => d.Promotions)
                .Where(d => d.Statut == statut)
                .ToListAsync();
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var departement = await _context.Departements.FindAsync(id);
            if (departement == null)
                return false;

            departement.Statut = !departement.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
