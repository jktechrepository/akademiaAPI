using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FaculteController : ControllerBase
    {
        private readonly IFaculteRepository _faculteRepository;

        public FaculteController(IFaculteRepository faculteRepository)
        {
            _faculteRepository = faculteRepository;
        }

        // GET: api/Faculte
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Faculte>>> GetFacultes()
        {
            var facultes = await _faculteRepository.GetAllAsync();
            return Ok(facultes);
        }

        // GET: api/Faculte/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Faculte>> GetFaculte(int id)
        {
            var faculte = await _faculteRepository.GetByIdAsync(id);
            if (faculte == null)
            {
                return NotFound();
            }
            return Ok(faculte);
        }

        // GET: api/Faculte/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Faculte>>> GetFacultesBySite(int idSite)
        {
            var facultes = await _faculteRepository.GetBySiteAsync(idSite);
            return Ok(facultes);
        }

        // GET: api/Faculte/site/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Faculte>>> GetFacultesByUniversite(int idUniversite)
        {
            var facultes = await _faculteRepository.GetByUniversiteAsync(idUniversite);
            return Ok(facultes);
        }

        // GetByUniversiteAsync

        // GET: api/Faculte/nom/Informatique
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Faculte>> GetFaculteByNom(string nom)
        {
            var faculte = await _faculteRepository.GetByNomAsync(nom);
            if (faculte == null)
            {
                return NotFound();
            }
            return Ok(faculte);
        }

        // GET: api/Faculte/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> FaculteExists(int id)
        {
            var exists = await _faculteRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // GET: api/Faculte/5/Promotions
        [HttpGet("{id}/Promotions")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsByFaculte(int id)
        {
            var Promotions = await _faculteRepository.GetPromotionsAsync(id);
            return Ok(Promotions);
        }

        // POST: api/Faculte
        [HttpPost]
        public async Task<ActionResult<Faculte>> CreateFaculte(Faculte faculte)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Vérifier si une faculte avec le même nom existe déjà dans la même école
            if (faculte.IdSite.HasValue && await _faculteRepository.ExistsByNomAndSiteAsync(faculte.NomFaculte, faculte.IdSite.Value))
            {
                return BadRequest("Une faculte avec ce nom existe déjà dans cette école.");
            }

            var createdFaculte = await _faculteRepository.CreateAsync(faculte);
            return CreatedAtAction(nameof(GetFaculte), new { id = createdFaculte.IdFaculte }, createdFaculte);
        }

        // POST: api/Faculte/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<object>> CreateFacultesBulk([FromBody] List<Faculte> facultes)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (facultes == null || !facultes.Any())
            {
                return BadRequest("La liste des facultés ne peut pas être vide.");
            }

            if (facultes.Count > 100) // Limite de sécurité
            {
                return BadRequest("Vous ne pouvez pas insérer plus de 100 facultés en une seule fois.");
            }

            var results = new List<object>();
            var errors = new List<string>();
            var successCount = 0;
            var errorCount = 0;

            foreach (var faculte in facultes)
            {
                try
                {
                    // Vérifier si une faculte avec le même nom existe déjà dans la même école
                    if (faculte.IdSite.HasValue && await _faculteRepository.ExistsByNomAndSiteAsync(faculte.NomFaculte, faculte.IdSite.Value))
                    {
                        errors.Add($"Faculté '{faculte.NomFaculte}' existe déjà dans le site {faculte.IdSite}");
                        errorCount++;
                        continue;
                    }

                    var createdFaculte = await _faculteRepository.CreateAsync(faculte);
                    results.Add(new
                    {
                        success = true,
                        faculte = createdFaculte,
                        message = $"Faculté '{faculte.NomFaculte}' créée avec succès"
                    });
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Erreur lors de la création de la faculté '{faculte.NomFaculte}': {ex.Message}");
                    errorCount++;
                }
            }

            return Ok(new
            {
                total = facultes.Count,
                successCount = successCount,
                errorCount = errorCount,
                results = results,
                errors = errors,
                message = $"Traitement terminé: {successCount} succès, {errorCount} erreurs sur {facultes.Count} facultés"
            });
        }

        // PUT: api/Faculte/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFaculte(int id, Faculte faculte)
        {
            if (id != faculte.IdFaculte)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingFaculte = await _faculteRepository.GetByIdAsync(id);
            if (existingFaculte == null)
            {
                return NotFound();
            }

            // Vérifier si une autre faculte avec le même nom existe déjà dans la même école
            var faculteWithSameName = await _faculteRepository.GetByNomAsync(faculte.NomFaculte);
            if (faculteWithSameName != null && faculteWithSameName.IdFaculte != id && faculteWithSameName.IdSite == faculte.IdSite)
            {
                return BadRequest("Une faculte avec ce nom existe déjà dans cette école.");
            }

            var updatedFaculte = await _faculteRepository.UpdateAsync(faculte);
            if (updatedFaculte == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Faculte/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFaculte(int id)
        {
            var faculte = await _faculteRepository.GetByIdAsync(id);
            if (faculte == null)
            {
                return NotFound();
            }

            // Vérifier s'il y a des Promotions associées
            var Promotions = await _faculteRepository.GetPromotionsAsync(id);
            if (Promotions.Any())
            {
                return BadRequest("Impossible de supprimer cette faculte car elle contient des Promotions.");
            }

            var deleted = await _faculteRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Faculte/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _faculteRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Faculté non trouvée" });
                }

                // Récupérer la faculté mise à jour
                var faculteAvecRelations = await _faculteRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    faculte = faculteAvecRelations,
                    nouveauStatut = faculteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
