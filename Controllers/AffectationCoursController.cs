using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AffectationCoursController : ControllerBase
    {
        private readonly IAffectationCoursRepository _affectationCoursRepository;

        public AffectationCoursController(IAffectationCoursRepository affectationCoursRepository)
        {
            _affectationCoursRepository = affectationCoursRepository;
        }

        // GET: api/AffectationCours
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetAll()
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetAllAsync();
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AffectationCours>> GetById(int id)
        {
            try
            {
                var affectation = await _affectationCoursRepository.GetByIdAsync(id);
                if (affectation == null)
                {
                    return NotFound($"Affectation de cours avec l'ID {id} non trouvée.");
                }

                return Ok(affectation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // POST: api/AffectationCours
        [HttpPost]
        public async Task<ActionResult<AffectationCours>> Create(AffectationCours affectationCours)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdAffectation = await _affectationCoursRepository.CreateAsync(affectationCours);
                return CreatedAtAction(nameof(GetById), new { id = createdAffectation.IdAffectationCours }, createdAffectation);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // PUT: api/AffectationCours/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AffectationCours affectationCours)
        {
            try
            {
                if (id != affectationCours.IdAffectationCours)
                {
                    return BadRequest("L'ID dans l'URL ne correspond pas à l'ID dans le corps de la requête.");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatedAffectation = await _affectationCoursRepository.UpdateAsync(affectationCours);
                return Ok(updatedAffectation);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // DELETE: api/AffectationCours/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _affectationCoursRepository.DeleteAsync(id);
                if (!success)
                {
                    return NotFound($"Affectation de cours avec l'ID {id} non trouvée.");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/enseignant/5
        [HttpGet("enseignant/{idEnseignant}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetByEnseignant(int idEnseignant)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetByEnseignantAsync(idEnseignant);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetByCours(int idCours)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetByCoursAsync(idCours);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/annee-scolaire/5
        [HttpGet("annee-scolaire/{idAnneeAccademique}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetByAnneeAccademique(int idAnneeAccademique)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetByAnneeAccademiqueAsync(idAnneeAccademique);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/enseignant/5/annee-scolaire/3
        [HttpGet("enseignant/{idEnseignant}/annee-scolaire/{idAnneeAccademique}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetByEnseignantAndAnneeAccademique(int idEnseignant, int idAnneeAccademique)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetByEnseignantAndAnneeAccademiqueAsync(idEnseignant, idAnneeAccademique);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/cours/5/annee-scolaire/3
        [HttpGet("cours/{idCours}/annee-scolaire/{idAnneeAccademique}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetByCoursAndAnneeAccademique(int idCours, int idAnneeAccademique)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetByCoursAndAnneeAccademiqueAsync(idCours, idAnneeAccademique);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/actives
        [HttpGet("actives")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetActives()
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetActivesAsync();
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/actives/enseignant/5
        [HttpGet("actives/enseignant/{idEnseignant}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetActivesByEnseignant(int idEnseignant)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetActivesByEnseignantAsync(idEnseignant);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // GET: api/AffectationCours/actives/cours/5
        [HttpGet("actives/cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<AffectationCours>>> GetActivesByCours(int idCours)
        {
            try
            {
                var affectations = await _affectationCoursRepository.GetActivesByCoursAsync(idCours);
                return Ok(affectations);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // POST: api/AffectationCours/desactiver/5
        [HttpPost("desactiver/{id}")]
        public async Task<IActionResult> Desactiver(int id)
        {
            try
            {
                var affectation = await _affectationCoursRepository.GetByIdAsync(id);
                if (affectation == null)
                {
                    return NotFound($"Affectation de cours avec l'ID {id} non trouvée.");
                }

                affectation.Statut = false;
                affectation.DateFinAffectation = DateTime.Now;

                var updatedAffectation = await _affectationCoursRepository.UpdateAsync(affectation);
                return Ok(updatedAffectation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // POST: api/AffectationCours/reactiver/5
        [HttpPost("reactiver/{id}")]
        public async Task<IActionResult> Reactiver(int id)
        {
            try
            {
                var affectation = await _affectationCoursRepository.GetByIdAsync(id);
                if (affectation == null)
                {
                    return NotFound($"Affectation de cours avec l'ID {id} non trouvée.");
                }

                affectation.Statut = true;
                affectation.DateFinAffectation = null;

                var updatedAffectation = await _affectationCoursRepository.UpdateAsync(affectation);
                return Ok(updatedAffectation);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur interne du serveur: {ex.Message}");
            }
        }

        // PUT: api/AffectationCours/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _affectationCoursRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Affectation de cours non trouvée" });
                }

                // Récupérer l'affectation de cours mise à jour
                var affectationCoursAvecRelations = await _affectationCoursRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    affectationCours = affectationCoursAvecRelations,
                    nouveauStatut = affectationCoursAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
