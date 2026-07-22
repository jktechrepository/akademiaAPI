using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    /// <summary>
    /// Contrôleur pour la gestion des rôles utilisateur (multi-rôle)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserRoleController : ControllerBase
    {
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly ILogger<UserRoleController> _logger;

        public UserRoleController(
            IUserRoleRepository userRoleRepository,
            ILogger<UserRoleController> logger)
        {
            _userRoleRepository = userRoleRepository;
            _logger = logger;
        }

        /// <summary>
        /// Récupère tous les rôles d'un utilisateur
        /// GET: api/UtilisateurRole/utilisateur/5
        /// </summary>
        [HttpGet("utilisateur/{idUtilisateur}")]
        public async Task<ActionResult<IEnumerable<Role>>> GetRolesByUtilisateur(int idUtilisateur)
        {
            try
            {
                var roles = await _userRoleRepository.GetRolesByUtilisateurIdAsync(idUtilisateur);
                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la récupération des rôles pour l'utilisateur {UserId}", idUtilisateur);
                return StatusCode(500, new { message = "Erreur lors de la récupération des rôles" });
            }
        }

        /// <summary>
        /// Récupère le rôle principal d'un utilisateur
        /// GET: api/UtilisateurRole/utilisateur/5/principal
        /// </summary>
        [HttpGet("utilisateur/{idUtilisateur}/principal")]
        public async Task<ActionResult<Role>> GetRolePrincipal(int idUtilisateur)
        {
            try
            {
                var role = await _userRoleRepository.GetRolePrincipalAsync(idUtilisateur);
                if (role == null)
                {
                    return NotFound(new { message = "Aucun rôle principal trouvé pour cet utilisateur" });
                }
                return Ok(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la récupération du rôle principal pour l'utilisateur {UserId}", idUtilisateur);
                return StatusCode(500, new { message = "Erreur lors de la récupération du rôle principal" });
            }
        }

        /// <summary>
        /// Vérifie si un utilisateur a un rôle spécifique
        /// GET: api/UtilisateurRole/utilisateur/5/role/3
        /// </summary>
        [HttpGet("utilisateur/{idUtilisateur}/role/{idRole}")]
        public async Task<ActionResult<bool>> HasRole(int idUtilisateur, int idRole)
        {
            try
            {
                var hasRole = await _userRoleRepository.HasRoleAsync(idUtilisateur, idRole);
                return Ok(new { hasRole });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la vérification du rôle {RoleId} pour l'utilisateur {UserId}", idRole, idUtilisateur);
                return StatusCode(500, new { message = "Erreur lors de la vérification du rôle" });
            }
        }

        /// <summary>
        /// Ajoute un rôle à un utilisateur
        /// POST: api/UtilisateurRole
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<ActionResult<UserRole>> AddRoleToUtilisateur([FromBody] AddRoleRequest request)
        {
            try
            {
                var utilisateurRole = await _userRoleRepository.AddRoleToUtilisateurAsync(
                    request.IdUtilisateur,
                    request.IdRole,
                    request.IsPrimary ?? false
                );
                return CreatedAtAction(
                    nameof(GetRolesByUtilisateur),
                    new { idUtilisateur = request.IdUtilisateur },
                    utilisateurRole
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de l'ajout du rôle {RoleId} à l'utilisateur {UserId}", request.IdRole, request.IdUtilisateur);
                return StatusCode(500, new { message = "Erreur lors de l'ajout du rôle" });
            }
        }

        /// <summary>
        /// Retire un rôle d'un utilisateur
        /// DELETE: api/UtilisateurRole/utilisateur/5/role/3
        /// </summary>
        [HttpDelete("utilisateur/{idUtilisateur}/role/{idRole}")]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<ActionResult> RemoveRoleFromUtilisateur(int idUtilisateur, int idRole)
        {
            try
            {
                var removed = await _userRoleRepository.RemoveRoleFromUtilisateurAsync(idUtilisateur, idRole);
                if (!removed)
                {
                    return NotFound(new { message = "Rôle non trouvé pour cet utilisateur" });
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la suppression du rôle {RoleId} de l'utilisateur {UserId}", idRole, idUtilisateur);
                return StatusCode(500, new { message = "Erreur lors de la suppression du rôle" });
            }
        }

        /// <summary>
        /// Définit un rôle comme rôle principal
        /// PUT: api/UtilisateurRole/utilisateur/5/role/3/principal
        /// </summary>
        [HttpPut("utilisateur/{idUtilisateur}/role/{idRole}/principal")]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<ActionResult> SetRolePrincipal(int idUtilisateur, int idRole)
        {
            try
            {
                await _userRoleRepository.SetRolePrincipalAsync(idUtilisateur, idRole);
                return Ok(new { message = "Rôle principal défini avec succès" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la définition du rôle principal {RoleId} pour l'utilisateur {UserId}", idRole, idUtilisateur);
                return StatusCode(500, new { message = "Erreur lors de la définition du rôle principal" });
            }
        }

        /// <summary>
        /// Récupère tous les utilisateurs ayant un rôle spécifique
        /// GET: api/UtilisateurRole/role/3/utilisateurs
        /// </summary>
        [HttpGet("role/{idRole}/utilisateurs")]
        public async Task<ActionResult<IEnumerable<Utilisateur>>> GetUtilisateursByRole(int idRole)
        {
            try
            {
                var utilisateurs = await _userRoleRepository.GetUtilisateursByRoleIdAsync(idRole);
                return Ok(utilisateurs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la récupération des utilisateurs pour le rôle {RoleId}", idRole);
                return StatusCode(500, new { message = "Erreur lors de la récupération des utilisateurs" });
            }
        }
    }

    /// <summary>
    /// DTO pour l'ajout d'un rôle à un utilisateur
    /// </summary>
    public class AddRoleRequest
    {
        public int IdUtilisateur { get; set; }
        public int IdRole { get; set; }
        public bool? IsPrimary { get; set; }
    }
}

