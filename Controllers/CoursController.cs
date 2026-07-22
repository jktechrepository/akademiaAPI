using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursController : ControllerBase
    {
        private readonly ICoursRepository _coursRepository;

        public CoursController(ICoursRepository coursRepository)
        {
            _coursRepository = coursRepository;
        }

        // GET: api/Cours
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCours()
        {
            var cours = await _coursRepository.GetAllAsync();
            return Ok(cours);
        }

        // GET: api/Cours/Site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCoursBySite(int idSite)
        {
            var cours = await _coursRepository.GetAllBySiteAsync(idSite);
            return Ok(cours);
        }

        // GET: api/Cours/Site/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCoursByUniversite(int idUniversite)
        {
            var cours = await _coursRepository.GetAllByUniversiteAsync(idUniversite);
            return Ok(cours);
        }

        // GET: api/Cours/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cours>> GetCours(int id)
        {
            var cours = await _coursRepository.GetByIdAsync(id);
            if (cours == null)
            {
                return NotFound();
            }
            return Ok(cours);
        }

        // GET: api/Cours/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCoursByPromotion(int idPromotion)
        {
            var cours = await _coursRepository.GetByPromotionAsync(idPromotion);
            return Ok(cours);
        }

        // GET: api/Cours/enseignant/{idEnseignant}/universite/{idUniversite}
        [HttpGet("enseignant/{idEnseignant}/universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Cours>>> GetCoursByEnseignant(int idEnseignant, int idUniversite)
        {
            var cours = await _coursRepository.GetAllByEnseignantAsync(idEnseignant, idUniversite);
            return Ok(cours);
        }

        // GET: api/Cours/professeur/5
        //[HttpGet("professeur/{idProfesseur}")]
        //public async Task<ActionResult<IEnumerable<Cours>>> GetCoursByProfesseur(int idProfesseur)
        //{
        //    var cours = await _coursRepository.GetByProfesseurAsync(idProfesseur);
        //    return Ok(cours);
        //}

        // GET: api/Cours/5/notes
        [HttpGet("{id}/notes")]
        public async Task<ActionResult<IEnumerable<Note>>> GetCoursNotes(int id)
        {
            var notes = await _coursRepository.GetNotesAsync(id);
            return Ok(notes);
        }

        // GET: api/Cours/5/evaluations
        [HttpGet("{id}/evaluations")]
        public async Task<ActionResult<IEnumerable<Evaluation>>> GetCoursEvaluations(int id)
        {
            var evaluations = await _coursRepository.GetEvaluationsAsync(id);
            return Ok(evaluations);
        }

        // GET: api/Cours/5/ressources
        [HttpGet("{id}/ressources")]
        public async Task<ActionResult<IEnumerable<RessourcePedagogique>>> GetCoursRessources(int id)
        {
            var ressources = await _coursRepository.GetRessourcesAsync(id);
            return Ok(ressources);
        }

        // POST: api/Cours
        [HttpPost]
        public async Task<ActionResult<Cours>> CreateCours(Cours cours)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdCours = await _coursRepository.CreateAsync(cours);
            return CreatedAtAction(nameof(GetCours), new { id = createdCours.IdCours }, createdCours);
        }

        // PUT: api/Cours/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCours(int id, Cours cours)
        {
            if (id != cours.IdCours)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedCours = await _coursRepository.UpdateAsync(cours);
            if (updatedCours == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Cours/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCours(int id)
        {
            var exists = await _coursRepository.ExistsAsync(id);
            if (!exists)
            {
                return NotFound();
            }

            await _coursRepository.DeleteAsync(id);
            return NoContent();
        }

        // PUT: api/Cours/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _coursRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Cours non trouvé" });
                }

                // Récupérer le cours mis à jour
                var coursAvecRelations = await _coursRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    cours = coursAvecRelations,
                    nouveauStatut = coursAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
