using akademiaAPI.Models;
using akademiaAPI.Services;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeanceController : ControllerBase
    {
        private readonly ISeanceRepository _seanceRepository;
        private readonly NotificationOrchestratorService? _notificationOrchestrator;
        private readonly ILogger<SeanceController>? _logger;

        public SeanceController(
            ISeanceRepository seanceRepository,
            NotificationOrchestratorService? notificationOrchestrator = null,
            ILogger<SeanceController>? logger = null)
        {
            _seanceRepository = seanceRepository;
            _notificationOrchestrator = notificationOrchestrator;
            _logger = logger;
        }

        // GET: api/Seance
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Seance>>> GetSeances()
        {
            var seances = await _seanceRepository.GetAllAsync();
            return Ok(seances);
        }

        // GET: api/Seance/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Seance>> GetSeance(int id)
        {
            var seance = await _seanceRepository.GetByIdAsync(id);
            if (seance == null)
            {
                return NotFound($"Séance avec l'ID {id} non trouvée.");
            }
            return Ok(seance);
        }

        // POST: api/Seance
        [HttpPost]
        public async Task<ActionResult<Seance>> CreateSeance(Seance seance)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Vérifier que la date de séance est dans le futur (comparaison de dates seulement)
            if (seance.DateSeance.HasValue && seance.DateSeance.Value.Date < DateTime.Now.Date)
            {
                return BadRequest("La date de la séance ne peut pas être dans le passé.");
            }

            // Vérifier que l'heure de fin est après l'heure de début
            if (seance.HeureFin <= seance.HeureDebut)
            {
                return BadRequest("L'heure de fin doit être après l'heure de début.");
            }

            var createdSeance = await _seanceRepository.CreateAsync(seance);
            
            // 🔔 NOTIFICATION AUTOMATIQUE: Notifier les étudiants de la séance
            if (_notificationOrchestrator != null)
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
                            await _notificationOrchestrator.NotifySeanceLanceeAsync(createdSeance.IdSeance, idExpediteur);
                            _logger?.LogInformation("Notification de séance envoyée pour la séance {SeanceId}", createdSeance.IdSeance);
                        }
                        catch (Exception ex)
                        {
                            _logger?.LogError(ex, "Erreur lors de l'envoi de la notification de séance {SeanceId}", createdSeance.IdSeance);
                        }
                    });
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Erreur lors de la préparation de la notification de séance");
                    // Ne pas faire échouer la création de séance si la notification échoue
                }
            }
            
            return CreatedAtAction(nameof(GetSeance), new { id = createdSeance.IdSeance }, createdSeance);
        }

        // PUT: api/Seance/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSeance(int id, Seance seance)
        {
            if (id != seance.IdSeance)
            {
                return BadRequest("L'ID dans l'URL ne correspond pas à l'ID de la séance.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Vérifier si la séance existe
            if (!await _seanceRepository.ExistsAsync(id))
            {
                return NotFound($"Séance avec l'ID {id} non trouvée.");
            }

            // Vérifier que la date de séance est dans le futur (comparaison de dates seulement)
            if (seance.DateSeance.HasValue && seance.DateSeance.Value.Date < DateTime.Now.Date)
            {
                return BadRequest("La date de la séance ne peut pas être dans le passé.");
            }

            // Vérifier que l'heure de fin est après l'heure de début
            if (seance.HeureFin <= seance.HeureDebut)
            {
                return BadRequest("L'heure de fin doit être après l'heure de début.");
            }

            var updatedSeance = await _seanceRepository.UpdateAsync(id, seance);
            if (updatedSeance == null)
            {
                return NotFound($"Séance avec l'ID {id} non trouvée.");
            }

            return Ok(updatedSeance);
        }

        // DELETE: api/Seance/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSeance(int id)
        {
            var seance = await _seanceRepository.GetByIdAsync(id);
            if (seance == null)
            {
                return NotFound($"Séance avec l'ID {id} non trouvée.");
            }

            var deleted = await _seanceRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Séance avec l'ID {id} non trouvée.");
            }

            return NoContent();
        }

        // GET: api/Seance/cours/{coursId}
        [HttpGet("cours/{coursId}")]
        public async Task<ActionResult<IEnumerable<Seance>>> GetSeancesByCours(int coursId)
        {
            var seances = await _seanceRepository.GetByCoursIdAsync(coursId);
            return Ok(seances);
        }

        // GET: api/Seance/date/{date}
        [HttpGet("date/{date}")]
        public async Task<ActionResult<IEnumerable<Seance>>> GetSeancesByDate(DateTime date)
        {
            var seances = await _seanceRepository.GetByDateAsync(date);
            return Ok(seances);
        }

        // GET: api/Seance/date-range/{dateDebut}/{dateFin}
        [HttpGet("date-range/{dateDebut}/{dateFin}")]
        public async Task<ActionResult<IEnumerable<Seance>>> GetSeancesByDateRange(DateTime dateDebut, DateTime dateFin)
        {
            if (dateDebut > dateFin)
            {
                return BadRequest("La date de début doit être antérieure à la date de fin.");
            }

            var seances = await _seanceRepository.GetByDateRangeAsync(dateDebut, dateFin);
            return Ok(seances);
        }

        // GET: api/Seance/etudiant/{idEtudiant}
        [HttpGet("etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<Seance>>> GetSeancesByEtudiant(int idEtudiant)
        {
            var seances = await _seanceRepository.GetSeancesByEtudiantAsync(idEtudiant);
            return Ok(seances);
        }

        // PUT: api/Seance/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _seanceRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Séance non trouvée" });
                }

                // Récupérer la séance mise à jour
                var seanceAvecRelations = await _seanceRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    seance = seanceAvecRelations,
                    nouveauStatut = seanceAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
