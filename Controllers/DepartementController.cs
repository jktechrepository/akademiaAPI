using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartementController : ControllerBase
    {
        private readonly IDepartementRepository _DepartementRepository;

        public DepartementController(IDepartementRepository DepartementRepository)
        {
            _DepartementRepository = DepartementRepository;
        }

        // GET: api/Departement
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Departement>>> GetDepartements()
        {
            var Departements = await _DepartementRepository.GetAllAsync();
            return Ok(Departements);
        }

        // GET: api/Departement/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Departement>> GetDepartement(int id)
        {
            var Departement = await _DepartementRepository.GetByIdAsync(id);
            if (Departement == null)
            {
                return NotFound();
            }
            return Ok(Departement);
        }

        // GET: api/Departement/faculte/5
        [HttpGet("faculte/{idFaculte}")]
        public async Task<ActionResult<IEnumerable<Departement>>> GetDepartementsByFaculte(int idFaculte)
        {
            var Departements = await _DepartementRepository.GetByFaculteAsync(idFaculte);
            return Ok(Departements);
        }

        // GET: api/Departement/site/5
        [HttpGet("site/{id}")]
        public async Task<ActionResult<IEnumerable<Departement>>> GetDepartementsBySite(int id)
        {
            var Departements = await _DepartementRepository.GetAllBySiteAsync(id);
            return Ok(Departements);
        }

        // GET: api/Departement/universite/5
        [HttpGet("universite/{id}")]
        public async Task<ActionResult<IEnumerable<Departement>>> GetDepartementsByUniversite(int id)
        {
            var Departements = await _DepartementRepository.GetAllByUniversiteAsync(id);
            return Ok(Departements);
        }

        // GET: api/Departement/nom/Scientifique
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Departement>> GetDepartementByNom(string nom)
        {
            var Departement = await _DepartementRepository.GetByNomAsync(nom);
            if (Departement == null)
            {
                return NotFound();
            }
            return Ok(Departement);
        }

        // GET: api/Departement/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Departement>>> GetDepartementsByStatut(bool statut)
        //{
        //    var Departements = await _DepartementRepository.GetByStatutAsync(statut);
        //    return Ok(Departements);
        //}

        // GET: api/Departement/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> DepartementExists(int id)
        {
            var exists = await _DepartementRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Departement
        [HttpPost]
        public async Task<ActionResult<Departement>> CreateDepartement(Departement Departement)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdDepartement = await _DepartementRepository.CreateAsync(Departement);
            return CreatedAtAction(nameof(GetDepartement), new { id = createdDepartement.IdDepartement }, createdDepartement);
        }

        // POST: api/Departement/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<object>> CreateDepartementsBulk([FromBody] List<Departement> departements)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (departements == null || !departements.Any())
            {
                return BadRequest("La liste des départements ne peut pas être vide.");
            }

            if (departements.Count > 100) // Limite de sécurité
            {
                return BadRequest("Vous ne pouvez pas insérer plus de 100 départements en une seule fois.");
            }

            var results = new List<object>();
            var errors = new List<string>();
            var successCount = 0;
            var errorCount = 0;

            foreach (var departement in departements)
            {
                try
                {
                    var createdDepartement = await _DepartementRepository.CreateAsync(departement);
                    results.Add(new
                    {
                        success = true,
                        departement = createdDepartement,
                        message = $"Département '{departement.NomDepartement}' créé avec succès"
                    });
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Erreur lors de la création du département '{departement.NomDepartement}': {ex.Message}");
                    errorCount++;
                }
            }

            return Ok(new
            {
                total = departements.Count,
                successCount = successCount,
                errorCount = errorCount,
                results = results,
                errors = errors,
                message = $"Traitement terminé: {successCount} succès, {errorCount} erreurs sur {departements.Count} départements"
            });
        }

        // PUT: api/Departement/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDepartement(int id, Departement Departement)
        {
            if (id != Departement.IdDepartement)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedDepartement = await _DepartementRepository.UpdateAsync(Departement);
            if (updatedDepartement == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Departement/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepartement(int id)
        {
            var success = await _DepartementRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Departement/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _DepartementRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Département non trouvé" });
                }

                // Récupérer le département mis à jour
                var departementAvecRelations = await _DepartementRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    departement = departementAvecRelations,
                    nouveauStatut = departementAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
