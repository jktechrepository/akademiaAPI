using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EtudiantParSiteController : ControllerBase
    {
        private readonly IEtudiantParSiteRepository _EtudiantParSiteRepository;

        public EtudiantParSiteController(IEtudiantParSiteRepository EtudiantParSiteRepository)
        {
            _EtudiantParSiteRepository = EtudiantParSiteRepository;
        }

        // GET: api/EtudiantParSite
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetAll()
        {
            var Etudiants = await _EtudiantParSiteRepository.GetAllAsync();
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EtudiantParSiteDTO>> GetById(int id)
        {
            var Etudiant = await _EtudiantParSiteRepository.GetByIdAsync(id);
            if (Etudiant == null)
            {
                return NotFound($"Aucun �l�ve trouv� avec l'ID {id}");
            }
            return Ok(Etudiant);
        }

        // GET: api/EtudiantParSite/site/5
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetBySite(int idSite)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetBySiteAsync(idSite);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/Promotion/5
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByPromotion(int idPromotion)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByPromotionAsync(idPromotion);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/Faculte/5
        [HttpGet("Faculte/{idFaculte}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByFaculte(int idFaculte)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByFaculteAsync(idFaculte);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/option/5
        [HttpGet("option/{idOption}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByOption(int idOption)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByOptionAsync(idOption);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/tuteur/{nomTuteur}
        [HttpGet("tuteur/{nomTuteur}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByTuteur(string nomTuteur)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByTuteurNameAsync(nomTuteur);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/statut/actif
        [HttpGet("statut/{statut}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByStatut(string statut)
        {
            if (!bool.TryParse(statut, out bool statutBool))
            {
                return BadRequest("Le param�tre statut doit �tre 'true' ou 'false'");
            }
            
            var Etudiants = await _EtudiantParSiteRepository.GetByStatutAsync(statutBool);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/genre/M
        [HttpGet("genre/{genre}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByGenre(string genre)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByGenreAsync(genre);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/age-range?minAge=10&maxAge=15
        [HttpGet("age-range")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByAgeRange(
            [FromQuery] int minAge,
            [FromQuery] int maxAge)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByAgeRangeAsync(minAge, maxAge);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/province/Kinshasa
        [HttpGet("province/{province}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByProvince(string province)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByProvinceAsync(province);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/ville/Kinshasa
        [HttpGet("ville/{ville}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByVille(string ville)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByVilleAsync(ville);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/commune/Gombe
        [HttpGet("commune/{commune}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByCommune(string commune)
        {
            var Etudiants = await _EtudiantParSiteRepository.GetByCommuneAsync(commune);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/tuteur-contact/+243123456789
        [HttpGet("tuteur-contact/{contact}")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> GetByTuteurContact(string contact)
        {
            if (string.IsNullOrWhiteSpace(contact))
            {
                return BadRequest("Le contact ne peut pas �tre vide");
            }

            var Etudiants = await _EtudiantParSiteRepository.GetByTuteurContactAsync(contact);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/search?term=John
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<EtudiantParSiteDTO>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Le terme de recherche ne peut pas �tre vide");
            }

            var Etudiants = await _EtudiantParSiteRepository.SearchAsync(term);
            return Ok(Etudiants);
        }

        // GET: api/EtudiantParSite/count/site/5
        [HttpGet("count/site/{idSite}")]
        public async Task<ActionResult<int>> GetCountBySite(int idSite)
        {
            var count = await _EtudiantParSiteRepository.GetCountBySiteAsync(idSite);
            return Ok(count);
        }

        // GET: api/EtudiantParSite/count/Promotion/5
        [HttpGet("count/Promotion/{idPromotion}")]
        public async Task<ActionResult<int>> GetCountByPromotion(int idPromotion)
        {
            var count = await _EtudiantParSiteRepository.GetCountByPromotionAsync(idPromotion);
            return Ok(count);
        }

        // GET: api/EtudiantParSite/count/Faculte/5
        [HttpGet("count/Faculte/{idFaculte}")]
        public async Task<ActionResult<int>> GetCountByFaculte(int idFaculte)
        {
            var count = await _EtudiantParSiteRepository.GetCountByFaculteAsync(idFaculte);
            return Ok(count);
        }
    }
}
