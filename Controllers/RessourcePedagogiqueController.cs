using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RessourcePedagogiqueController : ControllerBase
    {
        private readonly IRessourcePedagogiqueRepository _ressourcePedagogiqueRepository;

        public RessourcePedagogiqueController(IRessourcePedagogiqueRepository ressourcePedagogiqueRepository)
        {
            _ressourcePedagogiqueRepository = ressourcePedagogiqueRepository;
        }

        // GET: api/RessourcePedagogique
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RessourcePedagogique>>> GetRessourcePedagogiques()
        {
            var ressourcePedagogiques = await _ressourcePedagogiqueRepository.GetAllAsync();
            return Ok(ressourcePedagogiques);
        }

        // GET: api/RessourcePedagogique/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RessourcePedagogique>> GetRessourcePedagogique(int id)
        {
            var ressourcePedagogique = await _ressourcePedagogiqueRepository.GetByIdAsync(id);
            if (ressourcePedagogique == null)
            {
                return NotFound();
            }
            return Ok(ressourcePedagogique);
        }

        // GET: api/RessourcePedagogique/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<RessourcePedagogique>>> GetRessourcePedagogiquesByCours(int idCours)
        {
            var ressourcePedagogiques = await _ressourcePedagogiqueRepository.GetByCoursAsync(idCours);
            return Ok(ressourcePedagogiques);
        }

        // GET: api/RessourcePedagogique/enseignant/5
        [HttpGet("enseignant/{idEnseignant}")]
        //public async Task<ActionResult<IEnumerable<RessourcePedagogique>>> GetRessourcePedagogiquesByEnseignant(int idEnseignant)
        //{
        //    var ressourcePedagogiques = await _ressourcePedagogiqueRepository.GetByEnseignantAsync(idEnseignant);
        //    return Ok(ressourcePedagogiques);
        //}

        // GET: api/RessourcePedagogique/type/PDF
        [HttpGet("type/{type}")]
        //public async Task<ActionResult<IEnumerable<RessourcePedagogique>>> GetRessourcePedagogiquesByType(string type)
        //{
        //    var ressourcePedagogiques = await _ressourcePedagogiqueRepository.GetByTypeAsync(type);
        //    return Ok(ressourcePedagogiques);
        //}

        // GET: api/RessourcePedagogique/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<RessourcePedagogique>>> GetRessourcePedagogiquesByStatut(bool statut)
        //{
        //    var ressourcePedagogiques = await _ressourcePedagogiqueRepository.GetByStatutAsync(statut);
        //    return Ok(ressourcePedagogiques);
        //}

        // GET: api/RessourcePedagogique/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> RessourcePedagogiqueExists(int id)
        {
            var exists = await _ressourcePedagogiqueRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/RessourcePedagogique
        [HttpPost]
        public async Task<ActionResult<RessourcePedagogique>> CreateRessourcePedagogique(RessourcePedagogique ressourcePedagogique)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdRessourcePedagogique = await _ressourcePedagogiqueRepository.CreateAsync(ressourcePedagogique);
            return CreatedAtAction(nameof(GetRessourcePedagogique), new { id = createdRessourcePedagogique.IdRessourcePedagogique }, createdRessourcePedagogique);
        }

        // PUT: api/RessourcePedagogique/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRessourcePedagogique(int id, RessourcePedagogique ressourcePedagogique)
        {
            if (id != ressourcePedagogique.IdRessourcePedagogique)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedRessourcePedagogique = await _ressourcePedagogiqueRepository.UpdateAsync(ressourcePedagogique);
            if (updatedRessourcePedagogique == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/RessourcePedagogique/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRessourcePedagogique(int id)
        {
            var success = await _ressourcePedagogiqueRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/RessourcePedagogique/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _ressourcePedagogiqueRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Ressource pédagogique non trouvée" });
                }

                // Récupérer la ressource pédagogique mise à jour
                var ressourcePedagogiqueAvecRelations = await _ressourcePedagogiqueRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    ressourcePedagogique = ressourcePedagogiqueAvecRelations,
                    nouveauStatut = ressourcePedagogiqueAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
