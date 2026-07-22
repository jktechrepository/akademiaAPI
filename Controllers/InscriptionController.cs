using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace akademiaAPI.Controllers
{
    // 🔐 PHASE 1 JWT: Controller protégé - Authentification requise
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InscriptionController : ControllerBase
    {
        private readonly IInscriptionRepository _inscriptionRepository;
        private readonly ExcelInscriptionService _excelInscriptionService;
        private readonly ILogger<InscriptionController> _logger;

        public InscriptionController(
            IInscriptionRepository inscriptionRepository,
            ExcelInscriptionService excelInscriptionService,
            ILogger<InscriptionController> logger)
        {
            _inscriptionRepository = inscriptionRepository;
            _excelInscriptionService = excelInscriptionService;
            _logger = logger;
        }

        // GET: api/Inscription
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptions()
        {
            var inscriptions = await _inscriptionRepository.GetAllAsync();
            return Ok(inscriptions);
        }

        // GET: api/Inscription
        [HttpGet("site/id")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsBySite(int id)
        {
            var inscriptions = await _inscriptionRepository.GetBySiteAsync(id);
            return Ok(inscriptions);
        }

        // GET: api/Inscription
        [HttpGet("universite/id")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsByUniversite(int id)
        {
            var inscriptions = await _inscriptionRepository.GetByUniversiteAsync(id);
            return Ok(inscriptions);
        }

        // GET: api/Inscription/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Inscription>> GetInscription(int id)
        {
            var inscription = await _inscriptionRepository.GetByIdAsync(id);
            if (inscription == null)
            {
                return NotFound();
            }
            return Ok(inscription);
        }

        // GET: api/Inscription/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsByEtudiant(int idEtudiant)
        {
            var inscriptions = await _inscriptionRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(inscriptions);
        }

        // GET: api/Inscription/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsByPromotion(int idPromotion)
        {
            var inscriptions = await _inscriptionRepository.GetByPromotionAsync(idPromotion);
            return Ok(inscriptions);
        }

        // GET: api/Inscription/annee/2024
        [HttpGet("annee/{AnneeAccademique}")]
        //public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsByAnnee(int AnneeAccademique)
        //{
        //    var inscriptions = await _inscriptionRepository.GetByAnneeAsync(AnneeAccademique);
        //    return Ok(inscriptions);
        //}

        // GET: api/Inscription/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Inscription>>> GetInscriptionsByStatut(bool statut)
        //{
        //    var inscriptions = await _inscriptionRepository.GetByStatutAsync(statut);
        //    return Ok(inscriptions);
        //}

        // GET: api/Inscription/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> InscriptionExists(int id)
        {
            var exists = await _inscriptionRepository.ExistsAsync(id);
            return Ok(exists);
        }

            // POST: api/Inscription/nomSite
            [HttpPost("{nomSite}")]
            public async Task<ActionResult<InscriptionResult>> CreateInscription(string nomSite,  CreateInscriptionDto inscriptionDto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // ✨ NOUVEAU : Générer le matricule SEULEMENT si l'utilisateur ne l'a pas fourni
                if (string.IsNullOrWhiteSpace(inscriptionDto.MatriculeEtudiant))
                {
                    inscriptionDto.MatriculeEtudiant = _inscriptionRepository.GenerateMatriculeEtudiant(nomSite, inscriptionDto);
                }
                // Sinon, utiliser le matricule fourni par l'utilisateur (établissements existants)


                var result = await _inscriptionRepository.CreateInscriptionAsync(inscriptionDto);

                if (result.Success)
                {
                    return CreatedAtAction(nameof(GetInscription), new { id = result.IdInscription }, result);
                }
                else
                {
                    return BadRequest(new { error = result.Message });
                }
            }

            // POST: api/Inscription
            [HttpPost()]
            public async Task<ActionResult<InscriptionResult>> Create(string nomSite, CreateInscriptionDto inscriptionDto)
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // ✨ NOUVEAU : Générer le matricule SEULEMENT si l'utilisateur ne l'a pas fourni
                if (string.IsNullOrWhiteSpace(inscriptionDto.MatriculeEtudiant))
                {
                    inscriptionDto.MatriculeEtudiant = _inscriptionRepository.GenerateMatriculeEtudiant(nomSite, inscriptionDto);
                }
                // Sinon, utiliser le matricule fourni par l'utilisateur (établissements existants)


                var result = await _inscriptionRepository.CreateInscriptionAsync(inscriptionDto);

                if (result.Success)
                {
                    return CreatedAtAction(nameof(GetInscription), new { id = result.IdInscription }, result);
                }
                else
                {
                return BadRequest(new { error = result.Message });
            }
        }

        // GET: api/Inscription/template-excel
        /// <summary>
        /// Télécharge un template Excel pour faciliter la saisie des inscriptions
        /// </summary>
        [HttpGet("template-excel")]
        [Authorize(Roles = "Admin,Super-Admin,Directeur")]
        public IActionResult DownloadTemplate()
        {
            try
            {
                var templateBytes = _excelInscriptionService.GenerateTemplate();
                var fileName = $"Template_Inscriptions_{DateTime.Now:yyyyMMdd}.xlsx";

                return File(templateBytes, 
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                    fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la génération du template Excel");
                return StatusCode(500, new { message = "Erreur lors de la génération du template", error = ex.Message });
            }
        }

        // POST: api/Inscription/bulk-excel
        /// <summary>
        /// Importe des inscriptions en masse depuis un fichier Excel
        /// </summary>
        [HttpPost("bulk-excel")]
        [Authorize(Roles = "Admin,Super-Admin,Directeur")]
        public async Task<ActionResult<BulkInscriptionResult>> BulkInsertFromExcel(
            [FromQuery] int idSite,
            [FromQuery] int idPromotion,
            [FromQuery] int idAnneeAccademique,
            [FromQuery] string? typeInscription = "Inscription",
            IFormFile? file = null)
        {
            try
            {
                // Vérifier que le fichier est fourni
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new BulkInscriptionResult
                    {
                        Success = false,
                        Message = "Aucun fichier fourni. Veuillez sélectionner un fichier Excel.",
                        DateTraitement = DateTime.UtcNow
                    });
                }

                // Vérifier que le fichier est bien un fichier Excel
                var extension = Path.GetExtension(file.FileName)?.ToLower();
                if (extension != ".xlsx")
                {
                    return BadRequest(new BulkInscriptionResult
                    {
                        Success = false,
                        Message = "Le fichier doit être au format .xlsx (Excel 2007+).",
                        DateTraitement = DateTime.UtcNow
                    });
                }

                // Récupérer l'ID de l'université depuis le token JWT pour validation
                var idUniversiteClaim = User.FindFirst("IdUniversite")?.Value;
                if (string.IsNullOrEmpty(idUniversiteClaim) || !int.TryParse(idUniversiteClaim, out var idUniversite))
                {
                    return Unauthorized(new BulkInscriptionResult
                    {
                        Success = false,
                        Message = "Impossible de déterminer l'université de l'utilisateur.",
                        DateTraitement = DateTime.UtcNow
                    });
                }

                _logger.LogInformation("📤 Import Excel demandé : Site={IdSite}, Promotion={IdPromotion}, Année={IdAnnee}, Type={Type}, Fichier={FileName}",
                    idSite, idPromotion, idAnneeAccademique, typeInscription, file.FileName);

                // Traiter le fichier Excel
                using var stream = file.OpenReadStream();
                var result = await _excelInscriptionService.ProcessExcelFileAsync(
                    stream,
                    file.FileName,
                    idSite,
                    idPromotion,
                    idAnneeAccademique,
                    typeInscription ?? "Inscription");

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de l'import Excel");
                return StatusCode(500, new BulkInscriptionResult
                {
                    Success = false,
                    Message = $"Erreur lors du traitement : {ex.Message}",
                    DateTraitement = DateTime.UtcNow
                });
            }
        }


        // PUT: api/Inscription/5
        [HttpPut("{id}")]
            public async Task<IActionResult> UpdateInscription(int id, Inscription inscription)
        {
            if (id != inscription.IdInscription)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedInscription = await _inscriptionRepository.UpdateAsync(inscription);
            if (updatedInscription == null)
            {
                return NotFound();
            }

            return NoContent();
        }

            // DELETE: api/Inscription/5
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteInscription(int id)
            {
                var success = await _inscriptionRepository.DeleteAsync(id);
                if (!success)
                {
                    return NotFound();
                }

                return NoContent();
            }

        // PUT: api/Inscription/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _inscriptionRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Inscription non trouvée" });
                }

                // Récupérer l'inscription mise à jour
                var inscriptionAvecRelations = await _inscriptionRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    inscription = inscriptionAvecRelations,
                    nouveauStatut = inscriptionAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
     }
}
