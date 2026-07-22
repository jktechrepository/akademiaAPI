using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class CoursPromotionService : ICoursPromotionRepository
    {
        private readonly akademiaDbContext _context;

        public CoursPromotionService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CoursPromotion>> GetAllAsync()
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .ToListAsync();
        }

        public async Task<CoursPromotion?> GetByIdAsync(int id)
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .Where(ac => ac.Statut == true)
                .FirstOrDefaultAsync(cp => cp.IdCoursPromotion == id);
        }

        public async Task<CoursPromotion> CreateAsync(CoursPromotion coursPromotion)
        {
            coursPromotion.DateCreation = DateTime.Now;
            coursPromotion.Statut = true; // Actif par défaut

            _context.CoursPromotions.Add(coursPromotion);
            await _context.SaveChangesAsync();
            return coursPromotion;
        }

        public async Task<CoursPromotion> UpdateAsync(CoursPromotion coursPromotion)
        {
            _context.CoursPromotions.Update(coursPromotion);
            await _context.SaveChangesAsync();
            return coursPromotion;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var coursPromotion = await _context.CoursPromotions.FindAsync(id);
            if (coursPromotion == null)
                return false;

            _context.CoursPromotions.Remove(coursPromotion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.CoursPromotions.AnyAsync(cp => cp.IdCoursPromotion == id);
        }

        public async Task<IEnumerable<CoursPromotion>> GetByCoursAsync(int idCours)
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .Where(cp => cp.IdCours == idCours)
                .Where(ac => ac.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<CoursPromotion>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .Where(cp => cp.IdPromotion == idPromotion)
                .Where(ac => ac.Statut == true)
                .ToListAsync();
        }

        public async Task<CoursPromotion?> GetByCoursAndPromotionAsync(int idCours, int idPromotion)
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .Where(ac => ac.Statut == true)
                .FirstOrDefaultAsync(cp => cp.IdCours == idCours && cp.IdPromotion == idPromotion);
        }

        public async Task<IEnumerable<CoursPromotion>> GetActiveAsync()
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .Where(cp => cp.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<CoursPromotion>> GetInactiveAsync()
        {
            return await _context.CoursPromotions
                .Include(cp => cp.Cours)
                .Include(cp => cp.Promotion)
                .Where(cp => cp.Statut == false)
                .ToListAsync();
        }

        public async Task<IEnumerable<CoursPromotion>> CreateMultipleAsync(IEnumerable<CoursPromotion> coursPromotions)
        {
            var now = DateTime.Now;
            foreach (var cp in coursPromotions)
            {
                cp.DateCreation = now;
                cp.Statut = true;
            }

            _context.CoursPromotions.AddRange(coursPromotions);
            await _context.SaveChangesAsync();
            return coursPromotions;
        }

        public async Task<bool> DeleteByCoursAsync(int idCours)
        {
            var coursPromotions = await _context.CoursPromotions
                .Where(cp => cp.IdCours == idCours)
                .ToListAsync();

            if (!coursPromotions.Any())
                return false;

            _context.CoursPromotions.RemoveRange(coursPromotions);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByPromotionAsync(int idPromotion)
        {
            var coursPromotions = await _context.CoursPromotions
                .Where(cp => cp.IdPromotion == idPromotion)
                .ToListAsync();

            if (!coursPromotions.Any())
                return false;

            _context.CoursPromotions.RemoveRange(coursPromotions);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ActivateAsync(int id)
        {
            var coursPromotion = await _context.CoursPromotions.FindAsync(id);
            if (coursPromotion == null)
                return false;

            coursPromotion.Statut = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeactivateAsync(int id)
        {
            var coursPromotion = await _context.CoursPromotions.FindAsync(id);
            if (coursPromotion == null)
                return false;

            coursPromotion.Statut = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var coursPromotion = await _context.CoursPromotions.FindAsync(id);
            if (coursPromotion == null)
                return false;

            coursPromotion.Statut = !coursPromotion.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
