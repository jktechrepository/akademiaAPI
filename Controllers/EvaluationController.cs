using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EvaluationController : ControllerBase
    {
        private readonly IEvaluationRepository _evaluationRepository;

        public EvaluationController(IEvaluationRepository evaluationRepository)
        {
            _evaluationRepository = evaluationRepository;
        }

        // GET: api/Evaluation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Evaluation>>> GetEvaluations()
        {
            var evaluations = await _evaluationRepository.GetAllAsync();
            return Ok(evaluations);
        }

        // GET: api/Evaluation/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Evaluation>> GetEvaluation(int id)
        {
            var evaluation = await _evaluationRepository.GetByIdAsync(id);
            if (evaluation == null)
            {
                return NotFound();
            }
            return Ok(evaluation);
        }

        // GET: api/Evaluation/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<Evaluation>>> GetEvaluationsByCours(int idCours)
        {
            var evaluations = await _evaluationRepository.GetByCoursAsync(idCours);
            return Ok(evaluations);
        }

        // GET: api/Evaluation/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<Evaluation>>> GetEvaluationsByPromotion(int idPromotion)
        {
            var evaluations = await _evaluationRepository.GetByPromotionAsync(idPromotion);
            return Ok(evaluations);
        }

        // GET: api/Evaluation/type/Examen
        [HttpGet("type/{type}")]
        public async Task<ActionResult<IEnumerable<Evaluation>>> GetEvaluationsByType(string type)
        {
            var evaluations = await _evaluationRepository.GetByTypeAsync(type);
            return Ok(evaluations);
        }

        // GET: api/Evaluation/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Evaluation>>> GetEvaluationsByStatut(bool statut)
        //{
        //    var evaluations = await _evaluationRepository.GetByStatutAsync(statut);
        //    return Ok(evaluations);
        //}

        // GET: api/Evaluation/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> EvaluationExists(int id)
        {
            var exists = await _evaluationRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Evaluation
        [HttpPost]
        public async Task<ActionResult<Evaluation>> CreateEvaluation(Evaluation evaluation)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdEvaluation = await _evaluationRepository.CreateAsync(evaluation);
            return CreatedAtAction(nameof(GetEvaluation), new { id = createdEvaluation.IdEvaluation }, createdEvaluation);
        }

        // PUT: api/Evaluation/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvaluation(int id, Evaluation evaluation)
        {
            if (id != evaluation.IdEvaluation)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedEvaluation = await _evaluationRepository.UpdateAsync(evaluation);
            if (updatedEvaluation == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Evaluation/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvaluation(int id)
        {
            var success = await _evaluationRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Evaluation/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _evaluationRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Évaluation non trouvée" });
                }

                // Récupérer l'évaluation mise à jour
                var evaluationAvecRelations = await _evaluationRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    evaluation = evaluationAvecRelations,
                    nouveauStatut = evaluationAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
