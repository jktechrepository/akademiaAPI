using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaiementController : ControllerBase
    {
        private readonly IPaiementRepository _paiementRepository;
        private readonly ExcelPaiementService _excelPaiementService;
        private readonly NotificationOrchestratorService? _notificationOrchestrator;
        private readonly ILogger<PaiementController> _logger;

        public PaiementController(
            IPaiementRepository paiementRepository,
            ExcelPaiementService excelPaiementService,
            NotificationOrchestratorService? notificationOrchestrator = null,
            ILogger<PaiementController> logger = null!)
        {
            _paiementRepository = paiementRepository;
            _excelPaiementService = excelPaiementService;
            _notificationOrchestrator = notificationOrchestrator;
            _logger = logger;
        }

        // GET: api/Paiement
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiements()
        {
            var paiements = await _paiementRepository.GetAllAsync();
            return Ok(paiements);
        }

        // GET: api/Paiement/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Paiement>> GetPaiement(int id)
        {
            var paiement = await _paiementRepository.GetByIdAsync(id);
            if (paiement == null)
            {
                return NotFound();
            }
            return Ok(paiement);
        }

        // GET: api/Paiement/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByEtudiant(int idEtudiant)
        {
            var paiements = await _paiementRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(paiements);
        }

        // GET: api/Paiement/frais/5
        [HttpGet("frais/{idFrais}")]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByFrais(int idFrais)
        {
            var paiements = await _paiementRepository.GetByFraisAsync(idFrais);
            return Ok(paiements);
        }

        // GET: api/Paiement/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsBySite(int idSite)
        {
            var paiements = await _paiementRepository.GetBySiteAsync(idSite);
            return Ok(paiements);
        }

        // GET: api/Paiement/site/5
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByUniversite(int idUniversite)
        {
            var paiements = await _paiementRepository.GetByUniversiteAsync(idUniversite);
            return Ok(paiements);
        }

        // GET: api/Paiement/mode/Carte
        [HttpGet("mode/{modePaiement}")]
        //public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByMode(string modePaiement)
        //{
        //    var paiements = await _paiementRepository.GetByModeAsync(modePaiement);
        //    return Ok(paiements);
        //}

        // GET: api/Paiement/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByStatut(bool statut)
        //{
        //    var paiements = await _paiementRepository.GetByStatutAsync(statut);
        //    return Ok(paiements);
        //}

        // GET: api/Paiement/date/2024-01-15
        [HttpGet("date/{date}")]
        //public async Task<ActionResult<IEnumerable<Paiement>>> GetPaiementsByDate(DateTime date)
        //{
        //    var paiements = await _paiementRepository.GetByDateAsync(date);
        //    return Ok(paiements);
        //}

        // GET: api/Paiement/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> PaiementExists(int id)
        {
            var exists = await _paiementRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Paiement
        [HttpPost]
        public async Task<ActionResult<Paiement>> CreatePaiement(Paiement paiement)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdPaiement = await _paiementRepository.CreateAsync(paiement);
            
            // 🔔 NOTIFICATION AUTOMATIQUE: Notifier l'étudiant du nouveau paiement
            if (_notificationOrchestrator != null && createdPaiement.IdEtudiant.HasValue)
            {
                try
                {
                    // Récupérer l'ID de l'utilisateur connecté (si disponible)
                    int? idExpediteur = null;
                    if (User.Identity?.IsAuthenticated == true)
                    {
                        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                        if (int.TryParse(userIdClaim, out var userId))
                        {
                            idExpediteur = userId;
                        }
                    }

                    // Envoyer la notification en arrière-plan (ne pas bloquer la réponse)
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _notificationOrchestrator.NotifyPaiementFraisAsync(createdPaiement.IdPaiement, idExpediteur);
                            _logger?.LogInformation("Notification de paiement envoyée pour le paiement {PaiementId}", createdPaiement.IdPaiement);
                        }
                        catch (Exception ex)
                        {
                            _logger?.LogError(ex, "Erreur lors de l'envoi de la notification de paiement {PaiementId}", createdPaiement.IdPaiement);
                        }
                    });
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Erreur lors de la préparation de la notification de paiement");
                    // Ne pas faire échouer la création de paiement si la notification échoue
                }
            }
            
            return CreatedAtAction(nameof(GetPaiement), new { id = createdPaiement.IdPaiement }, createdPaiement);
        }

        // GET: api/Paiement/template-excel
        /// <summary>
        /// Télécharge un template Excel pour faciliter la saisie des paiements
        /// </summary>
        [HttpGet("template-excel")]
        [Authorize(Roles = "Admin,Super-Admin,Directeur")]
        public IActionResult DownloadTemplate()
        {
            try
            {
                var templateBytes = _excelPaiementService.GenerateTemplate();
                var fileName = $"Template_Paiements_{DateTime.Now:yyyyMMdd}.xlsx";

                return File(templateBytes, 
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                    fileName);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "❌ Erreur lors de la génération du template Excel");
                return StatusCode(500, new { message = "Erreur lors de la génération du template", error = ex.Message });
            }
        }

        // POST: api/Paiement/bulk-excel
        /// <summary>
        /// Importe des paiements en masse depuis un fichier Excel avec recherche intelligente
        /// </summary>
        [HttpPost("bulk-excel")]
        [Authorize(Roles = "Admin,Super-Admin,Directeur")]
        public async Task<ActionResult<BulkPaiementResult>> BulkInsertFromExcel(IFormFile? file = null)
        {
            try
            {
                // Vérifier que le fichier est fourni
                if (file == null || file.Length == 0)
                {
                    return BadRequest(new BulkPaiementResult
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
                    return BadRequest(new BulkPaiementResult
                    {
                        Success = false,
                        Message = "Le fichier doit être au format .xlsx (Excel 2007+).",
                        DateTraitement = DateTime.UtcNow
                    });
                }

                // Récupérer l'ID de l'université et de l'utilisateur depuis le token JWT
                var idUniversiteClaim = User.FindFirst("IdUniversite")?.Value;
                var idUtilisateurClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (string.IsNullOrEmpty(idUniversiteClaim) || !int.TryParse(idUniversiteClaim, out var idUniversite))
                {
                    return Unauthorized(new BulkPaiementResult
                    {
                        Success = false,
                        Message = "Impossible de déterminer l'université de l'utilisateur.",
                        DateTraitement = DateTime.UtcNow
                    });
                }

                if (string.IsNullOrEmpty(idUtilisateurClaim) || !int.TryParse(idUtilisateurClaim, out var idUtilisateur))
                {
                    return Unauthorized(new BulkPaiementResult
                    {
                        Success = false,
                        Message = "Impossible de déterminer l'utilisateur.",
                        DateTraitement = DateTime.UtcNow
                    });
                }

                _logger?.LogInformation("📤 Import Excel paiements demandé : Université={IdUniversite}, Utilisateur={IdUtilisateur}, Fichier={FileName}",
                    idUniversite, idUtilisateur, file.FileName);

                // Traiter le fichier Excel
                using var stream = file.OpenReadStream();
                var result = await _excelPaiementService.ProcessExcelFileAsync(
                    stream,
                    file.FileName,
                    idUniversite,
                    idUtilisateur);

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
                _logger?.LogError(ex, "❌ Erreur lors de l'import Excel");
                return StatusCode(500, new BulkPaiementResult
                {
                    Success = false,
                    Message = $"Erreur lors du traitement : {ex.Message}",
                    DateTraitement = DateTime.UtcNow
                });
            }
        }

        // PUT: api/Paiement/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaiement(int id, Paiement paiement)
        {
            if (id != paiement.IdPaiement)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedPaiement = await _paiementRepository.UpdateAsync(paiement);
            if (updatedPaiement == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Paiement/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaiement(int id)
        {
            var success = await _paiementRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Paiement/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _paiementRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Paiement non trouvé" });
                }

                // Récupérer le paiement mis à jour
                var paiementAvecRelations = await _paiementRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    paiement = paiementAvecRelations,
                    nouveauStatut = paiementAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }

        /// <summary>
        /// Confirme un paiement et envoie une notification automatique à l'étudiant
        /// </summary>
        /// <param name="id">ID du paiement</param>
        /// <returns>Paiement confirmé avec détails de notification</returns>
        [HttpPut("confirmer/{id}")]
        public async Task<ActionResult<object>> ConfirmerPaiement(int id)
        {
            try
            {
                // Récupérer le paiement avec les relations (Etudiant, Frais, etc.)
                var paiement = await _paiementRepository.GetByIdAsync(id);
                
                if (paiement == null)
                {
                    return NotFound(new { message = "Paiement non trouvé" });
                }

                // Vérifier si le paiement est déjà confirmé
                if (paiement.StatutPaiement == "Confirmé")
                {
                    return BadRequest(new { message = "Ce paiement est déjà confirmé" });
                }

                // Mettre à jour le statut du paiement
                paiement.StatutPaiement = "Confirmé";
                paiement.DatePaiement = DateTime.Now;
                
                var updatedPaiement = await _paiementRepository.UpdateAsync(paiement);
                
                if (updatedPaiement == null)
                {
                    return StatusCode(500, new { message = "Erreur lors de la mise à jour du paiement" });
                }

                // 💰 NOTIFICATION AUTOMATIQUE: Notifier l'étudiant de la confirmation
                bool notificationEnvoyee = false;
                string messageNotification = "";

                if (_notificationOrchestrator != null && paiement.IdEtudiant.HasValue)
                {
                    try
                {
                        // Récupérer l'ID de l'utilisateur connecté (si disponible)
                        int? idExpediteur = null;
                        if (User.Identity?.IsAuthenticated == true)
                        {
                            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                            if (int.TryParse(userIdClaim, out var userId))
                            {
                                idExpediteur = userId;
                            }
                        }

                        // Envoyer la notification en arrière-plan (ne pas bloquer la réponse)
                        _ = Task.Run(async () =>
                            {
                            try
                            {
                                notificationEnvoyee = await _notificationOrchestrator.NotifyPaiementFraisAsync(paiement.IdPaiement, idExpediteur);
                        messageNotification = notificationEnvoyee 
                            ? "Notification envoyée avec succès" 
                                    : "Erreur lors de l'envoi de la notification";
                                _logger?.LogInformation("Notification de confirmation de paiement envoyée pour le paiement {PaiementId}", paiement.IdPaiement);
                            }
                            catch (Exception ex)
                            {
                                _logger?.LogError(ex, "Erreur lors de l'envoi de la notification de confirmation de paiement {PaiementId}", paiement.IdPaiement);
                                messageNotification = "Erreur lors de l'envoi de la notification";
                            }
                        });
                        
                        // Attendre un peu pour avoir le résultat (optionnel)
                        await Task.Delay(100);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erreur lors de la préparation de la notification de paiement");
                        messageNotification = "Erreur lors de la préparation de la notification";
                    }
                }
                else
                {
                    messageNotification = paiement.IdEtudiant.HasValue 
                        ? "Service de notification non disponible" 
                        : "Aucun destinataire (IdEtudiant manquant)";
                    _logger.LogWarning($"Paiement {id} confirmé mais notification non envoyée: {messageNotification}");
                }

                // Récupérer le paiement avec toutes les relations mises à jour
                var paiementFinal = await _paiementRepository.GetByIdAsync(id);

                return Ok(new
                {
                    message = "Paiement confirmé avec succès",
                    paiement = paiementFinal,
                    notification = new
                    {
                        envoyee = notificationEnvoyee,
                        message = messageNotification,
                        destinataireId = paiement.IdEtudiant ?? paiement.IdUtilisateur
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la confirmation du paiement {id}");
                return StatusCode(500, new { message = "Erreur lors de la confirmation du paiement", error = ex.Message });
            }
        }
    }
}
