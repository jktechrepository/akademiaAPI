using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class CoursService : ICoursRepository
    {
        private readonly akademiaDbContext _context;

        public CoursService(akademiaDbContext context)
        {
            _context = context;
        }
        

        public async Task<IEnumerable<Cours>> GetAllAsync()
        {
            return await _context.Cours
                .Include(c => c.CoursPromotions)
                .ThenInclude(cp => cp.Promotion)
                .Include(c => c.AffectationsCours)
                .ThenInclude(ac => ac.Enseignant)
                .Include(c => c.Notes)
                .Include(c => c.Evaluations)
                .Include(c => c.RessourcesPedagogiques)
                .Where(c => c.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cours>> GetAllBySiteAsync(int idSite)
        {
            return await _context.Cours
                .Include(c => c.Faculte)
                    .ThenInclude(f => f.Site)
                .Where(c => c.Faculte.Site.IdSite == idSite)
                .Where(c => c.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cours>> GetAllByUniversiteAsync(int idUniversite)
        {
            return await _context.Cours
                .Include(c => c.Faculte)
                    .ThenInclude(f => f.Site)
                        .ThenInclude(s => s.Universite)
                .Where(c => c.Faculte.Site.Universite.IdUniversite == idUniversite)
                .Where(c => c.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cours>> GetAllByEnseignantAsync(int idEnseignant, int idUniversite)
        {
            return await _context.Cours
                .Where(c => c.Faculte.Site.Universite.IdUniversite == idUniversite)
                .Where(c => c.AffectationsCours.Any(ac => ac.IdEnseignant == idEnseignant))
                .Where(c => c.Statut == true)
                .ToListAsync();
        } 

        public async Task<Cours> GetByIdAsync(int id)
        {
            return await _context.Cours
                .Include(c => c.CoursPromotions)
                    .ThenInclude(cp => cp.Promotion)
                .Include(c => c.AffectationsCours)
                    .ThenInclude(ac => ac.Enseignant)
                .Include(c => c.Notes)
                .Include(c => c.Evaluations)
                .Include(c => c.RessourcesPedagogiques)
                .Where(c => c.Statut == true)
                .FirstOrDefaultAsync(c => c.IdCours == id);
        }


        public async Task<IEnumerable<Cours>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.Cours
                .Include(c => c.CoursPromotions)
                    .ThenInclude(cp => cp.Promotion)
                .Include(c => c.AffectationsCours)
                    .ThenInclude(ac => ac.Enseignant)
                .Include(c => c.Notes)
                .Include(c => c.Evaluations)
                .Include(c => c.RessourcesPedagogiques)
                .Where(c => c.CoursPromotions.Any(cp => cp.IdPromotion == idPromotion))
                .Where(c => c.Statut == true)
                .ToListAsync();
        }

        // Cette méthode n'est plus nécessaire car nous utilisons maintenant AffectationCours
        // public async Task<IEnumerable<Cours>> GetByProfesseurAsync(int idProfesseur)

        public async Task<Cours> CreateAsync(Cours cours)
        {
            cours.DateCreation = DateTime.Now;
            
            _context.Cours.Add(cours);
            await _context.SaveChangesAsync();
            return cours;
        }

        public async Task<Cours> UpdateAsync(Cours cours)
        {
            var existingCours = await _context.Cours.FindAsync(cours.IdCours);
            if (existingCours == null)
                return null;

            _context.Entry(existingCours).CurrentValues.SetValues(cours);
            await _context.SaveChangesAsync();
            return existingCours;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cours = await _context.Cours.FindAsync(id);
            if (cours == null)
                return false;

            _context.Cours.Remove(cours);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Cours.AnyAsync(c => c.IdCours == id);
        }

        public async Task<IEnumerable<Note>> GetNotesAsync(int idCours)
        {
            return await _context.Notes
                .Include(n => n.Etudiant)
                .Include(n => n.Professeur)
                .Include(n => n.AnneeAccademique)
                .Where(n => n.IdCours == idCours)
                .Where(n => n.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Evaluation>> GetEvaluationsAsync(int idCours)
        {
            return await _context.Evaluations
                .Include(e => e.Promotion)
                .Where(e => e.IdCours == idCours)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<RessourcePedagogique>> GetRessourcesAsync(int idCours)
        {
            return await _context.RessourcePedagogiques
                .Where(r => r.IdCours == idCours)
                .Where(r => r.Statut == true)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var cours = await _context.Cours.FindAsync(id);
            if (cours == null)
                return false;

            cours.Statut = !cours.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
