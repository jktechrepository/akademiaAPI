using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NoteController : ControllerBase
    {
        private readonly INoteRepository _noteRepository;

        public NoteController(INoteRepository noteRepository)
        {
            _noteRepository = noteRepository;
        }

        // GET: api/Note
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotes()
        {
            var notes = await _noteRepository.GetAllAsync();
            return Ok(notes);
        }

        // GET: api/Note/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Note>> GetNote(int id)
        {
            var note = await _noteRepository.GetByIdAsync(id);
            if (note == null)
            {
                return NotFound();
            }
            return Ok(note);
        }

        // GET: api/Note/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesByEtudiant(int idEtudiant)
        {
            var notes = await _noteRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(notes);
        }

        // GET: api/Note/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesByCours(int idCours)
        {
            var notes = await _noteRepository.GetByCoursAsync(idCours);
            return Ok(notes);
        }

        // GET: api/Note/professeur/5
        [HttpGet("professeur/{idProfesseur}")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesByProfesseur(int idProfesseur)
        {
            var notes = await _noteRepository.GetByProfesseurAsync(idProfesseur);
            return Ok(notes);
        }

        // GET: api/Note/annee/5
        [HttpGet("annee/{idAnneeAccademique}")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesByAnneeAccademique(int idAnneeAccademique)
        {
            var notes = await _noteRepository.GetByAnneeAccademiqueAsync(idAnneeAccademique);
            return Ok(notes);
        }

        // GET: api/Note/session/{session}
        [HttpGet("session/{session}")]
        public async Task<ActionResult<IEnumerable<Note>>> GetNotesBySession(string session)
        {
            var notes = await _noteRepository.GetBySessionAsync(session);
            return Ok(notes);
        }

        // POST: api/Note
        [HttpPost]
        public async Task<ActionResult<Note>> CreateNote(Note note)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdNote = await _noteRepository.CreateAsync(note);
            return CreatedAtAction(nameof(GetNote), new { id = createdNote.IdNote }, createdNote);
        }

        // PUT: api/Note/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, Note note)
        {
            if (id != note.IdNote)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedNote = await _noteRepository.UpdateAsync(note);
            if (updatedNote == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Note/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var exists = await _noteRepository.ExistsAsync(id);
            if (!exists)
            {
                return NotFound();
            }

            await _noteRepository.DeleteAsync(id);
            return NoContent();
        }

        // PUT: api/Note/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _noteRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Note non trouvée" });
                }

                // Récupérer la note mise à jour
                var noteAvecRelations = await _noteRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    note = noteAvecRelations,
                    nouveauStatut = noteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
