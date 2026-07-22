using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PresenceController : ControllerBase
    {
        private readonly IPresenceEtudiantsRepository _presenceRepository;

        public PresenceController(IPresenceEtudiantsRepository presenceRepository)
        {
            _presenceRepository = presenceRepository;
        }

        // GET: api/Presence
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PresenceEtudiants>>> GetPresences()
        {
            var presences = await _presenceRepository.GetAllAsync();
            return Ok(presences);
        }

        // GET: api/Presence/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PresenceEtudiants>> GetPresence(int id)
        {
            var presence = await _presenceRepository.GetByIdAsync(id);
            if (presence == null)
            {
                return NotFound();
            }
            return Ok(presence);
        }

        // GET: api/Presence/Etudiant/5
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<PresenceEtudiants>> GetPresencesByEtudiant(int idEtudiant)
        {
            var presences = await _presenceRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(presences);
        }

        // GET: api/Presence/cours/5
        [HttpGet("cours/{idCours}")]
        public async Task<ActionResult<IEnumerable<PresenceEtudiants>>> GetPresencesByCours(int idCours)
        {
            var presences = await _presenceRepository.GetByCoursAsync(idCours);
            return Ok(presences);
        }

        // GET: api/Presence/site/{idSite}
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<PresenceEtudiants>>> GetPresencesBySite(int idSite)
        {
            var presences = await _presenceRepository.GetBySiteAsync(idSite);
            return Ok(presences);
        }

        // GET: api/Presence/universite/{idUniversite}
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<PresenceEtudiants>>> GetPresencesByUniversite(int idUniversite)
        {
            var presences = await _presenceRepository.GetByUniversiteAsync(idUniversite);
            return Ok(presences);
        }

        // GET: api/Presence/date/2024-01-15
        [HttpGet("date/{date}")]
        public async Task<ActionResult<IEnumerable<PresenceEtudiants>>> GetPresencesByDate(DateTime date)
        {
            var presences = await _presenceRepository.GetByDateAsync(date);
            return Ok(presences);
        }

        // GET: api/Presence/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<Presence>>> GetPresencesByStatut(bool statut)
        //{
        //    var presences = await _presenceRepository.GetByStatutAsync(statut);
        //    return Ok(presences);
        //}

        // GET: api/Presence/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> PresenceExists(int id)
        {
            var exists = await _presenceRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Presence
        [HttpPost]
        public async Task<ActionResult<PresenceEtudiants>> CreatePresence(CreatePresenceDto presenceDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validation de statut autorisé
            var allowedStatus = new[] { "Present", "Absent", "Justifie" };
            if (!allowedStatus.Contains(presenceDto.Statut, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Statut invalide. Valeurs autorisées: Present, Absent, Justifie" });
            }

            try
            {
                // Anti-duplication: un pointage par étudiant/séance/jour
                var exists = await _presenceRepository.ExistsForStudentSeanceDateAsync(
                    presenceDto.IdEtudiant,
                    presenceDto.IdSeance,
                    presenceDto.DateDuJour);
                if (exists)
                {
                    return Conflict(new { message = "Une présence existe déjà pour cet étudiant, cette séance et cette date." });
                }

                var presence = new PresenceEtudiants
                {
                    IdEtudiant = presenceDto.IdEtudiant,
                    HeureArrivee = presenceDto.GetHeureArrivee(),
                    DateDuJour = presenceDto.DateDuJour,
                    StatutPresence = allowedStatus.First(s => s.Equals(presenceDto.Statut, StringComparison.OrdinalIgnoreCase)),
                    Longitute = presenceDto.Longitute ?? string.Empty,
                    Latitude = presenceDto.Latitude ?? string.Empty,
                    IdSeance = presenceDto.IdSeance
                };

                var createdPresence = await _presenceRepository.CreateAsync(presence);
                return CreatedAtAction(nameof(GetPresence), new { id = createdPresence.IdPresenceEtudiants }, createdPresence);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Presence/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePresence(int id, PresenceEtudiants presence)
        {
            if (id != presence.IdPresenceEtudiants)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedPresence = await _presenceRepository.UpdateAsync(presence);
            if (updatedPresence == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Presence/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePresence(int id)
        {
            var success = await _presenceRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Presence/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _presenceRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Présence non trouvée" });
                }

                // Récupérer la présence mise à jour
                var presenceAvecRelations = await _presenceRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    presence = presenceAvecRelations,
                    nouveauStatut = presenceAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
