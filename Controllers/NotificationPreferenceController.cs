using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationPreferenceController : ControllerBase
    {
        private readonly INotificationPreferenceRepository _preferenceRepository;
        private readonly ILogger<NotificationPreferenceController> _logger;

        public NotificationPreferenceController(
            INotificationPreferenceRepository preferenceRepository,
            ILogger<NotificationPreferenceController> logger)
        {
            _preferenceRepository = preferenceRepository;
            _logger = logger;
        }

        /// <summary>
        /// Récupère toutes les préférences de notification de l'utilisateur connecté
        /// </summary>
        [HttpGet("mes-preferences")]
        public async Task<ActionResult<IEnumerable<NotificationPreference>>> GetMesPreferences()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var preferences = await _preferenceRepository.GetByUtilisateurAsync(userId.Value);
            return Ok(preferences);
        }

        /// <summary>
        /// Récupère les préférences d'un utilisateur spécifique (Admin/Super-Admin uniquement)
        /// </summary>
        [HttpGet("utilisateur/{idUtilisateur}")]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<ActionResult<IEnumerable<NotificationPreference>>> GetPreferencesByUtilisateur(int idUtilisateur)
        {
            var preferences = await _preferenceRepository.GetByUtilisateurAsync(idUtilisateur);
            return Ok(preferences);
        }

        /// <summary>
        /// Récupère une préférence spécifique pour un type de notification
        /// </summary>
        [HttpGet("type/{typeNotification}")]
        public async Task<ActionResult<NotificationPreference>> GetPreferenceByType(string typeNotification)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var preference = await _preferenceRepository.GetByUtilisateurAndTypeAsync(userId.Value, typeNotification);
            
            if (preference == null)
            {
                // Retourner les préférences par défaut
                preference = _preferenceRepository.GetDefaultPreference(userId.Value, typeNotification);
            }

            return Ok(preference);
        }

        /// <summary>
        /// Crée ou met à jour une préférence de notification
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<NotificationPreference>> CreateOrUpdatePreference(NotificationPreference preference)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            // S'assurer que l'utilisateur ne peut modifier que ses propres préférences
            // (sauf Admin/Super-Admin)
            var isAdmin = User.IsInRole("Admin") || User.IsInRole("Super-Admin");
            if (!isAdmin && preference.IdUtilisateur != userId.Value)
            {
                return Forbid("Vous ne pouvez modifier que vos propres préférences");
            }

            var result = await _preferenceRepository.CreateOrUpdateAsync(preference);
            return Ok(result);
        }

        /// <summary>
        /// Supprime une préférence de notification
        /// </summary>
        [HttpDelete("{idPreference}")]
        public async Task<IActionResult> DeletePreference(int idPreference)
        {
            var success = await _preferenceRepository.DeleteAsync(idPreference);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        /// <summary>
        /// Récupère l'ID de l'utilisateur actuel depuis le token JWT
        /// </summary>
        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
            {
                return null;
            }
            return userId;
        }
    }
}

