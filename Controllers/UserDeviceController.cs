using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserDeviceController : ControllerBase
    {
        private readonly IUserDeviceRepository _userDeviceRepository;

        public UserDeviceController(IUserDeviceRepository userDeviceRepository)
        {
            _userDeviceRepository = userDeviceRepository;
        }

        // GET: api/UserDevice
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDevice>>> GetUserDevices()
        {
            var devices = await _userDeviceRepository.GetAllAsync();
            return Ok(devices);
        }

        // GET: api/UserDevice/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UserDevice>> GetUserDevice(int id)
        {
            var device = await _userDeviceRepository.GetByIdAsync(id);
            if (device == null)
            {
                return NotFound();
            }
            return Ok(device);
        }

        // GET: api/UserDevice/utilisateur/5
        [HttpGet("utilisateur/{idUtilisateur}")]
        public async Task<ActionResult<IEnumerable<UserDevice>>> GetDevicesByUtilisateur(int idUtilisateur)
        {
            var devices = await _userDeviceRepository.GetByUtilisateurIdAsync(idUtilisateur);
            return Ok(devices);
        }

        // GET: api/UserDevice/token/{fcmToken}
        [HttpGet("token/{fcmToken}")]
        public async Task<ActionResult<UserDevice>> GetDeviceByToken(string fcmToken)
        {
            var device = await _userDeviceRepository.GetByFcmTokenAsync(fcmToken);
            if (device == null)
            {
                return NotFound();
            }
            return Ok(device);
        }

        // POST: api/UserDevice
        [HttpPost]
        public async Task<ActionResult<UserDevice>> CreateUserDevice(UserDevice userDevice)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdDevice = await _userDeviceRepository.CreateAsync(userDevice);
            return CreatedAtAction(nameof(GetUserDevice), new { id = createdDevice.IdUserDevice }, createdDevice);
        }

        // POST: api/UserDevice/register
        /// <summary>
        /// Enregistre ou met à jour un device pour un utilisateur
        /// Cette méthode est appelée lors de la connexion ou du refresh du token FCM
        /// </summary>
        [HttpPost("register")]
        public async Task<ActionResult<UserDevice>> RegisterDevice(
            [FromBody] UserDevice deviceInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var device = await _userDeviceRepository.CreateOrUpdateAsync(
                    deviceInfo.IdUtilisateur,
                    deviceInfo.FcmToken,
                    deviceInfo.DeviceType,
                    deviceInfo.DeviceModel,
                    deviceInfo.OsVersion
                );

                return Ok(new
                {
                    message = "Device enregistré avec succès",
                    device = device
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors de l'enregistrement du device", error = ex.Message });
            }
        }

        // PUT: api/UserDevice/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUserDevice(int id, UserDevice userDevice)
        {
            if (id != userDevice.IdUserDevice)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedDevice = await _userDeviceRepository.UpdateAsync(userDevice);
            if (updatedDevice == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/UserDevice/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUserDevice(int id)
        {
            var success = await _userDeviceRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/UserDevice/token/{fcmToken}
        [HttpDelete("token/{fcmToken}")]
        public async Task<IActionResult> DeleteByToken(string fcmToken)
        {
            var success = await _userDeviceRepository.DeleteByFcmTokenAsync(fcmToken);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/UserDevice/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _userDeviceRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Device non trouvé" });
                }

                var device = await _userDeviceRepository.GetByIdAsync(id);

                return Ok(new
                {
                    message = "Statut modifié avec succès",
                    device = device,
                    nouveauStatut = device?.Statut
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }

        // PUT: api/UserDevice/deactivate-old/{idUtilisateur}
        /// <summary>
        /// Désactive les anciens devices d'un utilisateur
        /// Garde seulement le device avec le token fourni actif
        /// </summary>
        [HttpPut("deactivate-old/{idUtilisateur}")]
        public async Task<ActionResult> DeactivateOldDevices(int idUtilisateur, [FromBody] string currentFcmToken)
        {
            try
            {
                await _userDeviceRepository.DeactivateOldDevicesAsync(idUtilisateur, currentFcmToken);
                
                return Ok(new { message = "Anciens devices désactivés avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors de la désactivation des anciens devices", error = ex.Message });
            }
        }
    }
}

