using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class V_EtudiantController : ControllerBase
    {
        private readonly IV_EtudiantRepository _vEtudiantRepository;

        public V_EtudiantController(IV_EtudiantRepository vEtudiantRepository)
        {
            _vEtudiantRepository = vEtudiantRepository;
        }

        // GET: api/V_Etudiant
        [HttpGet]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_Etudiants()
        {
            var vEtudiants = await _vEtudiantRepository.GetAllAsync();
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/5
        [HttpGet("{id}")]
        public async Task<ActionResult<V_Etudiant>> GetV_Etudiant(int id)
        {
            var vEtudiant = await _vEtudiantRepository.GetByIdAsync(id);
            if (vEtudiant == null)
            {
                return NotFound();
            }
            return Ok(vEtudiant);
        }

        // GET: api/V_Etudiant/reference/{reference}
        [HttpGet("reference/{reference}")]
        public async Task<ActionResult<V_Etudiant>> GetV_EtudiantByReference(Guid reference)
        {
            var vEtudiant = await _vEtudiantRepository.GetByReferenceAsync(reference);
            if (vEtudiant == null)
            {
                return NotFound();
            }
            return Ok(vEtudiant);
        }

        // GET: api/V_Etudiant/matricule/{matricule}
        [HttpGet("matricule/{matricule}")]
        public async Task<ActionResult<V_Etudiant>> GetV_EtudiantByMatricule(string matricule)
        {
            var vEtudiant = await _vEtudiantRepository.GetByMatriculeAsync(matricule);
            if (vEtudiant == null)
            {
                return NotFound();
            }
            return Ok(vEtudiant);
        }

        // GET: api/V_Etudiant/site/{idSite}
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsBySite(int idSite)
        {
            var vEtudiants = await _vEtudiantRepository.GetBySiteAsync(idSite);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/Promotion/{idPromotion}
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByPromotion(int idPromotion)
        {
            var vEtudiants = await _vEtudiantRepository.GetByPromotionAsync(idPromotion);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/tuteur/{nomTuteur}
        [HttpGet("tuteur/{nomTuteur}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByTuteur(string nomTuteur)
        {
            var vEtudiants = await _vEtudiantRepository.GetByTuteurNameAsync(nomTuteur);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/statut/{statut}
        [HttpGet("statut/{statut}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByStatut(bool statut)
        {
            var vEtudiants = await _vEtudiantRepository.GetByStatutAsync(statut);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/genre/{genre}
        [HttpGet("genre/{genre}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByGenre(string genre)
        {
            var vEtudiants = await _vEtudiantRepository.GetByGenreAsync(genre);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/nationalite/{nationalite}
        [HttpGet("nationalite/{nationalite}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByNationalite(string nationalite)
        {
            var vEtudiants = await _vEtudiantRepository.GetByNationaliteAsync(nationalite);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/province/{province}
        [HttpGet("province/{province}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByProvince(string province)
        {
            var vEtudiants = await _vEtudiantRepository.GetByProvinceAsync(province);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/ville/{ville}
        [HttpGet("ville/{ville}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByVille(string ville)
        {
            var vEtudiants = await _vEtudiantRepository.GetByVilleAsync(ville);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/commune/{commune}
        [HttpGet("commune/{commune}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByCommune(string commune)
        {
            var vEtudiants = await _vEtudiantRepository.GetByCommuneAsync(commune);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/date-creation/{date}
        [HttpGet("date-creation/{date}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByDateCreation(DateTime date)
        {
            var vEtudiants = await _vEtudiantRepository.GetByDateCreationAsync(date);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/date-creation-range
        [HttpGet("date-creation-range")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByDateCreationRange(
            [FromQuery] DateTime dateDebut, [FromQuery] DateTime dateFin)
        {
            var vEtudiants = await _vEtudiantRepository.GetByDateCreationRangeAsync(dateDebut, dateFin);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/date-naissance/{dateNaissance}
        [HttpGet("date-naissance/{dateNaissance}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByDateNaissance(DateTime dateNaissance)
        {
            var vEtudiants = await _vEtudiantRepository.GetByDateNaissanceAsync(dateNaissance);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/date-naissance-range
        [HttpGet("date-naissance-range")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByDateNaissanceRange(
            [FromQuery] DateTime dateDebut, [FromQuery] DateTime dateFin)
        {
            var vEtudiants = await _vEtudiantRepository.GetByDateNaissanceRangeAsync(dateDebut, dateFin);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/nom-complet/{nomComplet}
        [HttpGet("nom-complet/{nomComplet}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByNomComplet(string nomComplet)
        {
            var vEtudiants = await _vEtudiantRepository.GetByNomCompletAsync(nomComplet);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/nom/{nom}
        [HttpGet("nom/{nom}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByNom(string nom)
        {
            var vEtudiants = await _vEtudiantRepository.GetByNomAsync(nom);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/prenom/{prenom}
        [HttpGet("prenom/{prenom}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByPrenom(string prenom)
        {
            var vEtudiants = await _vEtudiantRepository.GetByPrenomAsync(prenom);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/lieu-naissance/{lieuNaissance}
        [HttpGet("lieu-naissance/{lieuNaissance}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByLieuNaissance(string lieuNaissance)
        {
            var vEtudiants = await _vEtudiantRepository.GetByLieuNaissanceAsync(lieuNaissance);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/Departement/{idDepartement}
        [HttpGet("Departement/{idDepartement}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByDepartement(int idDepartement)
        {
            var vEtudiants = await _vEtudiantRepository.GetByDepartementAsync(idDepartement);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/option/{idOption}
        [HttpGet("option/{idOption}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByOption(int idOption)
        {
            var vEtudiants = await _vEtudiantRepository.GetByOptionAsync(idOption);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/statut-tuteur/{statutTuteur}
        [HttpGet("statut-tuteur/{statutTuteur}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByStatutTuteur(bool statutTuteur)
        {
            var vEtudiants = await _vEtudiantRepository.GetByStatutTuteurAsync(statutTuteur);
            return Ok(vEtudiants);
        }


        // GET: api/V_Etudiant/telephone-tuteur/{telephoneTuteur}
        [HttpGet("telephone-tuteur/{telephoneTuteur}")]
        public async Task<ActionResult<IEnumerable<V_Etudiant>>> GetV_EtudiantsByTelephoneTuteur(string telephoneTuteur)
        {
            var vEtudiants = await _vEtudiantRepository.GetByTelephoneTuteurAsync(telephoneTuteur);
            return Ok(vEtudiants);
        }

        // GET: api/V_Etudiant/count
        [HttpGet("count")]
        public async Task<ActionResult<int>> GetV_EtudiantsCount()
        {
            var count = await _vEtudiantRepository.GetCountAsync();
            return Ok(count);
        }

        // GET: api/V_Etudiant/count/site/{idSite}
        [HttpGet("count/site/{idSite}")]
        public async Task<ActionResult<int>> GetV_EtudiantsCountBySite(int idSite)
        {
            var count = await _vEtudiantRepository.GetCountBySiteAsync(idSite);
            return Ok(count);
        }

        // GET: api/V_Etudiant/count/Promotion/{idPromotion}
        [HttpGet("count/Promotion/{idPromotion}")]
        public async Task<ActionResult<int>> GetV_EtudiantsCountByPromotion(int idPromotion)
        {
            var count = await _vEtudiantRepository.GetCountByPromotionAsync(idPromotion);
            return Ok(count);
        }

        // GET: api/V_Etudiant/count/tuteur/{idTuteur}
        [HttpGet("count/tuteur/{idTuteur}")]
        public async Task<ActionResult<int>> GetV_EtudiantsCountByTuteur(int idTuteur)
        {
            var count = await _vEtudiantRepository.GetCountByTuteurAsync(idTuteur);
            return Ok(count);
        }

        // GET: api/V_Etudiant/count/statut/{statut}
        [HttpGet("count/statut/{statut}")]
        public async Task<ActionResult<int>> GetV_EtudiantsCountByStatut(bool statut)
        {
            var count = await _vEtudiantRepository.GetCountByStatutAsync(statut);
            return Ok(count);
        }

        // GET: api/V_Etudiant/count/genre/{genre}
        [HttpGet("count/genre/{genre}")]
        public async Task<ActionResult<int>> GetV_EtudiantsCountByGenre(string genre)
        {
            var count = await _vEtudiantRepository.GetCountByGenreAsync(genre);
            return Ok(count);
        }

        // GET: api/V_Etudiant/exists/{id}
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> V_EtudiantExists(int id)
        {
            var exists = await _vEtudiantRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // GET: api/V_Etudiant/exists/reference/{reference}
        [HttpGet("exists/reference/{reference}")]
        public async Task<ActionResult<bool>> V_EtudiantExistsByReference(Guid reference)
        {
            var exists = await _vEtudiantRepository.ExistsByReferenceAsync(reference);
            return Ok(exists);
        }

        // GET: api/V_Etudiant/exists/matricule/{matricule}
        [HttpGet("exists/matricule/{matricule}")]
        public async Task<ActionResult<bool>> V_EtudiantExistsByMatricule(string matricule)
        {
            var exists = await _vEtudiantRepository.ExistsByMatriculeAsync(matricule);
            return Ok(exists);
        }
    }
}
