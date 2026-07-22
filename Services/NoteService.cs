using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class NoteService : INoteRepository
    {
        private readonly akademiaDbContext _context;

        public NoteService(akademiaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Note>> GetAllAsync()
        {
            return await _context.Notes
                .Where(e => e.Statut == true)
                .Include(n => n.AnneeAccademique)
                .ToListAsync();
        }

        public async Task<Note> GetByIdAsync(int id)
        {
            return await _context.Notes
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(n => n.IdNote == id);
        }

        public async Task<IEnumerable<Note>> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.Notes
                .Where(n => n.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Note>> GetByCoursAsync(int idCours)
        {
            return await _context.Notes
                .Where(n => n.IdCours == idCours)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Note>> GetByProfesseurAsync(int idProfesseur)
        {
            return await _context.Notes
                .Where(n => n.IdProfesseur == idProfesseur)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Note>> GetByAnneeAccademiqueAsync(int idAnneeAccademique)
        {
            return await _context.Notes
                .Where(n => n.IdAnneeAccademique == idAnneeAccademique)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Note>> GetBySessionAsync(string session)
        {
            return await _context.Notes
                .Where(n => n.Session == session)
                .ToListAsync();
        }

        public async Task<Note> CreateAsync(Note note)
        {
            note.DateCreation = DateTime.Now;
            
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
            return note;
        }

        public async Task<Note> UpdateAsync(Note note)
        {
            var existingNote = await _context.Notes.FindAsync(note.IdNote);
            if (existingNote == null)
                return null;

            _context.Entry(existingNote).CurrentValues.SetValues(note);
            await _context.SaveChangesAsync();
            return existingNote;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
                return false;

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Notes.AnyAsync(n => n.IdNote == id);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
                return false;

            note.Statut = !note.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
