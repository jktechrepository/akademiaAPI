using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VuePaiementsFraisParSiteController : ControllerBase
    {
        private readonly IVuePaiementsFraisParSiteRepository _vuePaiementsRepository;

        public VuePaiementsFraisParSiteController(IVuePaiementsFraisParSiteRepository vuePaiementsRepository)
        {
            _vuePaiementsRepository = vuePaiementsRepository;
        }

        // GET: api/VuePaiementsFraisParSite
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetAll()
        {
            var paiements = await _vuePaiementsRepository.GetAllAsync();
            return Ok(paiements);
        }

        // GET: api/VuePaiementsFraisParSite/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VuePaiementsFraisParSiteDTO>> GetById(int id)
        {
            var paiement = await _vuePaiementsRepository.GetByIdAsync(id);
            if (paiement == null)
            {
                return NotFound($"Aucun paiement trouv� avec l'ID {id}");
            }
            return Ok(paiement);
        }

        // Filtres par �cole
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetBySite(int idSite)
        {
            var paiements = await _vuePaiementsRepository.GetBySiteAsync(idSite);
            return Ok(paiements);
        }

        [HttpGet("site-name/{nomSite}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetBySiteName(string nomSite)
        {
            var paiements = await _vuePaiementsRepository.GetBySiteNameAsync(nomSite);
            return Ok(paiements);
        }

        [HttpGet("type-site/{typeSite}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByTypeSite(string typeSite)
        {
            var paiements = await _vuePaiementsRepository.GetByTypeSiteAsync(typeSite);
            return Ok(paiements);
        }

        // Filtres par �l�ve
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByEtudiant(int idEtudiant)
        {
            var paiements = await _vuePaiementsRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(paiements);
        }

        [HttpGet("Etudiant-reference/{referenceEtudiant}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByEtudiantReference(Guid referenceEtudiant)
        {
            var paiements = await _vuePaiementsRepository.GetByEtudiantReferenceAsync(referenceEtudiant);
            return Ok(paiements);
        }

        [HttpGet("Etudiant-matricule/{matricule}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByEtudiantMatricule(string matricule)
        {
            var paiements = await _vuePaiementsRepository.GetByEtudiantMatriculeAsync(matricule);
            return Ok(paiements);
        }

        [HttpGet("Etudiant-name/{nomEtudiant}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByEtudiantName(string nomEtudiant)
        {
            var paiements = await _vuePaiementsRepository.GetByEtudiantNameAsync(nomEtudiant);
            return Ok(paiements);
        }

        [HttpGet("Etudiant-genre/{genre}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByEtudiantGenre(string genre)
        {
            var paiements = await _vuePaiementsRepository.GetByEtudiantGenreAsync(genre);
            return Ok(paiements);
        }

        [HttpGet("Etudiant-statut/{statut}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByEtudiantStatut(string statut)
        {
            if (!bool.TryParse(statut, out bool statutBool))
            {
                return BadRequest("Le param�tre statut doit �tre 'true' ou 'false'");
            }
            
            var paiements = await _vuePaiementsRepository.GetByEtudiantStatutAsync(statutBool);
            return Ok(paiements);
        }

        // Filtres par Promotion
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByPromotion(int idPromotion)
        {
            var paiements = await _vuePaiementsRepository.GetByPromotionAsync(idPromotion);
            return Ok(paiements);
        }

        [HttpGet("Promotion-name/{nomPromotion}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByPromotionName(string nomPromotion)
        {
            var paiements = await _vuePaiementsRepository.GetByPromotionNameAsync(nomPromotion);
            return Ok(paiements);
        }

        // Filtres par Departement
        [HttpGet("Departement/{idDepartement}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByDepartement(int idDepartement)
        {
            var paiements = await _vuePaiementsRepository.GetByDepartementAsync(idDepartement);
            return Ok(paiements);
        }

        [HttpGet("Departement-name/{nomDepartement}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByDepartementName(string nomDepartement)
        {
            var paiements = await _vuePaiementsRepository.GetByDepartementNameAsync(nomDepartement);
            return Ok(paiements);
        }

        // Filtres par Faculte
        [HttpGet("Faculte/{idFaculte}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByFaculte(int idFaculte)
        {
            var paiements = await _vuePaiementsRepository.GetByFaculteAsync(idFaculte);
            return Ok(paiements);
        }

        [HttpGet("Faculte-name/{nomFaculte}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByFaculteName(string nomFaculte)
        {
            var paiements = await _vuePaiementsRepository.GetByFaculteNameAsync(nomFaculte);
            return Ok(paiements);
        }

        // Filtres par option
        [HttpGet("option/{idOption}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByOption(int idOption)
        {
            var paiements = await _vuePaiementsRepository.GetByOptionAsync(idOption);
            return Ok(paiements);
        }

        [HttpGet("option-name/{nomOption}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByOptionName(string nomOption)
        {
            var paiements = await _vuePaiementsRepository.GetByOptionNameAsync(nomOption);
            return Ok(paiements);
        }

        // Filtres par tuteur
        [HttpGet("tuteur/{nomTuteur}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByTuteur(string nomTuteur)
        {
            var paiements = await _vuePaiementsRepository.GetByTuteurNameAsync(nomTuteur);
            return Ok(paiements);
        }

        [HttpGet("tuteur-name/{nomTuteur}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByTuteurName(string nomTuteur)
        {
            var paiements = await _vuePaiementsRepository.GetByTuteurNameAsync(nomTuteur);
            return Ok(paiements);
        }

        [HttpGet("tuteur-contact/{contact}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByTuteurContact(string contact)
        {
            var paiements = await _vuePaiementsRepository.GetByTuteurContactAsync(contact);
            return Ok(paiements);
        }

        [HttpGet("tuteur-statut/{statut}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByTuteurStatut(bool statut)
        {
            var paiements = await _vuePaiementsRepository.GetByTuteurStatutAsync(statut);
            return Ok(paiements);
        }

        // Filtres par frais
        [HttpGet("frais/{idFrais}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByFrais(int idFrais)
        {
            var paiements = await _vuePaiementsRepository.GetByFraisAsync(idFrais);
            return Ok(paiements);
        }

        [HttpGet("frais-libelle/{libelleFrais}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByFraisLibelle(string libelleFrais)
        {
            var paiements = await _vuePaiementsRepository.GetByFraisLibelleAsync(libelleFrais);
            return Ok(paiements);
        }

        [HttpGet("frais-montant-range")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByFraisMontantRange(
            [FromQuery] double minMontant,
            [FromQuery] double maxMontant)
        {
            var paiements = await _vuePaiementsRepository.GetByFraisMontantRangeAsync(minMontant, maxMontant);
            return Ok(paiements);
        }

        // Filtres par paiement
        [HttpGet("paiement-statut/{statut}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByPaiementStatut(string statut)
        {
            var paiements = await _vuePaiementsRepository.GetByPaiementStatutAsync(statut);
            return Ok(paiements);
        }

        [HttpGet("mode-paiement/{modePaiement}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByModePaiement(string modePaiement)
        {
            var paiements = await _vuePaiementsRepository.GetByModePaiementAsync(modePaiement);
            return Ok(paiements);
        }

        [HttpGet("devise/{devise}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByDevise(string devise)
        {
            var paiements = await _vuePaiementsRepository.GetByDeviseAsync(devise);
            return Ok(paiements);
        }

        [HttpGet("montant-range")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByMontantRange(
            [FromQuery] double minMontant,
            [FromQuery] double maxMontant)
        {
            var paiements = await _vuePaiementsRepository.GetByMontantRangeAsync(minMontant, maxMontant);
            return Ok(paiements);
        }

        [HttpGet("date-paiement-range")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByDatePaiementRange(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var paiements = await _vuePaiementsRepository.GetByDatePaiementRangeAsync(dateDebut, dateFin);
            return Ok(paiements);
        }

        [HttpGet("date-paiement/{datePaiement:datetime}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByDatePaiement(DateTime datePaiement)
        {
            var paiements = await _vuePaiementsRepository.GetByDatePaiementAsync(datePaiement);
            return Ok(paiements);
        }

        [HttpGet("reference-transaction/{referenceTransaction}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByReferenceTransaction(string referenceTransaction)
        {
            var paiements = await _vuePaiementsRepository.GetByReferenceTransactionAsync(referenceTransaction);
            return Ok(paiements);
        }

        // Filtres par localisation
        [HttpGet("province/{province}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByProvince(string province)
        {
            var paiements = await _vuePaiementsRepository.GetByProvinceAsync(province);
            return Ok(paiements);
        }

        [HttpGet("ville/{ville}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByVille(string ville)
        {
            var paiements = await _vuePaiementsRepository.GetByVilleAsync(ville);
            return Ok(paiements);
        }

        [HttpGet("commune/{commune}")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> GetByCommune(string commune)
        {
            var paiements = await _vuePaiementsRepository.GetByCommuneAsync(commune);
            return Ok(paiements);
        }

        // Recherche g�n�rale
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<VuePaiementsFraisParSiteDTO>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Le terme de recherche ne peut pas �tre vide");
            }

            var paiements = await _vuePaiementsRepository.SearchAsync(term);
            return Ok(paiements);
        }

        // Comptages
        [HttpGet("count/site/{idSite}")]
        public async Task<ActionResult<int>> GetCountBySite(int idSite)
        {
            var count = await _vuePaiementsRepository.GetCountBySiteAsync(idSite);
            return Ok(count);
        }

        [HttpGet("count/Promotion/{idPromotion}")]
        public async Task<ActionResult<int>> GetCountByPromotion(int idPromotion)
        {
            var count = await _vuePaiementsRepository.GetCountByPromotionAsync(idPromotion);
            return Ok(count);
        }

        [HttpGet("count/Departement/{idDepartement}")]
        public async Task<ActionResult<int>> GetCountByDepartement(int idDepartement)
        {
            var count = await _vuePaiementsRepository.GetCountByDepartementAsync(idDepartement);
            return Ok(count);
        }

        [HttpGet("count/Faculte/{idFaculte}")]
        public async Task<ActionResult<int>> GetCountByFaculte(int idFaculte)
        {
            var count = await _vuePaiementsRepository.GetCountByFaculteAsync(idFaculte);
            return Ok(count);
        }

        [HttpGet("count/tuteur/{idTuteur}")]
        public async Task<ActionResult<int>> GetCountByTuteur(int idTuteur)
        {
            var count = await _vuePaiementsRepository.GetCountByTuteurAsync(idTuteur);
            return Ok(count);
        }

        [HttpGet("count/frais/{idFrais}")]
        public async Task<ActionResult<int>> GetCountByFrais(int idFrais)
        {
            var count = await _vuePaiementsRepository.GetCountByFraisAsync(idFrais);
            return Ok(count);
        }

        [HttpGet("count/paiement-statut/{statut}")]
        public async Task<ActionResult<int>> GetCountByPaiementStatut(string statut)
        {
            var count = await _vuePaiementsRepository.GetCountByPaiementStatutAsync(statut);
            return Ok(count);
        }

        [HttpGet("count/mode-paiement/{modePaiement}")]
        public async Task<ActionResult<int>> GetCountByModePaiement(string modePaiement)
        {
            var count = await _vuePaiementsRepository.GetCountByModePaiementAsync(modePaiement);
            return Ok(count);
        }

        [HttpGet("count/date-range")]
        public async Task<ActionResult<int>> GetCountByDateRange(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var count = await _vuePaiementsRepository.GetCountByDatePaiementRangeAsync(dateDebut, dateFin);
            return Ok(count);
        }

        // Statistiques
        [HttpGet("stats/total-montant/site/{idSite}")]
        public async Task<ActionResult<double>> GetTotalMontantBySite(int idSite)
        {
            var total = await _vuePaiementsRepository.GetTotalMontantBySiteAsync(idSite);
            return Ok(total);
        }

        [HttpGet("stats/total-montant/date-range")]
        public async Task<ActionResult<double>> GetTotalMontantByDateRange(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var total = await _vuePaiementsRepository.GetTotalMontantByDateRangeAsync(dateDebut, dateFin);
            return Ok(total);
        }

        [HttpGet("stats/total-montant/paiement-statut/{statut}")]
        public async Task<ActionResult<double>> GetTotalMontantByPaiementStatut(string statut)
        {
            var total = await _vuePaiementsRepository.GetTotalMontantByPaiementStatutAsync(statut);
            return Ok(total);
        }

        [HttpGet("stats/total-montant/mode-paiement/{modePaiement}")]
        public async Task<ActionResult<double>> GetTotalMontantByModePaiement(string modePaiement)
        {
            var total = await _vuePaiementsRepository.GetTotalMontantByModePaiementAsync(modePaiement);
            return Ok(total);
        }
    }
}
