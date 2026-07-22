using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FraisController : ControllerBase
    {
        private readonly IFraisRepository _fraisRepository;

        public FraisController(IFraisRepository fraisRepository)
        {
            _fraisRepository = fraisRepository;
        }

        // GET: api/Frais
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFrais()
        {
            var frais = await _fraisRepository.GetAllAsync();
            return Ok(frais);
        }

        // GET: api/Frais/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Frais>> GetFrais(int id)
        {
            var frais = await _fraisRepository.GetByIdAsync(id);
            if (frais == null)
            {
                return NotFound();
            }
            return Ok(frais);
        }

        // GET: api/Frais/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        //public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByEtudiant(int idEtudiant)
        //{
        //    var frais = await _fraisRepository.GetByEtudiantAsync(idEtudiant);
        //    return Ok(frais);
        //}

        // GET: api/Frais/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFraisBySite(int idSite)
        {
            var frais = await _fraisRepository.GetBySiteAsync(idSite);
            return Ok(frais);
        }

        // GET: api/Frais/universite/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByUniversite(int idUniversite)
        {
            var frais = await _fraisRepository.GetByUniversiteAsync(idUniversite);
            return Ok(frais);
        }


        // GET: api/Frais/Faculte/5
        [HttpGet("Faculte/{idFaculte}")]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByFaculte(int idFaculte)
        {
            var frais = await _fraisRepository.GetByFaculteAsync(idFaculte);
            return Ok(frais);
        }

        // GET: api/Frais/Departement/5
        [HttpGet("Departement/{idDepartement}")]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByDepartement(int idDepartement)
        {
            var frais = await _fraisRepository.GetByDepartementAsync(idDepartement);
            return Ok(frais);
        }

        // GET: api/Frais/Option/5
        [HttpGet("Option/{idOption}")]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByOption(int idOption)
        {
            var frais = await _fraisRepository.GetByOptionAsync(idOption);
            return Ok(frais);
        }

        // GET: api/Frais/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByPromotion(int idPromotion)
        {
            var frais = await _fraisRepository.GetByPromotionAsync(idPromotion);
            return Ok(frais);
        }

        // GET: api/Frais/annee/2024
        [HttpGet("annee/{AnneeAccademique}")]
        //public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByAnnee(int AnneeAccademique)
        //{
        //    var frais = await _fraisRepository.GetByAnneeAsync(AnneeAccademique);
        //    return Ok(frais);
        //}

        // GET: api/Frais/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Frais>>> GetFraisByStatut(bool statut)
        //{
        //    var frais = await _fraisRepository.GetByStatutAsync(statut);
        //    return Ok(frais);
        //}

        // GET: api/Frais/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> FraisExists(int id)
        {
            var exists = await _fraisRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Frais
        [HttpPost]
        public async Task<ActionResult<Frais>> CreateFrais(Frais frais)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdFrais = await _fraisRepository.CreateAsync(frais);
            return CreatedAtAction(nameof(GetFrais), new { id = createdFrais.IdFrais }, createdFrais);
        }

        // POST: api/Frais/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<object>> CreateFraisBulk([FromBody] List<Frais> fraisList)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (fraisList == null || !fraisList.Any())
            {
                return BadRequest("La liste des frais ne peut pas être vide.");
            }

            if (fraisList.Count > 100) // Limite de sécurité
            {
                return BadRequest("Vous ne pouvez pas insérer plus de 100 frais en une seule fois.");
            }

            var results = new List<object>();
            var errors = new List<string>();
            var successCount = 0;
            var errorCount = 0;

            foreach (var frais in fraisList)
            {
                try
                {
                    var createdFrais = await _fraisRepository.CreateAsync(frais);
                    results.Add(new
                    {
                        success = true,
                        frais = createdFrais,
                        message = $"Frais '{frais.LibelleFrais}' créé avec succès"
                    });
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Erreur lors de la création du frais '{frais.LibelleFrais}': {ex.Message}");
                    errorCount++;
                }
            }

            return Ok(new
            {
                total = fraisList.Count,
                successCount = successCount,
                errorCount = errorCount,
                results = results,
                errors = errors,
                message = $"Traitement terminé: {successCount} succès, {errorCount} erreurs sur {fraisList.Count} frais"
            });
        }

        // PUT: api/Frais/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFrais(int id, Frais frais)
        {
            if (id != frais.IdFrais)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedFrais = await _fraisRepository.UpdateAsync(frais);
            if (updatedFrais == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Frais/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFrais(int id)
        {
            var success = await _fraisRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Frais/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _fraisRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Frais non trouvé" });
                }

                // Récupérer les frais mis à jour
                var fraisAvecRelations = await _fraisRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    frais = fraisAvecRelations,
                    nouveauStatut = fraisAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
