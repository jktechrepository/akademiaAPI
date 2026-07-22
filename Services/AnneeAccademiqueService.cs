using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class AnneeAccademiqueService : IAnneeAccademiqueRepository
    {
        private readonly akademiaDbContext _context;

        public AnneeAccademiqueService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AnneeAccademique>> GetAllAsync()
        {
            return await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.Statut == true) 
                .OrderByDescending(a => a.DateCreation)
                .ToListAsync();
        }

        public async Task<AnneeAccademique> GetByIdAsync(int id)
        {
            return await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.Statut == true)
                .FirstOrDefaultAsync(a => a.IdAnneeAccademique == id);
        }

        public async Task<AnneeAccademique> GetByLibelleAsync(string libelle)
        {
            return await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.Statut == true)
                .FirstOrDefaultAsync(a => a.LibelleAnneeAccademique == libelle);
        }

        public async Task<IEnumerable<AnneeAccademique>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.AnneeAccademiques
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.IdUniversite == idUniversite)
                .Where(a => a.Statut == true)
                .OrderByDescending(a => a.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AnneeAccademique>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.DateDebut >= dateDebut && a.DateFin <= dateFin)
                .Where(a => a.Statut == true)
                .OrderByDescending(a => a.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<AnneeAccademique>> GetActivesAsync()
        {
            var now = DateTime.Now;
            return await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.DateDebut <= now && a.DateFin >= now)
                .Where(a => a.Statut == true)
                .OrderByDescending(a => a.DateCreation)
                .ToListAsync();
        }

        public async Task<AnneeAccademique> GetAnneeCouranteAsync(int idUniversite)
        {
            var now = DateTime.Now;
            return await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .Include(a => a.Inscriptions)
                .Include(a => a.Notes)
                .Include(a => a.Notifications)
                .Where(a => a.IdUniversite == idUniversite && a.DateDebut <= now && a.DateFin >= now)
                .Where(a => a.Statut == true)
                .FirstOrDefaultAsync();
        }

        public async Task<AnneeAccademique> CreateAsync(AnneeAccademique anneeAccademique)
        {
            anneeAccademique.DateCreation = DateTime.Now;
            
            _context.AnneeAccademiques.Add(anneeAccademique);
            await _context.SaveChangesAsync();
            return anneeAccademique;
        }

        public async Task<AnneeAccademique> UpdateAsync(AnneeAccademique anneeAccademique)
        {
            var existingAnneeAccademique = await _context.AnneeAccademiques.FindAsync(anneeAccademique.IdAnneeAccademique);
            if (existingAnneeAccademique == null)
                return null;

            _context.Entry(existingAnneeAccademique).CurrentValues.SetValues(anneeAccademique);
            await _context.SaveChangesAsync();
            return existingAnneeAccademique;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var anneeAccademique = await _context.AnneeAccademiques.FindAsync(id);
            if (anneeAccademique == null)
                return false;

            _context.AnneeAccademiques.Remove(anneeAccademique);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.AnneeAccademiques.AnyAsync(a => a.IdAnneeAccademique == id);
        }

        public async Task<bool> ExistsByLibelleAsync(string libelle)
        {
            return await _context.AnneeAccademiques.AnyAsync(a => a.LibelleAnneeAccademique == libelle);
        }

        public async Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idAnneeAccademique)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.Site)
                .Where(i => i.IdAnneeAccademique == idAnneeAccademique)
                .Where(a => a.Statut == true)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }

        public async Task<IEnumerable<Note>> GetNotesAsync(int idAnneeAccademique)
        {
            return await _context.Notes
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Include(n => n.Professeur)
                .Where(n => n.IdAnneeAccademique == idAnneeAccademique)
                .Where(a => a.Statut == true)
                .OrderByDescending(n => n.DateEvaluation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetNotificationsAsync(int idAnneeAccademique)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Include(n => n.Promotion)
                .Include(n => n.Etudiant)
                .Include(n => n.Cours)
                .Where(n => n.IdAnneeAccademique == idAnneeAccademique)
                .Where(a => a.Statut == true)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var anneeAccademique = await _context.AnneeAccademiques.FindAsync(id);
            if (anneeAccademique == null)
                return false;

            anneeAccademique.Statut = !anneeAccademique.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
