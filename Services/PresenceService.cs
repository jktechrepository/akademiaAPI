using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class PresenceService : IPresenceEtudiantsRepository
    {
        private readonly akademiaDbContext _context;

        public PresenceService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetAllAsync()
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Etudiant)
                .Include(p => p.Seance)
                .Where(p => p.Statut == true)
                .ToListAsync();
        }

        public async Task<PresenceEtudiants> GetByIdAsync(int id)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Etudiant)
                .Include(p => p.Seance)
                .Where(p => p.Statut == true)
                .FirstOrDefaultAsync(p => p.IdPresenceEtudiants == id);
        }
        public async Task<PresenceEtudiants> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Seance)
                .Where(p => p.IdEtudiant == idEtudiant)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DateDuJour)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetBySeanceAsync(int IdSeance)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Etudiant)
                .Where(p => p.IdSeance == IdSeance)
                .Where(p => p.Statut == true)
                .OrderBy(p => p.DateDuJour)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetByCoursAsync(int idCours)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Etudiant)
                .Include(p => p.Seance)
                    .ThenInclude(s => s.Cours)
                .Where(p => p.Seance.IdCours == idCours)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DateDuJour)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetByDateAsync(DateTime date)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Etudiant)
                .Include(p => p.Seance)
                .Where(p => p.DateDuJour.Date == date.Date)
                .Where(p => p.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetByEtudiantAndDateAsync(int idEtudiant, DateTime date)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .Include(p => p.Seance)
                .Where(p => p.IdEtudiant == idEtudiant && p.DateDuJour.Date == date.Date)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<bool> ExistsForStudentSeanceDateAsync(int idEtudiant, int idSeance, DateTime date)
        {
            return await _context.PresenceEtudiants
                .AsNoTracking()
                .AnyAsync(p =>
                    p.IdEtudiant == idEtudiant &&
                    p.IdSeance == idSeance &&
                    p.DateDuJour.Date == date.Date &&
                    p.Statut == true);
        }

        public async Task<PresenceEtudiants> CreateAsync(PresenceEtudiants presence)
        {
            presence.DateCreation = DateTime.Now;
            
            _context.PresenceEtudiants.Add(presence);
            await _context.SaveChangesAsync();
            return presence;
        }

        public async Task<PresenceEtudiants> UpdateAsync(PresenceEtudiants presence)
        {
            var existingPresence = await _context.PresenceEtudiants.FindAsync(presence.IdPresenceEtudiants);
            if (existingPresence == null)
                return null;

            _context.Entry(existingPresence).CurrentValues.SetValues(presence);
            await _context.SaveChangesAsync();
            return existingPresence;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var presence = await _context.PresenceEtudiants.FindAsync(id);
            if (presence == null)
                return false;

            // Soft delete pour conserver l'historique
            presence.Statut = false;
            _context.PresenceEtudiants.Update(presence);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.PresenceEtudiants.AnyAsync(p => p.IdPresenceEtudiants == id);
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetBySiteAsync(int idSite)
        {
            return await _context.PresenceEtudiants
                .Include(p => p.Etudiant)
                    .ThenInclude(e => e.Promotion)
                        .ThenInclude(pr => pr.Faculte)
                            .ThenInclude(f => f.Site)
                .Include(p => p.Seance)
                    .ThenInclude(s => s.Cours)
                        .ThenInclude(c => c.Faculte)
                            .ThenInclude(f => f.Site)
                .Where(p => p.Statut == true)
                .Where(p => p.Etudiant.Promotion.Faculte.Site.IdSite == idSite || 
                           p.Seance.Cours.Faculte.Site.IdSite == idSite)
                .OrderByDescending(p => p.DateDuJour)
                .ToListAsync();
        }

        public async Task<IEnumerable<PresenceEtudiants>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.PresenceEtudiants
                .Include(p => p.Etudiant)
                    .ThenInclude(e => e.Promotion)
                        .ThenInclude(pr => pr.Faculte)
                            .ThenInclude(f => f.Site)
                                .ThenInclude(s => s.Universite)
                .Include(p => p.Seance)
                    .ThenInclude(se => se.Cours)
                        .ThenInclude(c => c.Faculte)
                            .ThenInclude(f => f.Site)
                                .ThenInclude(s => s.Universite)
                .Where(p => p.Statut == true)
                .Where(p => p.Etudiant.Promotion.Faculte.Site.Universite.IdUniversite == idUniversite || 
                           p.Seance.Cours.Faculte.Site.Universite.IdUniversite == idUniversite)
                .OrderByDescending(p => p.DateDuJour)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var presence = await _context.PresenceEtudiants.FindAsync(id);
            if (presence == null)
                return false;

            presence.Statut = !presence.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
