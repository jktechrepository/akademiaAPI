using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace akademiaAPI.Controllers
{
    // 🔐 PHASE 1 JWT: Protégé - Authentification requise pour accéder aux rôles
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository _roleRepository;

        public RoleController(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        // GET: api/Role
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Role>>> GetRoles()
        {
            var roles = await _roleRepository.GetAllAsync();
            return Ok(roles);
        }

        // GET: api/Role/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Role>> GetRole(int id)
        {
            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null)
            {
                return NotFound();
            }
            return Ok(role);
        }

        // GET: api/Role/nom/Admin
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Role>> GetRoleByNom(string nom)
        {
            var role = await _roleRepository.GetByNomAsync(nom);
            if (role == null)
            {
                return NotFound();
            }
            return Ok(role);
        }

        // GET: api/Role/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> RoleExists(int id)
        {
            var exists = await _roleRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // POST: api/Role
        [HttpPost]
        public async Task<ActionResult<Role>> CreateRole(Role role)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdRole = await _roleRepository.CreateAsync(role);
            return CreatedAtAction(nameof(GetRole), new { id = createdRole.IdRole }, createdRole);
        }

        // PUT: api/Role/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRole(int id, Role role)
        {
            if (id != role.IdRole)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedRole = await _roleRepository.UpdateAsync(role);
            if (updatedRole == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Role/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var success = await _roleRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        // PUT: api/Role/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _roleRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Rôle non trouvé" });
                }

                // Récupérer le rôle mis à jour
                var roleAvecRelations = await _roleRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    role = roleAvecRelations,
                    nouveauStatut = roleAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
