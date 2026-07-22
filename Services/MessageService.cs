using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class MessageService : IMessageRepository
    {
        private readonly akademiaDbContext _context;

        public MessageService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Message>> GetAllAsync()
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.Destinateur)
                .Include(m => m.GroupeMessage)
                .ToListAsync();
        }

        public async Task<Message> GetByIdAsync(int id)
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.Destinateur)
                .Include(m => m.GroupeMessage)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(m => m.IdMessage == id);
        }

        public async Task<IEnumerable<Message>> GetByExpediteurAsync(int idExpediteur)
        {
            return await _context.Messages
                .Include(m => m.Destinateur)
                .Include(m => m.GroupeMessage)
                .Where(m => m.IdExpediteur == idExpediteur)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetByDestinateurAsync(int idDestinateur)
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.GroupeMessage)
                .Where(m => m.IdDestinateur == idDestinateur)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetByGroupeAsync(int idGroupe)
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.Destinateur)
                .Where(m => m.IdGroupe == idGroupe)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetConversationAsync(int idExpediteur, int idDestinateur)
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.Destinateur)
                .Where(m => (m.IdExpediteur == idExpediteur && m.IdDestinateur == idDestinateur) ||
                           (m.IdExpediteur == idDestinateur && m.IdDestinateur == idExpediteur))
                .Where(e => e.Statut == true)
                .OrderBy(m => m.DateEnvoi)
                .ToListAsync();
        }

        public async Task<Message> CreateAsync(Message message)
        {
            message.DateEnvoi = DateTime.Now;
            
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<Message> UpdateAsync(Message message)
        {
            var existingMessage = await _context.Messages.FindAsync(message.IdMessage);
            if (existingMessage == null)
                return null;

            _context.Entry(existingMessage).CurrentValues.SetValues(message);
            await _context.SaveChangesAsync();
            return existingMessage;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message == null)
                return false;

            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Messages.AnyAsync(m => m.IdMessage == id);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message == null)
                return false;

            message.Statut = !message.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
