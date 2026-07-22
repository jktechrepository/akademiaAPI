using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface INoteRepository
    {
        Task<IEnumerable<Note>> GetAllAsync();
        Task<Note> GetByIdAsync(int id);
        Task<IEnumerable<Note>> GetByEtudiantAsync(int idEtudiant);
        Task<IEnumerable<Note>> GetByCoursAsync(int idCours);
        Task<IEnumerable<Note>> GetByProfesseurAsync(int idProfesseur);
        Task<IEnumerable<Note>> GetByAnneeAccademiqueAsync(int idAnneeAccademique);
        Task<IEnumerable<Note>> GetBySessionAsync(string session);
        Task<Note> CreateAsync(Note note);
        Task<Note> UpdateAsync(Note note);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ToggleStatutAsync(int id);
    }
}
