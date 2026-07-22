using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GroupeMessageController : ControllerBase
    {
        private readonly IGroupeMessageRepository _groupeMessageRepository;

        public GroupeMessageController(IGroupeMessageRepository groupeMessageRepository)
        {
            _groupeMessageRepository = groupeMessageRepository;
        }

        // GET: api/GroupeMessage
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GroupeMessage>>> GetGroupeMessages()
        {
            var groupeMessages = await _groupeMessageRepository.GetAllAsync();
            return Ok(groupeMessages);
        }

        // GET: api/GroupeMessage/5
        [HttpGet("{id}")]
        public async Task<ActionResult<GroupeMessage>> GetGroupeMessage(int id)
        {
            var groupeMessage = await _groupeMessageRepository.GetByIdAsync(id);
            if (groupeMessage == null)
            {
                return NotFound();
            }
            return Ok(groupeMessage);
        }

        // GET: api/GroupeMessage/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<GroupeMessage>>> GetGroupeMessagesBySite(int idSite)
        {
            var groupeMessages = await _groupeMessageRepository.GetBySiteAsync(idSite);
            return Ok(groupeMessages);
        }

        // GET: api/GroupeMessage/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        //public async Task<ActionResult<IEnumerable<GroupeMessage>>> GetGroupeMessagesByPromotion(int idPromotion)
        //{
        //    var groupeMessages = await _groupeMessageRepository.GetByPromotionAsync(idPromotion);
        //    return Ok(groupeMessages);
        //}

        // GET: api/GroupeMessage/nom/Promotion6A
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<GroupeMessage>> GetGroupeMessageByNom(string nom)
        {
            var groupeMessage = await _groupeMessageRepository.GetByNomAsync(nom);
            if (groupeMessage == null)
            {
                return NotFound();
            }
            return Ok(groupeMessage);
        }

        // GET: api/GroupeMessage/statut/true
        [HttpGet("statut/{statut}")]
        //public async Task<ActionResult<IEnumerable<GroupeMessage>>> GetGroupeMessagesByStatut(bool statut)
        //{
        //    var groupeMessages = await _groupeMessageRepository.GetByStatutAsync(statut);
        //    return Ok(groupeMessages);
        //}

        // GET: api/GroupeMessage/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> GroupeMessageExists(int id)
        {
            var exists = await _groupeMessageRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/GroupeMessage
        [HttpPost]
        public async Task<ActionResult<GroupeMessage>> CreateGroupeMessage(GroupeMessage groupeMessage)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdGroupeMessage = await _groupeMessageRepository.CreateAsync(groupeMessage);
            return CreatedAtAction(nameof(GetGroupeMessage), new { id = createdGroupeMessage.IdGroupe }, createdGroupeMessage);
        }

        // PUT: api/GroupeMessage/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGroupeMessage(int id, GroupeMessage groupeMessage)
        {
            if (id != groupeMessage.IdGroupe)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedGroupeMessage = await _groupeMessageRepository.UpdateAsync(groupeMessage);
            if (updatedGroupeMessage == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/GroupeMessage/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroupeMessage(int id)
        {
            var success = await _groupeMessageRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/GroupeMessage/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _groupeMessageRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Groupe de messages non trouvé" });
                }

                // Récupérer le groupe de messages mis à jour
                var groupeMessageAvecRelations = await _groupeMessageRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    groupeMessage = groupeMessageAvecRelations,
                    nouveauStatut = groupeMessageAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
