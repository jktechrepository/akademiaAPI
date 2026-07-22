using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class PromotionService : IPromotionRepository
    {
        private readonly akademiaDbContext _context;

        public PromotionService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Promotion>> GetAllAsync()
        {
            return await _context.Promotions
                //.Include(c => c.Site)
                //.Include(c => c.Departement)
                //.Include(c => c.Option)
                //.Include(c => c.Etudiants)
                //.Include(c => c.Cours)
                //.Include(c => c.Inscriptions)
                //.Include(c => c.Frais)
                //.Include(c => c.Vacations)
                //.Include(c => c.Evaluations)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<Promotion> GetByIdAsync(int id)
        {
            return await _context.Promotions
                //.Include(c => c.Site)
                //.Include(c => c.Departement)
                //.Include(c => c.Option)
                //.Include(c => c.Etudiants)
                //.Include(c => c.Cours)
                //.Include(c => c.Inscriptions)
                //.Include(c => c.Frais)
                //.Include(c => c.Vacations)
                //.Include(c => c.Evaluations)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(c => c.IdPromotion == id);
        }

        public async Task<Promotion> GetByNomAsync(string nom)
        {
            return await _context.Promotions
                //.Include(c => c.Site)
                //.Include(c => c.Departement)
                //.Include(c => c.Option)
                //.Include(c => c.Etudiants)
                //.Include(c => c.Cours)
                //.Include(c => c.Inscriptions)
                //.Include(c => c.Frais)
                //.Include(c => c.Vacations)
                //.Include(c => c.Evaluations)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(c => c.NomPromotion == nom);
        }

        public async Task<IEnumerable<Promotion>> GetBySiteAsync(int idSite)
        {
            return await _context.Promotions
                 .Include(c => c.Faculte)
                .Where(c => c.Faculte.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Promotions
                 .Include(c => c.Faculte)
                .Where(c => c.Faculte.Site.IdUniversite == idUniversite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }


        
        public async Task<IEnumerable<Promotion>> GetByDepartementAsync(int idDepartement)
        {
            return await _context.Promotions
                .Where(c => c.IdDepartement == idDepartement)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetByOptionAsync(int idOption)
        {
            return await _context.Promotions
                //.Include(c => c.Site)
                //.Include(c => c.Departement)
                //.Include(c => c.Etudiants)
                //.Include(c => c.Cours)
                //.Include(c => c.Inscriptions)
                //.Include(c => c.Frais)
                //.Include(c => c.Vacations)
                //.Include(c => c.Evaluations)
                .Where(c => c.IdOption == idOption)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetWithoutDepartementAsync()
        {
            return await _context.Promotions
                .Where(c => c.IdDepartement == null)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetWithoutOptionAsync()
        {
            return await _context.Promotions
                .Where(c => c.IdOption == null)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        //public async Task<IEnumerable<Promotion>> GetByStatutAsync(bool statut)
        //{
        //    return await _context.Promotions
        //        .Include(c => c.Site)
        //        .Include(c => c.Departement)
        //        .Include(c => c.Option)
        //        .Include(c => c.Etudiants)
        //        .Include(c => c.Cours)
        //        .Include(c => c.Inscriptions)
        //        .Include(c => c.Frais)
        //        .Include(c => c.Vacations)
        //        .Include(c => c.Evaluations)
        //        .Where(c => c.Statut == statut)
        //        .ToListAsync();
        //}

        public async Task<Promotion> CreateAsync(Promotion promotion)
        {
            promotion.DateCreation = DateTime.Now;
            
            _context.Promotions.Add(promotion);
            await _context.SaveChangesAsync();
            return promotion;
        }

        public async Task<Promotion> UpdateAsync(Promotion promotion)
        {
            var existingPromotion = await _context.Promotions.FindAsync(promotion.IdPromotion);
            if (existingPromotion == null)
                return null;

            _context.Entry(existingPromotion).CurrentValues.SetValues(promotion);
            await _context.SaveChangesAsync();
            return existingPromotion;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null)
                return false;

            _context.Promotions.Remove(promotion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Promotions.AnyAsync(c => c.IdPromotion == id);
        }

        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Promotions.AnyAsync(c => c.NomPromotion == nom);
        }

        public async Task<IEnumerable<Etudiant>> GetEtudiantsAsync(int idPromotion)
        {
            return await _context.Etudiants
                .Include(e => e.Notes)
                .Include(e => e.Inscriptions)
                .Include(e => e.Paiements)
                .Include(e => e.Presences)
                .Include(e => e.Documents)
                .Where(e => e.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cours>> GetCoursAsync(int idPromotion)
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
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idPromotion)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Site)
                .Include(i => i.AnneeAccademique)
                .Where(i => i.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        //public async Task<IEnumerable<Frais>> GetFraisAsync(int idPromotion)
        //{
        //    return await _context.Frais
        //        .Include(f => f.Paiements)
        //        .Where(f => f.IdPromotion == idPromotion)
        //        .ToListAsync();
        //}


        public async Task<IEnumerable<Evaluation>> GetEvaluationsAsync(int idPromotion)
        {
            return await _context.Evaluations
                .Include(e => e.Course)
                .Where(e => e.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetByStatutAsync(bool statut)
        {
            return await _context.Promotions
                .Include(p => p.Option)
                .Include(p => p.Departement)
                .Where(p => p.Statut == statut)
                .ToListAsync();
        }

        public async Task<IEnumerable<Promotion>> GetByFaculteAsync(int idFaculte)
        {
            return await _context.Promotions
                .Include(p => p.Option)
                .Include(p => p.Departement)
                .Where(p => p.Departement.IdFaculte == idFaculte)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Frais>> GetFraisAsync(int idPromotion)
        {
            return await _context.Frais
                .Include(f => f.Promotion)
                .Where(f => f.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null)
                return false;

            promotion.Statut = !promotion.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
