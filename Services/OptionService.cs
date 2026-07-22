using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class OptionService : IOptionRepository
    {
        private readonly akademiaDbContext _context;

        public OptionService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Option>> GetAllAsync()
        {
            return await _context.Options
                .Include(o => o.Departement)
                    .ThenInclude(d => d.Faculte)
                .Include(o => o.Promotions)
                .Where(e => e.Statut == true)
                .OrderBy(o => o.NomOption)
                .ToListAsync();
        }

        public async Task<Option> GetByIdAsync(int id)
        {
            return await _context.Options
                .Include(o => o.Departement)
                    .ThenInclude(d => d.Faculte)
                .Include(o => o.Promotions)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(o => o.IdOption == id);
        }

        public async Task<Option> GetByNomAsync(string nom)
        {
            return await _context.Options
                .Include(o => o.Departement)
                    .ThenInclude(d => d.Faculte)
                .Include(o => o.Promotions)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(o => o.NomOption == nom);
        }

        public async Task<IEnumerable<Option>> GetByDepartementAsync(int idDepartement)
        {
            return await _context.Options
                .Include(o => o.Promotions)
                .Where(o => o.IdDepartement == idDepartement)
                .Where(e => e.Statut == true)
                .OrderBy(o => o.NomOption)
                .ToListAsync();
        }

        public async Task<IEnumerable<Option>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.Options
                .Include(p => p.Promotions)
                .ThenInclude(d => d.Departement)
                .Where(o => o.Departement.IdFaculte == idFaculte)
                .Where(e => e.Statut == true)
                .OrderBy(o => o.NomOption)
                .ToListAsync();
        }

        public async Task<IEnumerable<Option>> GetBySiteAsync(int idSite)
        {
            return await _context.Options
               .Include(p => p.Promotions)
               .ThenInclude(d => d.Departement)
               .ThenInclude(f => f.Faculte)
               .Where(o => o.Departement.Faculte.IdSite == idSite)
               .Where(e => e.Statut == true)
               .OrderBy(o => o.NomOption)
               .ToListAsync();
        }

        public async Task<IEnumerable<Option>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Options
               .Include(p => p.Promotions)
               .ThenInclude(d => d.Departement)
               .ThenInclude(f => f.Faculte)
               .ThenInclude(f => f.Site)
               .Where(o => o.Departement.Faculte.Site.IdUniversite == idUniversite)
               .Where(e => e.Statut == true)
               .OrderBy(o => o.NomOption)
               .ToListAsync();
        }


        public async Task<Option> CreateAsync(Option option)
        {
            option.DateCreation = DateTime.Now;
            
            _context.Options.Add(option);
            await _context.SaveChangesAsync();
            return option;
        }

        public async Task<Option> UpdateAsync(Option option)
        {
            var existingOption = await _context.Options.FindAsync(option.IdOption);
            if (existingOption == null)
                return null;

            _context.Entry(existingOption).CurrentValues.SetValues(option);
            await _context.SaveChangesAsync();
            return existingOption;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var option = await _context.Options.FindAsync(id);
            if (option == null)
                return false;

            _context.Options.Remove(option);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Options.AnyAsync(o => o.IdOption == id);
        }

        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Options.AnyAsync(o => o.NomOption == nom);
        }

        public async Task<IEnumerable<Promotion>> GetPromotionsAsync(int idOption)
        {
            return await _context.Promotions
               // .Include(c => c.Site)
                .Include(c => c.Departement)
                .Where(c => c.IdOption == idOption)
                .Where(e => e.Statut == true)
                .OrderBy(c => c.NomPromotion)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var option = await _context.Options.FindAsync(id);
            if (option == null)
                return false;

            option.Statut = !option.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
