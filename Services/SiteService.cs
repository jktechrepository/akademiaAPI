using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace akademiaAPI.Services
{
    public class SiteService : ISiteRepository
    {
        private readonly akademiaDbContext _context;

        public SiteService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Site>> GetAllAsync()
        {
            return await _context.Sites
                .Include(e => e.Universite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<Site> GetByIdAsync(int id)
        {
            return await _context.Sites
               // .Include(e => e.Promotions)
                .Include(e => e.Inscriptions)
                .Include(e => e.GroupesMessages)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.IdSite == id);
        }

        public async Task<IEnumerable<Site>> GetByIdUniversiteAsync(int id)
        {
            return await _context.Sites
                .Where(e => e.Universite.IdUniversite == id)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<Site> GetByNomAsync(string nom)
        {
            return await _context.Sites
                //.Include(e => e.Promotions)
                .Include(e => e.Inscriptions)
                .Include(e => e.GroupesMessages)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.Nom == nom);
        }

        //public async Task<Site> GetByCodeAsync(string code)
        //{
        //    return await _context.Sites
        //        .Include(e => e.Promotions)
        //        .Include(e => e.Utilisateurs)
        //        .Include(e => e.Enseignants)
        //        .Include(e => e.Departements)
        //        .Include(e => e.AnneeAccademiques)
        //        .Include(e => e.Inscriptions)
        //        .Include(e => e.GroupesMessages)
        //        .FirstOrDefaultAsync(e => e.Code == code);
        //}

        //public async Task<IEnumerable<Site>> GetByStatutAsync(bool statut)
        //{
        //    return await _context.Sites
        //        .Include(e => e.Promotions)
        //        .Include(e => e.Utilisateurs)
        //        .Include(e => e.Enseignants)
        //        .Include(e => e.Departements)
        //        .Include(e => e.AnneeAccademiques)
        //        .Include(e => e.Inscriptions)
        //        .Include(e => e.GroupesMessages)
        //        .Where(e => e.Statut == statut)
        //        .ToListAsync();
        //}

        public async Task<Site> CreateAsync(Site site)
        {
            site.DateCreation = DateTime.Now;
            
            _context.Sites.Add(site);
            await _context.SaveChangesAsync();
            
            return site;
        }

        public async Task<Site> UpdateAsync(Site site)
        {
            var existingSite = await _context.Sites.FindAsync(site.IdSite);
            if (existingSite == null)
                return null;

            _context.Entry(existingSite).CurrentValues.SetValues(site);
            await _context.SaveChangesAsync();
            return existingSite;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var site = await _context.Sites.FindAsync(id);
            if (site == null)
                return false;

            _context.Sites.Remove(site);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Sites.AnyAsync(e => e.IdSite == id);
        }

        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Sites.AnyAsync(e => e.Nom == nom);
        }

        //public async Task<bool> ExistsByCodeAsync(string code)
        //{
        //    return await _context.Sites.AnyAsync(e => e.Code == code);
        //}

        public async Task<IEnumerable<Promotion>> GetPromotionsAsync(int idSite)
        {
            return await _context.Promotions
                .Include(c => c.Departement)
                .Include(c => c.Option)
                .Include(c => c.Etudiants)
                .Include(c => c.CoursPromotions)
                .ThenInclude(cp => cp.Cours)
                .Include(c => c.Inscriptions)
                .Include(c => c.Evaluations)
                .Where(c => c.Faculte.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetUtilisateursAsync(int idSite)
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                .Where(u => u.IdUniversite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Departement>> GetDepartementsAsync(int idSite)
        {
            return await _context.Departements
                .Include(s => s.Faculte)
                .Include(s => s.Options)
                .Include(s => s.Promotions)
                .Where(s => s.Faculte.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> GetInscriptionsAsync(int idSite)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.AnneeAccademique)
                .Where(i => i.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<GroupeMessage>> GetGroupesMessagesAsync(int idSite)
        {
            return await _context.GroupeMessages
                .Include(g => g.Utilisateur)
                .Include(g => g.Messages)
                .Where(g => g.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByTypeAsync(string type)
        {
            return await _context.Sites
                .Include(s => s.Universite)
                .Where(s => s.Type == type)
                .Where(s => s.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByProvinceAsync(string province)
        {
            return await _context.Sites
                .Include(s => s.Universite)
                .Where(s => s.Province == province)
                .Where(s => s.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByVilleAsync(string ville)
        {
            return await _context.Sites
                .Include(s => s.Universite)
                .Where(s => s.Ville == ville)
                .Where(s => s.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByCommuneAsync(string commune)
        {
            return await _context.Sites
                .Include(s => s.Universite)
                .Where(s => s.Commune == commune)
                .Where(s => s.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByStatutAsync(bool statut)
        {
            return await _context.Sites
                .Include(s => s.Universite)
                .Where(s => s.Statut == statut)
                .ToListAsync();
        }

        public async Task<IEnumerable<Site>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Sites
                .Include(s => s.Universite)
                .Where(s => s.IdUniversite == idUniversite)
                .Where(s => s.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Faculte>> GetFacultesAsync(int idSite)
        {
            return await _context.Facultes
                .Include(f => f.Site)
                .Where(f => f.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<GroupeMessage>> GetGroupeMessagesAsync(int idSite)
        {
            return await _context.GroupeMessages
                .Include(gm => gm.Site)
                .Where(gm => gm.IdSite == idSite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var site = await _context.Sites.FindAsync(id);
            if (site == null)
                return false;

            site.Statut = !site.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
