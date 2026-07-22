using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationController(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        // GET: api/Notification
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotifications()
        {
            var notifications = await _notificationRepository.GetAllAsync();
            return Ok(notifications);
        }

        // GET: api/Notification/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Notification>> GetNotification(int id)
        {
            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification == null)
            {
                return NotFound();
            }
            return Ok(notification);
        }

        // GET: api/Notification/destinataire/5
        [HttpGet("destinataire/{idDestinataire}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByDestinataire(int idDestinataire)
        {
            var notifications = await _notificationRepository.GetByDestinataireAsync(idDestinataire);
            return Ok(notifications);
        }

        // GET: api/Notification/expediteur/5
        [HttpGet("expediteur/{idExpediteur}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByExpediteur(int idExpediteur)
        {
            var notifications = await _notificationRepository.GetByExpediteurAsync(idExpediteur);
            return Ok(notifications);
        }

        // GET: api/Notification/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsBySite(int idSite)
        {
            var notifications = await _notificationRepository.GetBySiteAsync(idSite);
            return Ok(notifications);
        }

        // GET: api/Notification/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByPromotion(int idPromotion)
        {
            var notifications = await _notificationRepository.GetByPromotionAsync(idPromotion);
            return Ok(notifications);
        }

        // GET: api/Notification/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByEtudiant(int idEtudiant)
        {
            var notifications = await _notificationRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(notifications);
        }

        // GET: api/Notification/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByCours(int idCours)
        {
            var notifications = await _notificationRepository.GetByCoursAsync(idCours);
            return Ok(notifications);
        }

        // GET: api/Notification/type/{typeNotification}
        [HttpGet("type/{typeNotification}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByType(string typeNotification)
        {
            var notifications = await _notificationRepository.GetByTypeAsync(typeNotification);
            return Ok(notifications);
        }

        // GET: api/Notification/destinataire/5/non-lues
        [HttpGet("destinataire/{idDestinataire}/non-lues")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsNonLues(int idDestinataire)
        {
            var notifications = await _notificationRepository.GetNonLuesAsync(idDestinataire);
            return Ok(notifications);
        }

        // GET: api/Notification/destinataire/5/lues
        [HttpGet("destinataire/{idDestinataire}/lues")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsLues(int idDestinataire)
        {
            var notifications = await _notificationRepository.GetLuesAsync(idDestinataire);
            return Ok(notifications);
        }

        // GET: api/Notification/date/{date}
        [HttpGet("date/{date}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByDate(DateTime date)
        {
            var notifications = await _notificationRepository.GetByDateCreationAsync(date);
            return Ok(notifications);
        }

        // GET: api/Notification/date-range
        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByDateRange(
            [FromQuery] DateTime dateDebut, 
            [FromQuery] DateTime dateFin)
        {
            var notifications = await _notificationRepository.GetByDateRangeAsync(dateDebut, dateFin);
            return Ok(notifications);
        }

        // GET: api/Notification/destinataire/5/nombre-non-lues
        [HttpGet("destinataire/{idDestinataire}/nombre-non-lues")]
        public async Task<ActionResult<int>> GetNombreNotificationsNonLues(int idDestinataire)
        {
            var nombre = await _notificationRepository.GetNombreNonLuesAsync(idDestinataire);
            return Ok(nombre);
        }

        // POST: api/Notification
        [HttpPost]
        public async Task<ActionResult<Notification>> CreateNotification(Notification notification)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdNotification = await _notificationRepository.CreateAsync(notification);
            return CreatedAtAction(nameof(GetNotification), new { id = createdNotification.IdNotification }, createdNotification);
        }

        // PUT: api/Notification/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNotification(int id, Notification notification)
        {
            if (id != notification.IdNotification)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedNotification = await _notificationRepository.UpdateAsync(notification);
            if (updatedNotification == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Notification/5/marquer-lue
        [HttpPut("{id}/marquer-lue")]
        public async Task<IActionResult> MarquerCommeLue(int id)
        {
            var success = await _notificationRepository.MarquerCommeLueAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Notification/5/marquer-non-lue
        [HttpPut("{id}/marquer-non-lue")]
        public async Task<IActionResult> MarquerCommeNonLue(int id)
        {
            var success = await _notificationRepository.MarquerCommeNonLueAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Notification/destinataire/5/marquer-toutes-lues
        [HttpPut("destinataire/{idDestinataire}/marquer-toutes-lues")]
        public async Task<IActionResult> MarquerToutesCommeLues(int idDestinataire)
        {
            var success = await _notificationRepository.MarquerToutesCommeLuesAsync(idDestinataire);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Notification/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var exists = await _notificationRepository.ExistsAsync(id);
            if (!exists)
            {
                return NotFound();
            }

            await _notificationRepository.DeleteAsync(id);
            return NoContent();
        }

        // PUT: api/Notification/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _notificationRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Notification non trouvée" });
                }

                // Récupérer la notification mise à jour
                var notificationAvecRelations = await _notificationRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    notification = notificationAvecRelations,
                    nouveauStatut = notificationAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
