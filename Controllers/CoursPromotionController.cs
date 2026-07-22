using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursPromotionController : ControllerBase
    {
        private readonly ICoursPromotionRepository _coursPromotionRepository;

        public CoursPromotionController(ICoursPromotionRepository coursPromotionRepository)
        {
            _coursPromotionRepository = coursPromotionRepository;
        }

        // GET: api/CoursPromotion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CoursPromotion>>> GetCoursPromotions()
        {
            var coursPromotions = await _coursPromotionRepository.GetAllAsync();
            return Ok(coursPromotions);
        }

        // GET: api/CoursPromotion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CoursPromotion>> GetCoursPromotion(int id)
        {
            var coursPromotion = await _coursPromotionRepository.GetByIdAsync(id);
            if (coursPromotion == null)
            {
                return NotFound();
            }
            return Ok(coursPromotion);
        }

        // POST: api/CoursPromotion
        [HttpPost]
        public async Task<ActionResult<CoursPromotion>> PostCoursPromotion(CoursPromotion coursPromotion)
        {
            try
            {
                var createdCoursPromotion = await _coursPromotionRepository.CreateAsync(coursPromotion);
                return CreatedAtAction(nameof(GetCoursPromotion), new { id = createdCoursPromotion.IdCoursPromotion }, createdCoursPromotion);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la création : {ex.Message}");
            }
        }

        // PUT: api/CoursPromotion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCoursPromotion(int id, CoursPromotion coursPromotion)
        {
            if (id != coursPromotion.IdCoursPromotion)
            {
                return BadRequest();
            }

            try
            {
                await _coursPromotionRepository.UpdateAsync(coursPromotion);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la mise à jour : {ex.Message}");
            }
        }

        // DELETE: api/CoursPromotion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoursPromotion(int id)
        {
            var result = await _coursPromotionRepository.DeleteAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        // GET: api/CoursPromotion/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<CoursPromotion>>> GetCoursPromotionsByCours(int idCours)
        {
            var coursPromotions = await _coursPromotionRepository.GetByCoursAsync(idCours);
            return Ok(coursPromotions);
        }

        // GET: api/CoursPromotion/promotion/5
        [HttpGet("promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<CoursPromotion>>> GetCoursPromotionsByPromotion(int idPromotion)
        {
            var coursPromotions = await _coursPromotionRepository.GetByPromotionAsync(idPromotion);
            return Ok(coursPromotions);
        }

        // GET: api/CoursPromotion/cours/{idCours}/promotion/{idPromotion}
        [HttpGet("cours/{idCours}/promotion/{idPromotion}")]
        public async Task<ActionResult<CoursPromotion>> GetCoursPromotionByCoursAndPromotion(int idCours, int idPromotion)
        {
            var coursPromotion = await _coursPromotionRepository.GetByCoursAndPromotionAsync(idCours, idPromotion);
            if (coursPromotion == null)
            {
                return NotFound();
            }
            return Ok(coursPromotion);
        }

        // GET: api/CoursPromotion/active
        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<CoursPromotion>>> GetActiveCoursPromotions()
        {
            var coursPromotions = await _coursPromotionRepository.GetActiveAsync();
            return Ok(coursPromotions);
        }

        // GET: api/CoursPromotion/inactive
        [HttpGet("inactive")]
        public async Task<ActionResult<IEnumerable<CoursPromotion>>> GetInactiveCoursPromotions()
        {
            var coursPromotions = await _coursPromotionRepository.GetInactiveAsync();
            return Ok(coursPromotions);
        }

        // POST: api/CoursPromotion/multiple
        [HttpPost("multiple")]
        public async Task<ActionResult<IEnumerable<CoursPromotion>>> PostMultipleCoursPromotions(IEnumerable<CoursPromotion> coursPromotions)
        {
            try
            {
                var createdCoursPromotions = await _coursPromotionRepository.CreateMultipleAsync(coursPromotions);
                return Ok(createdCoursPromotions);
            }
            catch (Exception ex)
            {
                return BadRequest($"Erreur lors de la création multiple : {ex.Message}");
            }
        }

        // DELETE: api/CoursPromotion/cours/5
        [HttpDelete("cours/{idCours}")]
        public async Task<IActionResult> DeleteCoursPromotionsByCours(int idCours)
        {
            var result = await _coursPromotionRepository.DeleteByCoursAsync(idCours);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        // DELETE: api/CoursPromotion/promotion/5
        [HttpDelete("promotion/{idPromotion}")]
        public async Task<IActionResult> DeleteCoursPromotionsByPromotion(int idPromotion)
        {
            var result = await _coursPromotionRepository.DeleteByPromotionAsync(idPromotion);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        // PUT: api/CoursPromotion/5/activate
        [HttpPut("{id}/activate")]
        public async Task<IActionResult> ActivateCoursPromotion(int id)
        {
            var result = await _coursPromotionRepository.ActivateAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        // PUT: api/CoursPromotion/5/deactivate
        [HttpPut("{id}/deactivate")]
        public async Task<IActionResult> DeactivateCoursPromotion(int id)
        {
            var result = await _coursPromotionRepository.DeactivateAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        // PUT: api/CoursPromotion/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _coursPromotionRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "CoursPromotion non trouvé" });
                }

                // Récupérer le coursPromotion mis à jour
                var coursPromotionAvecRelations = await _coursPromotionRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    coursPromotion = coursPromotionAvecRelations,
                    nouveauStatut = coursPromotionAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
