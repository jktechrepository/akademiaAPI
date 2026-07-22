using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
     public class SiteController : ControllerBase
    {
        private readonly ISiteRepository _siteRepository;

        public SiteController(ISiteRepository siteRepository)
        {
            _siteRepository = siteRepository;
        }

        // GET: api/Site
        [HttpGet]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<IEnumerable<Site>>> GetSites()
        {
            var sites = await _siteRepository.GetAllAsync();
            return Ok(sites);
        }

        // GET: api/Site/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Site>> GetSite(int id)
        {
            var site = await _siteRepository.GetByIdAsync(id);
            if (site == null)
            {
                return NotFound();
            }
            return Ok(site);
        }

        //GET : api/Site/Universite/1
        [HttpGet("universite/{id}")]
        public async Task<ActionResult<ICollection<Site>>> GetSiteByUniversite(int id)
        {
            var site = await _siteRepository.GetByIdUniversiteAsync(id);
            if (site == null)
            {
                return NotFound();
            }
            return Ok(site);
        }

        // GET: api/Site/nom/{nom}
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<Site>> GetSiteByNom(string nom)
        {
            var site = await _siteRepository.GetByNomAsync(nom);
            if (site == null)
            {
                return NotFound();
            }
            return Ok(site);
        }

        // GET: api/Site/code/{code}
        [HttpGet("code/{code}")]
        //public async Task<ActionResult<Site>> GetSiteByCode(string code)
        //{
        //    var site = await _siteRepository.GetByCodeAsync(code);
        //    if (site == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(site);
        //}

      //  GET: api/Site/statut/{statut}
        [HttpGet("statut/{statut}")]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<IEnumerable<Site>>> GetSitesByStatut(bool statut)
        {
            var sites = await _siteRepository.GetByStatutAsync(statut);
            return Ok(sites);
        }

        // GET: api/Site/5/Promotions
        [HttpGet("{id}/Promotions")]
        public async Task<ActionResult<IEnumerable<Promotion>>> GetSitePromotions(int id)
        {
            var Promotions = await _siteRepository.GetPromotionsAsync(id);
            return Ok(Promotions);
        }

        // GET: api/Site/5/utilisateurs
        [HttpGet("{id}/utilisateurs")]
        public async Task<ActionResult<IEnumerable<Utilisateur>>> GetSiteUtilisateurs(int id)
        {
            var utilisateurs = await _siteRepository.GetUtilisateursAsync(id);
            return Ok(utilisateurs);
        }



        // GET: api/Site/5/Departements
        [HttpGet("{id}/Departements")]
        public async Task<ActionResult<IEnumerable<Departement>>> GetSiteDepartements(int id)
        {
            var Departements = await _siteRepository.GetDepartementsAsync(id);
            return Ok(Departements);
        }


        // GET: api/Site/5/inscriptions
        [HttpGet("{id}/inscriptions")]
        public async Task<ActionResult<IEnumerable<Inscription>>> GetSiteInscriptions(int id)
        {
            var inscriptions = await _siteRepository.GetInscriptionsAsync(id);
            return Ok(inscriptions);
        }

        // GET: api/Site/5/groupes-messages
        [HttpGet("{id}/groupes-messages")]
        public async Task<ActionResult<IEnumerable<GroupeMessage>>> GetSiteGroupesMessages(int id)
        {
            var groupesMessages = await _siteRepository.GetGroupesMessagesAsync(id);
            return Ok(groupesMessages);
        }

        // POST: api/Site
        [HttpPost]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<Site>> CreateSite(Site site)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdSite = await _siteRepository.CreateAsync(site);
            
            return CreatedAtAction(nameof(GetSite), new { id = createdSite.IdSite }, createdSite);
        }

        // PUT: api/Site/5
        [HttpPut("{id}")]
        // [Authorize(Roles = "Admin")] // Temporairement commenté pour les tests
        public async Task<IActionResult> UpdateSite(int id, Site site)
        {
            if (id != site.IdSite)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedSite = await _siteRepository.UpdateAsync(site);
            if (updatedSite == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // DELETE: api/Site/5
        [HttpDelete("{id}")]
        // [Authorize(Roles = "Super-Admin")] // Temporairement commenté pour les tests
        public async Task<IActionResult> DeleteSite(int id)
        {
            var exists = await _siteRepository.ExistsAsync(id);
            if (!exists)
            {
                return NotFound();
            }

            await _siteRepository.DeleteAsync(id);
            return NoContent();
        }

        // PUT: api/Site/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        // [Authorize(Roles = "Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _siteRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Site non trouvé" });
                }

                // Récupérer le site mis à jour
                var siteAvecRelations = await _siteRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    site = siteAvecRelations,
                    nouveauStatut = siteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
    }
}
