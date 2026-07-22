using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnneeAccademiqueController : ControllerBase
    {
        private readonly IAnneeAccademiqueRepository _anneeAccademiqueRepository;

        public AnneeAccademiqueController(IAnneeAccademiqueRepository anneeAccademiqueRepository)
        {
            _anneeAccademiqueRepository = anneeAccademiqueRepository;
        }

        // GET: api/AnneeAccademique
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnneeAccademique>>> GetAnneeAccademiques()
        {
            var anneeAccademiques = await _anneeAccademiqueRepository.GetAllAsync();
            return Ok(anneeAccademiques);
        }

        // GET: api/AnneeAccademique/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<AnneeAccademique>>> GetAnneeAccademiqueByUniversite(int idUniversite)
        {
            var annees = await _anneeAccademiqueRepository.GetAllAsync();
            var anneesByUniversite = annees.Where(a => a.IdUniversite == idUniversite).ToList();
            return Ok(anneesByUniversite);
        }

        // GET: api/AnneeAccademique/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AnneeAccademique>> GetAnneeAccademique(int id)
        {
            var anneeAccademique = await _anneeAccademiqueRepository.GetByIdAsync(id);
            if (anneeAccademique == null)
            {
                return NotFound();
            }
            return Ok(anneeAccademique);
        }

        // GET: api/AnneeAccademique/annee/2024
        [HttpGet("annee/{annee}")]
        //public async Task<ActionResult<AnneeAccademique>> GetAnneeAccademiqueByAnnee(int annee)
        //{
        //    var anneeAccademique = await _anneeAccademiqueRepository.GetByAnneeAsync(annee);
        //    if (anneeAccademique == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(anneeAccademique);
        //}

        // GET: api/AnneeAccademique/actuelle
        [HttpGet("actuelle")]
        //public async Task<ActionResult<AnneeAccademique>> GetAnneeAccademiqueActuelle()
        //{
        //    var anneeAccademique = await _anneeAccademiqueRepository.GetActuelleAsync();
        //    if (anneeAccademique == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(anneeAccademique);
        //}

        // GET: api/AnneeAccademique/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<AnneeAccademique>>> GetAnneeAccademiquesByStatut(bool statut)
        //{
        //    var anneeAccademiques = await _anneeAccademiqueRepository.GetByStatutAsync(statut);
        //    return Ok(anneeAccademiques);
        //}

        // GET: api/AnneeAccademique/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> AnneeAccademiqueExists(int id)
        {
            var exists = await _anneeAccademiqueRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // GET: api/AnneeAccademique/exists/annee/2024
        [HttpGet("exists/annee/{annee}")]
        //public async Task<ActionResult<bool>> AnneeAccademiqueExistsByAnnee(int annee)
        //{
        //    var exists = await _anneeAccademiqueRepository.ExistsByAnneeAsync(annee);
        //    return Ok(exists);
        //}

        // POST: api/AnneeAccademique
        [HttpPost]
        public async Task<ActionResult<AnneeAccademique>> CreateAnneeAccademique(AnneeAccademique anneeAccademique)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdAnneeAccademique = await _anneeAccademiqueRepository.CreateAsync(anneeAccademique);
            return CreatedAtAction(nameof(GetAnneeAccademique), new { id = createdAnneeAccademique.IdAnneeAccademique }, createdAnneeAccademique);
        }

        // PUT: api/AnneeAccademique/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAnneeAccademique(int id, AnneeAccademique anneeAccademique)
        {
            if (id != anneeAccademique.IdAnneeAccademique)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedAnneeAccademique = await _anneeAccademiqueRepository.UpdateAsync(anneeAccademique);
            if (updatedAnneeAccademique == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/AnneeAccademique/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnneeAccademique(int id)
        {
            var success = await _anneeAccademiqueRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/AnneeAccademique/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _anneeAccademiqueRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Année académique non trouvée" });
                }

                // Récupérer l'année académique mise à jour
                var anneeAccademiqueAvecRelations = await _anneeAccademiqueRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    anneeAccademique = anneeAccademiqueAvecRelations,
                    nouveauStatut = anneeAccademiqueAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
