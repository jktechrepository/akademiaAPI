using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromotionController : ControllerBase
    {
        private readonly IPromotionRepository _promotionRepository;

        public PromotionController(IPromotionRepository promotionRepository)
        {
            _promotionRepository = promotionRepository;
        }

        // GET: api/Promotion
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotions()
        {
            var promotions = await _promotionRepository.GetAllAsync();
            return Ok(promotions);
        }

        // GET: api/Promotion/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Promotion>> GetPromotion(int id)
        {
            var promotion = await _promotionRepository.GetByIdAsync(id);
            if (promotion == null)
            {
                return NotFound();
            }
            return Ok(promotion);
        }

        // GET: api/Promotion/nom/{nom}
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Promotion>> GetPromotionByNom(string nom)
        {
            var promotion = await _promotionRepository.GetByNomAsync(nom);
            if (promotion == null)
            {
                return NotFound();
            }
            return Ok(promotion);
        }

        // GET: api/Promotion/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsBySite(int idSite)
        {
            var promotions = await _promotionRepository.GetBySiteAsync(idSite);
            return Ok(promotions);
        }

        // GET: api/Promotion/universite/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsByUniversite(int idUniversite)
        {
            var promotions = await _promotionRepository.GetByUniversiteAsync(idUniversite);
            return Ok(promotions);
        }

        

        // GET: api/Promotion/Departement/5
        [HttpGet("Departement/{idDepartement}")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsByDepartement(int idDepartement)
        {
            var promotions = await _promotionRepository.GetByDepartementAsync(idDepartement);
            return Ok(promotions);
        }

        // GET: api/Promotion/option/5
        [HttpGet("option/{idOption}")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsByOption(int idOption)
        {
            var promotions = await _promotionRepository.GetByOptionAsync(idOption);
            return Ok(promotions);
        }

        // GET: api/Promotion/sans-Departement
        [HttpGet("sans-Departement")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsWithoutDepartement()
        {
            var promotions = await _promotionRepository.GetWithoutDepartementAsync();
            return Ok(promotions);
        }

        // GET: api/Promotion/sans-option
        [HttpGet("sans-option")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsWithoutOption()
        {
            var promotions = await _promotionRepository.GetWithoutOptionAsync();
            return Ok(promotions);
        }

        // GET: api/Promotion/statut/{statut}
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Promotion>>> GetPromotionsByStatut(bool statut)
        //{
        //    var promotions = await _promotionRepository.GetByStatutAsync(statut);
        //    return Ok(promotions);
        //}

        // GET: api/Promotion/5/Etudiants
        [HttpGet("{id}/Etudiants")]
        public async Task<ActionResult<IEnumerable<Etudiant>>> GetPromotionEtudiants(int id)
        {
            var Etudiants = await _promotionRepository.GetEtudiantsAsync(id);
            return Ok(Etudiants);
        }

        // GET: api/Promotion/5/cours
        [HttpGet("{id}/cours")]
        public async Task<ActionResult<IEnumerable<Cours>>> GetPromotionCours(int id)
        {
            var cours = await _promotionRepository.GetCoursAsync(id);
            return Ok(cours);
        }

        // GET: api/Promotion/5/inscriptions
        [HttpGet("{id}/inscriptions")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetPromotionInscriptions(int id)
        {
            var inscriptions = await _promotionRepository.GetInscriptionsAsync(id);
            return Ok(inscriptions);
        }

        //// GET: api/Promotion/5/frais
        //[HttpGet("{id}/frais")]
        //public async Task<ActionResult<IEnumerable<Frais>>> GetPromotionFrais(int id)
        //{
        //    var frais = await _promotionRepository.GetFraisAsync(id);
        //    return Ok(frais);
        //}


        // GET: api/Promotion/5/evaluations
        [HttpGet("{id}/evaluations")]
        public async Task<ActionResult<IEnumerable<Evaluation>>> GetPromotionEvaluations(int id)
        {
            var evaluations = await _promotionRepository.GetEvaluationsAsync(id);
            return Ok(evaluations);
        }

        // POST: api/Promotion
        [HttpPost]
        public async Task<ActionResult<Promotion>> CreatePromotion(Promotion promotion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdPromotion = await _promotionRepository.CreateAsync(promotion);
            return CreatedAtAction(nameof(GetPromotion), new { id = createdPromotion.IdPromotion }, createdPromotion);
        }

        // POST: api/Promotion/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<object>> CreatePromotionsBulk([FromBody] List<Promotion> promotions)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (promotions == null || !promotions.Any())
            {
                return BadRequest("La liste des promotions ne peut pas être vide.");
            }

            if (promotions.Count > 100) // Limite de sécurité
            {
                return BadRequest("Vous ne pouvez pas insérer plus de 100 promotions en une seule fois.");
            }

            var results = new List<object>();
            var errors = new List<string>();
            var successCount = 0;
            var errorCount = 0;

            foreach (var promotion in promotions)
            {
                try
                {
                    var createdPromotion = await _promotionRepository.CreateAsync(promotion);
                    results.Add(new
                    {
                        success = true,
                        promotion = createdPromotion,
                        message = $"Promotion '{promotion.NomPromotion}' créée avec succès"
                    });
                    successCount++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Erreur lors de la création de la promotion '{promotion.NomPromotion}': {ex.Message}");
                    errorCount++;
                }
            }

            return Ok(new
            {
                total = promotions.Count,
                successCount = successCount,
                errorCount = errorCount,
                results = results,
                errors = errors,
                message = $"Traitement terminé: {successCount} succès, {errorCount} erreurs sur {promotions.Count} promotions"
            });
        }

        // PUT: api/Promotion/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePromotion(int id, Promotion promotion)
        {
            if (id != promotion.IdPromotion)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedPromotion = await _promotionRepository.UpdateAsync(promotion);
            if (updatedPromotion == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Promotion/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var exists = await _promotionRepository.ExistsAsync(id);
            if (!exists)
            {
                return NotFound();
            }

            await _promotionRepository.DeleteAsync(id);
            return NoContent();
        }

        // PUT: api/Promotion/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _promotionRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Promotion non trouvée" });
                }

                // Récupérer la promotion mise à jour
                var promotionAvecRelations = await _promotionRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    promotion = promotionAvecRelations,
                    nouveauStatut = promotionAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
