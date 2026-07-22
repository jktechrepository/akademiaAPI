using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class PaiementService : IPaiementRepository
    {
        private readonly akademiaDbContext _context;

        public PaiementService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Paiement>> GetAllAsync()
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<Paiement> GetByIdAsync(int id)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.Statut == true)
                .FirstOrDefaultAsync(p => p.IdPaiement == id);
        }

        public async Task<Paiement> GetByReferenceAsync(string reference)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.Statut == true)
                .FirstOrDefaultAsync(p => p.ReferencePaiement == reference);
        }

        public async Task<IEnumerable<Paiement>> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.Paiements
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.IdEtudiant == idEtudiant)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByUtilisateurAsync(int idUtilisateur)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Frais)
                .Where(p => p.IdUtilisateur == idUtilisateur)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByFraisAsync(int idFrais)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Where(p => p.IdFrais == idFrais)
                .Where(p => p.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetBySiteAsync(int idSite)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                    .ThenInclude(e => e.Promotion)
                        .ThenInclude(pr => pr.Faculte)
                            .ThenInclude(f => f.Site)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.Statut == true)
                .Where(p => p.Etudiant.Promotion.Faculte.Site.IdSite == idSite)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                    .ThenInclude(e => e.Promotion)
                        .ThenInclude(pr => pr.Faculte)
                            .ThenInclude(f => f.Site)
                                .ThenInclude(f => f.Facultes)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.Statut == true)
                .Where(p => p.Etudiant.Promotion.Faculte.Site.Universite.IdUniversite == idUniversite)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByModePaiementAsync(string modePaiement)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.ModePaiement == modePaiement)
                .Where(e => e.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByStatutAsync(string statut)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.StatutPaiement == statut)
                .Where(e => e.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByDatePaiementAsync(DateTime date)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.DatePaiement.Date == date.Date)
                .Where(e => e.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Utilisateur)
                .Include(p => p.Frais)
                .Where(p => p.DatePaiement >= dateDebut && p.DatePaiement <= dateFin)
                .Where(e => e.Statut == true)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<Paiement> CreateAsync(Paiement paiement)
        {
            paiement.DatePaiement = DateTime.Now;
            paiement.DateCreation = DateTime.Now;
            
            _context.Paiements.Add(paiement);
            await _context.SaveChangesAsync();
            return paiement;
        }

        public async Task<Paiement> UpdateAsync(Paiement paiement)
        {
            var existingPaiement = await _context.Paiements.FindAsync(paiement.IdPaiement);
            if (existingPaiement == null)
                return null;

            _context.Entry(existingPaiement).CurrentValues.SetValues(paiement);
            await _context.SaveChangesAsync();
            return existingPaiement;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement == null)
                return false;

            _context.Paiements.Remove(paiement);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Paiements.AnyAsync(p => p.IdPaiement == id);
        }

        public async Task<bool> ExistsByReferenceAsync(string reference)
        {
            return await _context.Paiements.AnyAsync(p => p.ReferencePaiement == reference);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var paiement = await _context.Paiements.FindAsync(id);
            if (paiement == null)
                return false;

            paiement.Statut = !paiement.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
