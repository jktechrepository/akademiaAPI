using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class GroupeMessageService : IGroupeMessageRepository
    {
        private readonly akademiaDbContext _context;

        public GroupeMessageService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GroupeMessage>> GetAllAsync()
        {
            return await _context.GroupeMessages
                .Include(g => g.Site)
                .Include(g => g.Utilisateur)
                .Include(g => g.Messages)
                .Where(e => e.Statut == true)
                .OrderByDescending(g => g.DateCreation)
                .ToListAsync();
        }
        public async Task<GroupeMessage> GetByIdAsync(int id)
        {
            return await _context.GroupeMessages
                .Include(g => g.Site)
                .Include(g => g.Utilisateur)
                .Include(g => g.Messages)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(g => g.IdGroupe == id);
        }
        public async Task<GroupeMessage> GetByNomAsync(string nom)
        {
            return await _context.GroupeMessages
                .Include(g => g.Site)
                .Include(g => g.Utilisateur)
                .Include(g => g.Messages)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(g => g.NomGroupe == nom);
        }
        public async Task<IEnumerable<GroupeMessage>> GetBySiteAsync(int idSite)
        {
            return await _context.GroupeMessages
                .Include(g => g.Utilisateur)
                .Include(g => g.Messages)
                .Where(g => g.IdSite == idSite)
                .Where(e => e.Statut == true)
                .OrderByDescending(g => g.DateCreation)
                .ToListAsync();
        }
        public async Task<IEnumerable<GroupeMessage>> GetByUtilisateurAsync(int idUtilisateur)
        {
            return await _context.GroupeMessages
                .Include(g => g.Site)
                .Include(g => g.Messages)
                .Where(g => g.CreePar == idUtilisateur)
                .Where(e => e.Statut == true)
                .OrderByDescending(g => g.DateCreation)
                .ToListAsync();
        }

        //public async Task<IEnumerable<GroupeMessage>> GetByTypeAsync(string type)
        //{
        //    return await _context.GroupeMessages
        //        .Include(g => g.Site)
        //        .Include(g => g.Utilisateur)
        //        .Include(g => g.Messages)
        //        .Where(g => g.Type == type)
        //        .OrderByDescending(g => g.DateCreation)
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<GroupeMessage>> GetByDateCreationAsync(DateTime date)
        {
            return await _context.GroupeMessages
                .Include(g => g.Site)
                .Include(g => g.Utilisateur)
                .Include(g => g.Messages)
                .Where(g => g.DateCreation.Date == date.Date)
                .Where(e => e.Statut == true)
                .OrderByDescending(g => g.DateCreation)
                .ToListAsync();
        }
        public async Task<GroupeMessage> CreateAsync(GroupeMessage groupeMessage)
        {
            groupeMessage.DateCreation = DateTime.Now;
            
            _context.GroupeMessages.Add(groupeMessage);
            await _context.SaveChangesAsync();
            return groupeMessage;
        }
        public async Task<GroupeMessage> UpdateAsync(GroupeMessage groupeMessage)
        {
            var existingGroupeMessage = await _context.GroupeMessages.FindAsync(groupeMessage.IdGroupe);
            if (existingGroupeMessage == null)
                return null;

            _context.Entry(existingGroupeMessage).CurrentValues.SetValues(groupeMessage);
            await _context.SaveChangesAsync();
            return existingGroupeMessage;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var groupeMessage = await _context.GroupeMessages.FindAsync(id);
            if (groupeMessage == null)
                return false;

            _context.GroupeMessages.Remove(groupeMessage);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.GroupeMessages.AnyAsync(g => g.IdGroupe == id);
        }
        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.GroupeMessages.AnyAsync(g => g.NomGroupe == nom);
        }
        public async Task<IEnumerable<Message>> GetMessagesAsync(int idGroupe)
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.GroupeMessage)
                .Where(m => m.IdGroupe == idGroupe)
                .Where(e => e.Statut == true)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var groupeMessage = await _context.GroupeMessages.FindAsync(id);
            if (groupeMessage == null)
                return false;

            groupeMessage.Statut = !groupeMessage.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
