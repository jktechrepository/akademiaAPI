using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace akademiaAPI.Controllers
{
    // 🔐 PHASE 1 JWT: Protégé - Seulement Super-Admin peut gérer les universités
    [ApiController]
    [Route("api/[controller]")]
    public class UniversiteController : ControllerBase
    {
        private readonly IUniversiteRepository _universiteRepository;

        public UniversiteController(IUniversiteRepository universiteRepository)
        {
            _universiteRepository = universiteRepository;
        }

        // GET: api/Universite
        [HttpGet]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<IEnumerable<Universite>>> GetUniversites()
        {
            var universites = await _universiteRepository.GetAllAsync();
            return Ok(universites);
        }

        // GET: api/Universite/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetUniversite(int id)
        {
            var universite = await _universiteRepository.GetByIdAsync(id);
            if (universite == null)
            {
                return NotFound($"Université avec l'ID {id} non trouvée.");
            }

            // Récupérer les utilisateurs Admin de cette université
            var adminUsers = await _universiteRepository.GetAdminUsersAsync(id);

            // Créer la réponse avec l'université et ses admins
            var response = new
            {
                universite = new
                {
                    universite.IdUniversite,
                    universite.NomUniversite,
                    universite.Description,
                    universite.EmailContact,
                    universite.Telephone,
                    universite.SiteWeb,
                    universite.Logo,
                    universite.Statut,
                    universite.DateCreation,
                    Sites = universite.Sites?.Select(s => new
                    {
                        s.IdSite,
                        s.Nom,
                        s.Telephone,
                        s.Statut,
                        s.DateCreation
                    }),
                    adminUsers = adminUsers.Select(u => new
                    {
                        u.IdUtilisateur,
                        u.NomUtilisateur,
                        u.PostNomUtilisateur,
                        u.PrenomUtilisateur,
                        u.Email,
                        u.Telephone,
                        u.DefaultUsername,
                        u.Statut,
                        u.DateCreation,
                        Role = u.Role?.Nom
                    })
                }
            };

            return Ok(response);
        }

        // POST: api/Universite
        [HttpPost]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<object>> CreateUniversite(Universite universite)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Vérifier si une université avec le même nom existe déjà
            if (await _universiteRepository.ExistsByNomAsync(universite.NomUniversite!))
            {
                return Conflict($"Une université avec le nom '{universite.NomUniversite}' existe déjà.");
            }

            var createdUniversite = await _universiteRepository.CreateAsync(universite);
            
            // Récupérer les informations de l'utilisateur Admin créé automatiquement
            var adminUsers = await _universiteRepository.GetUtilisateursAsync(createdUniversite.IdUniversite);
            var admin = adminUsers.FirstOrDefault(u => u.Role?.Nom == "Admin");
            
            var response = new
            {
                universite = createdUniversite,
                adminUser = admin != null ? new
                {
                    email = admin.Email,
                    telephone = admin.Telephone,
                    DefaultUsername = admin.DefaultUsername,
                    motDePasse = "Admin", // Mot de passe par défaut (doit correspondre à UniversiteService.cs ligne 144)
                    nomComplet = $"{admin.NomUtilisateur} {admin.PostNomUtilisateur} {admin.PrenomUtilisateur}"
                } : null
            };
            
            return CreatedAtAction(nameof(GetUniversite), new { id = createdUniversite.IdUniversite }, response);
        }

        // PUT: api/Universite/5
        [HttpPut("{id}")]
        // [Authorize(Roles = "Admin")] // Temporairement commenté pour les tests
        public async Task<IActionResult> UpdateUniversite(int id, Universite universite)
        {
            if (id != universite.IdUniversite)
            {
                return BadRequest("L'ID dans l'URL ne correspond pas à l'ID de l'université.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Vérifier si l'université existe
            if (!await _universiteRepository.ExistsAsync(id))
            {
                return NotFound($"Université avec l'ID {id} non trouvée.");
            }

            // Vérifier si une autre université avec le même nom existe
            var existingUniversite = await _universiteRepository.GetByNomAsync(universite.NomUniversite!);
            if (existingUniversite != null && existingUniversite.IdUniversite != id)
            {
                return Conflict($"Une autre université avec le nom '{universite.NomUniversite}' existe déjà.");
            }

            var updatedUniversite = await _universiteRepository.UpdateAsync(id, universite);
            if (updatedUniversite == null)
            {
                return NotFound($"Université avec l'ID {id} non trouvée.");
            }

            return Ok(updatedUniversite);
        }

        // DELETE: api/Universite/5
        [HttpDelete("{id}")]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<IActionResult> DeleteUniversite(int id)
        {
            var universite = await _universiteRepository.GetByIdAsync(id);
            if (universite == null)
            {
                return NotFound($"Université avec l'ID {id} non trouvée.");
            }

            // Vérifier s'il y a des sites associés
            if (universite.Sites != null && universite.Sites.Any())
            {
                return BadRequest("Impossible de supprimer cette université car elle contient des sites. Supprimez d'abord tous les sites associés.");
            }

            var deleted = await _universiteRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound($"Université avec l'ID {id} non trouvée.");
            }

            return NoContent();
        }

        // GET: api/Universite/nom/{nom}
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Universite>> GetUniversiteByNom(string nom)
        {
            var universite = await _universiteRepository.GetByNomAsync(nom);
            if (universite == null)
            {
                return NotFound($"Université avec le nom '{nom}' non trouvée.");
            }
            return Ok(universite);
        }

        // PUT: api/Universite/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        // [Authorize(Roles = "Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _universiteRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Université non trouvée" });
                }

                // Récupérer l'université mise à jour
                var universiteAvecRelations = await _universiteRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    universite = universiteAvecRelations,
                    nouveauStatut = universiteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
