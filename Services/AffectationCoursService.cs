using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using akademiaAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class AffectationCoursService : IAffectationCoursRepository
    {
        private readonly akademiaDbContext _context;

        public AffectationCoursService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AffectationCours>> GetAllAsync()
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac=> ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<AffectationCours?> GetByIdAsync(int id)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.Statut == true)
                .FirstOrDefaultAsync(ac => ac.IdAffectationCours == id);
        }

        public async Task<AffectationCours> CreateAsync(AffectationCours affectationCours)
        {
            // Vérifier si l'enseignant existe
            var enseignant = await _context.Enseignants.FindAsync(affectationCours.IdEnseignant);
            if (enseignant == null)
                throw new ArgumentException("L'enseignant spécifié n'existe pas.");

            // Vérifier si le cours existe
            var cours = await _context.Cours.FindAsync(affectationCours.IdCours);
            if (cours == null)
                throw new ArgumentException("Le cours spécifié n'existe pas.");

            // Vérifier si l'année scolaire existe
            var AnneeAccademique = await _context.AnneeAccademiques.FindAsync(affectationCours.IdAnneeAccademique);
            if (AnneeAccademique == null)
                throw new ArgumentException("L'année scolaire spécifiée n'existe pas.");

            // Vérifier s'il n'y a pas déjà une affectation active pour cette combinaison
            var existingAffectation = await _context.AffectationCours
                .FirstOrDefaultAsync(ac => ac.IdEnseignant == affectationCours.IdEnseignant 
                                          && ac.IdCours == affectationCours.IdCours 
                                          && ac.IdAnneeAccademique == affectationCours.IdAnneeAccademique 
                                          && ac.Statut == true);
            
            if (existingAffectation != null)
                throw new InvalidOperationException("Une affectation active existe déjà pour cet enseignant, ce cours et cette année scolaire.");

            affectationCours.DateCreation = DateTime.Now;
            affectationCours.DateAffectation = DateTime.Now;
            
            _context.AffectationCours.Add(affectationCours);
            await _context.SaveChangesAsync();
            
            return await GetByIdAsync(affectationCours.IdAffectationCours);
        }

        public async Task<AffectationCours> UpdateAsync(AffectationCours affectationCours)
        {
            var existingAffectation = await _context.AffectationCours.FindAsync(affectationCours.IdAffectationCours);
            if (existingAffectation == null)
                throw new ArgumentException("L'affectation de cours spécifiée n'existe pas.");

            // Vérifier si l'enseignant existe
            var enseignant = await _context.Enseignants.FindAsync(affectationCours.IdEnseignant);
            if (enseignant == null)
                throw new ArgumentException("L'enseignant spécifié n'existe pas.");

            // Vérifier si le cours existe
            var cours = await _context.Cours.FindAsync(affectationCours.IdCours);
            if (cours == null)
                throw new ArgumentException("Le cours spécifié n'existe pas.");

            // Vérifier si l'année scolaire existe
            var AnneeAccademique = await _context.AnneeAccademiques.FindAsync(affectationCours.IdAnneeAccademique);
            if (AnneeAccademique == null)
                throw new ArgumentException("L'année scolaire spécifiée n'existe pas.");

            // Vérifier s'il n'y a pas déjà une affectation active pour cette combinaison (sauf celle qu'on modifie)
            var existingActiveAffectation = await _context.AffectationCours
                .FirstOrDefaultAsync(ac => ac.IdEnseignant == affectationCours.IdEnseignant 
                                          && ac.IdCours == affectationCours.IdCours 
                                          && ac.IdAnneeAccademique == affectationCours.IdAnneeAccademique 
                                          && ac.Statut == true
                                          && ac.IdAffectationCours != affectationCours.IdAffectationCours);
            
            if (existingActiveAffectation != null)
                throw new InvalidOperationException("Une affectation active existe déjà pour cet enseignant, ce cours et cette année scolaire.");

            existingAffectation.IdEnseignant = affectationCours.IdEnseignant;
            existingAffectation.IdCours = affectationCours.IdCours;
            existingAffectation.IdAnneeAccademique = affectationCours.IdAnneeAccademique;
            existingAffectation.DateFinAffectation = affectationCours.DateFinAffectation;
            existingAffectation.Statut = affectationCours.Statut;
            existingAffectation.Commentaire = affectationCours.Commentaire;

            await _context.SaveChangesAsync();
            
            return await GetByIdAsync(affectationCours.IdAffectationCours);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var affectationCours = await _context.AffectationCours.FindAsync(id);
            if (affectationCours == null)
                return false;

            _context.AffectationCours.Remove(affectationCours);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.AffectationCours.AnyAsync(ac => ac.IdAffectationCours == id);
        }

        public async Task<IEnumerable<AffectationCours>> GetByEnseignantAsync(int idEnseignant)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdEnseignant == idEnseignant)
                .Where(ac => ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetByCoursAsync(int idCours)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdCours == idCours)
                .Where(ac => ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetByAnneeAccademiqueAsync(int idAnneeAccademique)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdAnneeAccademique == idAnneeAccademique)
                .Where(ac => ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetByEnseignantAndAnneeAccademiqueAsync(int idEnseignant, int idAnneeAccademique)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdEnseignant == idEnseignant && ac.IdAnneeAccademique == idAnneeAccademique)
                .Where(ac => ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetByCoursAndAnneeAccademiqueAsync(int idCours, int idAnneeAccademique)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdCours == idCours && ac.IdAnneeAccademique == idAnneeAccademique)
                .Where(ac => ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetActivesAsync()
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetActivesByEnseignantAsync(int idEnseignant)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdEnseignant == idEnseignant && ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AffectationCours>> GetActivesByCoursAsync(int idCours)
        {
            return await _context.AffectationCours
                .Include(ac => ac.Enseignant)
                .Include(ac => ac.Cours)
                .Include(ac => ac.AnneeAccademique)
                .Where(ac => ac.IdCours == idCours && ac.Statut == true)
                .OrderByDescending(ac => ac.DateCreation)
                .ToListAsync();
        }

        public async Task<bool> ExistsActiveAffectationAsync(int idEnseignant, int idCours, int idAnneeAccademique)
        {
            return await _context.AffectationCours
                .AnyAsync(ac => ac.IdEnseignant == idEnseignant 
                               && ac.IdCours == idCours 
                               && ac.IdAnneeAccademique == idAnneeAccademique 
                               && ac.Statut == true);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var affectationCours = await _context.AffectationCours.FindAsync(id);
            if (affectationCours == null)
                return false;

            affectationCours.Statut = !affectationCours.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
