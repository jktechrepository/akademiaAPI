using akademiaAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationPushController : ControllerBase
    {
        private readonly IFirebaseNotificationService _firebaseService;

        public NotificationPushController(IFirebaseNotificationService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        /// <summary>
        /// Envoie une notification push à un utilisateur spécifique
        /// </summary>
        [HttpPost("utilisateur/{idUtilisateur}")]
        public async Task<ActionResult> EnvoyerAUtilisateur(
            int idUtilisateur,
            [FromBody] NotificationPushRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
                idUtilisateur,
                request.Titre,
                request.Corps,
                request.Donnees
            );

            if (success)
            {
                return Ok(new { message = $"Notification envoyée à l'utilisateur {idUtilisateur}" });
            }
            else
            {
                return BadRequest(new { message = "Échec de l'envoi de la notification. Aucun device actif trouvé." });
            }
        }

        /// <summary>
        /// Envoie une notification push à tous les utilisateurs ayant un rôle spécifique
        /// </summary>
        [HttpPost("role/{idRole}")]
        public async Task<ActionResult> EnvoyerParRole(
            int idRole,
            [FromBody] NotificationPushRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreEnvoyes = await _firebaseService.EnvoyerNotificationParRoleAsync(
                idRole,
                request.Titre,
                request.Corps,
                request.Donnees
            );

            return Ok(new
            {
                message = $"Notification envoyée avec succès",
                nombreDestinataires = nombreEnvoyes
            });
        }

        /// <summary>
        /// Envoie une notification push à tous les utilisateurs d'une université
        /// </summary>
        [HttpPost("universite/{idUniversite}")]
        public async Task<ActionResult> EnvoyerParUniversite(
            int idUniversite,
            [FromBody] NotificationPushRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nombreEnvoyes = await _firebaseService.EnvoyerNotificationParUniversiteAsync(
                idUniversite,
                request.Titre,
                request.Corps,
                request.Donnees
            );

            return Ok(new
            {
                message = $"Notification envoyée avec succès",
                nombreDestinataires = nombreEnvoyes
            });
        }

        /// <summary>
        /// Envoie une notification push à un token FCM spécifique
        /// </summary>
        [HttpPost("token")]
        public async Task<ActionResult> EnvoyerAToken([FromBody] NotificationTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _firebaseService.EnvoyerNotificationATokenAsync(
                request.FcmToken,
                request.Titre,
                request.Corps,
                request.Donnees
            );

            if (success)
            {
                return Ok(new { message = "Notification envoyée avec succès" });
            }
            else
            {
                return BadRequest(new { message = "Échec de l'envoi de la notification" });
            }
        }

        /// <summary>
        /// Envoie une notification push avancée avec image, son, etc.
        /// </summary>
        [HttpPost("avancee")]
        public async Task<ActionResult> EnvoyerAvancee([FromBody] NotificationAvanceeRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _firebaseService.EnvoyerNotificationAvanceeAsync(
                request.FcmToken,
                request.Titre,
                request.Corps,
                request.ImageUrl,
                request.ClickAction,
                request.Donnees,
                request.Sound,
                request.Badge
            );

            if (success)
            {
                return Ok(new { message = "Notification avancée envoyée avec succès" });
            }
            else
            {
                return BadRequest(new { message = "Échec de l'envoi de la notification" });
            }
        }
    }

    // DTOs pour les requêtes de notification
    public class NotificationPushRequest
    {
        public string Titre { get; set; } = string.Empty;
        public string Corps { get; set; } = string.Empty;
        public Dictionary<string, string>? Donnees { get; set; }
    }

    public class NotificationTokenRequest
    {
        public string FcmToken { get; set; } = string.Empty;
        public string Titre { get; set; } = string.Empty;
        public string Corps { get; set; } = string.Empty;
        public Dictionary<string, string>? Donnees { get; set; }
    }

    public class NotificationAvanceeRequest
    {
        public string FcmToken { get; set; } = string.Empty;
        public string Titre { get; set; } = string.Empty;
        public string Corps { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? ClickAction { get; set; }
        public Dictionary<string, string>? Donnees { get; set; }
        public string? Sound { get; set; }
        public string? Badge { get; set; }
    }
}

