using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OptionController : ControllerBase
    {
        private readonly IOptionRepository _optionRepository;

        public OptionController(IOptionRepository optionRepository)
        {
            _optionRepository = optionRepository;
        }

        // GET: api/Option
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Option>>> GetOptions()
        {
            var options = await _optionRepository.GetAllAsync();
            return Ok(options);
        }

        // GET: api/Option/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Option>> GetOption(int id)
        {
            var option = await _optionRepository.GetByIdAsync(id);
            if (option == null)
            {
                return NotFound();
            }
            return Ok(option);
        }

        // GET: api/Option/Site/5
        [HttpGet("Site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Option>>> GetOptionsBySite(int idSite)
        {
            var options = await _optionRepository.GetAllAsync();
            var optionsBySite = options.Where(o => o.Departement.Faculte.IdSite == idSite).ToList();

            return Ok(optionsBySite);
        }

        // GET: api/Option/Universite/5
        [HttpGet("Universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Option>>> GetOptionsByUniversite(int idUniversite)
        {
            var options = await _optionRepository.GetByUniversiteAsync(idUniversite);

            return Ok(options);
        }

        // GET: api/Option/Departement/5
        [HttpGet("Departement/{idDepartement}")]
        public async Task<ActionResult<IEnumerable<Option>>> GetOptionsByDepartement(int idDepartement)
        {
            var options = await _optionRepository.GetByDepartementAsync(idDepartement);
            return Ok(options);
        }

        // GET: api/Option/nom/Physique
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Option>> GetOptionByNom(string nom)
        {
            var option = await _optionRepository.GetByNomAsync(nom);
            if (option == null)
            {
                return NotFound();
            }
            return Ok(option);
        }

        // GET: api/Option/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Option>>> GetOptionsByStatut(bool statut)
        //{
        //    var options = await _optionRepository.GetByStatutAsync(statut);
        //    return Ok(options);
        //}

        // GET: api/Option/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> OptionExists(int id)
        {
            var exists = await _optionRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Option
        [HttpPost]
        public async Task<ActionResult<Option>> CreateOption(Option option)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdOption = await _optionRepository.CreateAsync(option);
            return CreatedAtAction(nameof(GetOption), new { id = createdOption.IdOption }, createdOption);
        }

        // POST: api/Option/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<object>> CreateOptionsBulk([FromBody] List<Option> options)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (options == null || !options.Any())
            {
                return BadRequest("La liste des options ne peut pas être vide.");
            }

            if (options.Count > 100) // Limite de sécurité
            {
                return BadRequest("Vous ne pouvez pas insérer plus de 100 options en une seule fois.");
            }

            var results = new List<object>();
            var errors = new List<string>();
            var successCount = 0;
            var errorCount = 0;

            foreach (var option in options)
            {
                try
                {
                    var createdOption = await _optionRepository.CreateAsync(option);
                    results.Add(new
                    {
                        success = true,
                        option = createdOption,
                        message = $"Option '{option.NomOption}' créée avec succès"
                    });
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Erreur lors de la création de l'option '{option.NomOption}': {ex.Message}");
                    errorCount++;
                }
            }

            return Ok(new
            {
                total = options.Count,
                successCount = successCount,
                errorCount = errorCount,
                results = results,
                errors = errors,
                message = $"Traitement terminé: {successCount} succès, {errorCount} erreurs sur {options.Count} options"
            });
        }

        // PUT: api/Option/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOption(int id, Option option)
        {
            if (id != option.IdOption)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedOption = await _optionRepository.UpdateAsync(option);
            if (updatedOption == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Option/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOption(int id)
        {
            var success = await _optionRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Option/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _optionRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Option non trouvée" });
                }

                // Récupérer l'option mise à jour
                var optionAvecRelations = await _optionRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    option = optionAvecRelations,
                    nouveauStatut = optionAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
