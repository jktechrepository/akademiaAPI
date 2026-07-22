using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class SeanceService : ISeanceRepository
    {
        private readonly akademiaDbContext _context;

        public SeanceService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Seance>> GetAllAsync()
        {
            return await _context.Seances
                .Where(e => e.Statut == true)
                .Include(s => s.Cours)
                .ToListAsync();
        }

        public async Task<Seance?> GetByIdAsync(int id)
        {
            return await _context.Seances
                .Where(e => e.Statut == true)
                .Include(s => s.Cours)
                .FirstOrDefaultAsync(s => s.IdSeance == id);
        }

        public async Task<Seance> CreateAsync(Seance seance)
        {
            seance.DateCreation = DateTime.Now;
            _context.Seances.Add(seance);
            await _context.SaveChangesAsync();
            return seance;
        }

        public async Task<Seance?> UpdateAsync(int id, Seance seance)
        {
            var existingSeance = await _context.Seances.FindAsync(id);
            if (existingSeance == null)
                return null;

            existingSeance.IdCours = seance.IdCours;
            existingSeance.DateSeance = seance.DateSeance;
            existingSeance.HeureDebut = seance.HeureDebut;
            existingSeance.HeureFin = seance.HeureFin;
            existingSeance.TypeSeance = seance.TypeSeance;
            existingSeance.Theme = seance.Theme;

            await _context.SaveChangesAsync();
            return existingSeance;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var seance = await _context.Seances.FindAsync(id);
            if (seance == null)
                return false;

            _context.Seances.Remove(seance);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Seances.AnyAsync(s => s.IdSeance == id);
        }

        public async Task<IEnumerable<Seance>> GetByCoursIdAsync(int coursId)
        {
            return await _context.Seances
                .Include(s => s.Cours)
                .Where(s => s.IdCours == coursId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Seance>> GetByDateAsync(DateTime date)
        {
            return await _context.Seances
                .Include(s => s.Cours)
                .Where(s => s.DateSeance.HasValue && s.DateSeance.Value.Date == date.Date)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Seance>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.Seances
                .Include(s => s.Cours)
                .Where(s => s.DateSeance.HasValue && 
                           s.DateSeance.Value.Date >= dateDebut.Date && 
                           s.DateSeance.Value.Date <= dateFin.Date)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Seance>> GetSeancesByEtudiantAsync(int idEtudiant)
        {
            return await _context.Seances
                .Include(s => s.Cours)
                    .ThenInclude(c => c.Faculte)
                        .ThenInclude(f => f.Site)
                            .ThenInclude(site => site.Universite)
                .Include(s => s.Presences)
                .Where(s => s.Statut == true)
                .Where(s => s.Presences.Any(p => p.IdEtudiant == idEtudiant))
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var seance = await _context.Seances.FindAsync(id);
            if (seance == null)
                return false;

            seance.Statut = !seance.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
