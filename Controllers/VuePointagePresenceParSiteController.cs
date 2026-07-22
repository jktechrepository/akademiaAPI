using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VuePointagePresenceParSiteController : ControllerBase
    {
        private readonly IVuePointagePresenceParSiteRepository _vuePointageRepository;

        public VuePointagePresenceParSiteController(IVuePointagePresenceParSiteRepository vuePointageRepository)
        {
            _vuePointageRepository = vuePointageRepository;
        }

        // GET: api/VuePointagePresenceParSite
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetAll()
        {
            var pointages = await _vuePointageRepository.GetAllAsync();
            return Ok(pointages);
        }

        // GET: api/VuePointagePresenceParSite/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VuePointagePresenceParSiteDTO>> GetById(int id)
        {
            var pointage = await _vuePointageRepository.GetByIdAsync(id);
            if (pointage == null)
            {
                return NotFound($"Aucun pointage trouv� avec l'ID {id}");
            }
            return Ok(pointage);
        }

        // Filtres par �cole
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetBySite(int idSite)
        {
            var pointages = await _vuePointageRepository.GetBySiteAsync(idSite);
            return Ok(pointages);
        }

        [HttpGet("site-name/{nomSite}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetBySiteName(string nomSite)
        {
            var pointages = await _vuePointageRepository.GetBySiteNameAsync(nomSite);
            return Ok(pointages);
        }

        [HttpGet("type-site/{typeSite}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByTypeSite(string typeSite)
        {
            var pointages = await _vuePointageRepository.GetByTypeSiteAsync(typeSite);
            return Ok(pointages);
        }

        // Filtres par �l�ve
        [HttpGet("Etudiant/{idEtudiant}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByEtudiant(int idEtudiant)
        {
            var pointages = await _vuePointageRepository.GetByEtudiantAsync(idEtudiant);
            return Ok(pointages);
        }

        [HttpGet("Etudiant-reference/{referenceEtudiant}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByEtudiantReference(Guid referenceEtudiant)
        {
            var pointages = await _vuePointageRepository.GetByEtudiantReferenceAsync(referenceEtudiant);
            return Ok(pointages);
        }

        [HttpGet("Etudiant-matricule/{matricule}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByEtudiantMatricule(string matricule)
        {
            var pointages = await _vuePointageRepository.GetByEtudiantMatriculeAsync(matricule);
            return Ok(pointages);
        }

        [HttpGet("Etudiant-name/{nomEtudiant}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByEtudiantName(string nomEtudiant)
        {
            var pointages = await _vuePointageRepository.GetByEtudiantNameAsync(nomEtudiant);
            return Ok(pointages);
        }

        [HttpGet("Etudiant-genre/{genre}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByEtudiantGenre(string genre)
        {
            var pointages = await _vuePointageRepository.GetByEtudiantGenreAsync(genre);
            return Ok(pointages);
        }

        [HttpGet("Etudiant-statut/{statut}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByEtudiantStatut(string statut)
        {
            if (!bool.TryParse(statut, out bool statutBool))
            {
                return BadRequest("Le param�tre statut doit �tre 'true' ou 'false'");
            }
            
            var pointages = await _vuePointageRepository.GetByEtudiantStatutAsync(statutBool);
            return Ok(pointages);
        }

        // Filtres par Promotion
        [HttpGet("Promotion/{idPromotion}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByPromotion(int idPromotion)
        {
            var pointages = await _vuePointageRepository.GetByPromotionAsync(idPromotion);
            return Ok(pointages);
        }

        [HttpGet("Promotion-name/{nomPromotion}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByPromotionName(string nomPromotion)
        {
            var pointages = await _vuePointageRepository.GetByPromotionNameAsync(nomPromotion);
            return Ok(pointages);
        }

        // Filtres par Departement
        [HttpGet("Departement/{idDepartement}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByDepartement(int idDepartement)
        {
            var pointages = await _vuePointageRepository.GetByDepartementAsync(idDepartement);
            return Ok(pointages);
        }

        [HttpGet("Departement-name/{nomDepartement}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByDepartementName(string nomDepartement)
        {
            var pointages = await _vuePointageRepository.GetByDepartementNameAsync(nomDepartement);
            return Ok(pointages);
        }

        // Filtres par Faculte
        [HttpGet("Faculte/{idFaculte}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByFaculte(int idFaculte)
        {
            var pointages = await _vuePointageRepository.GetByFaculteAsync(idFaculte);
            return Ok(pointages);
        }

        [HttpGet("Faculte-name/{nomFaculte}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByFaculteName(string nomFaculte)
        {
            var pointages = await _vuePointageRepository.GetByFaculteNameAsync(nomFaculte);
            return Ok(pointages);
        }

        // Filtres par option
        [HttpGet("option/{idOption}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByOption(int idOption)
        {
            var pointages = await _vuePointageRepository.GetByOptionAsync(idOption);
            return Ok(pointages);
        }

        [HttpGet("option-name/{nomOption}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByOptionName(string nomOption)
        {
            var pointages = await _vuePointageRepository.GetByOptionNameAsync(nomOption);
            return Ok(pointages);
        }

        // Filtres par tuteur
        [HttpGet("tuteur/{nomTuteur}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByTuteur(string nomTuteur)
        {
            var pointages = await _vuePointageRepository.GetByTuteurNameAsync(nomTuteur);
            return Ok(pointages);
        }

        [HttpGet("tuteur-name/{nomTuteur}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByTuteurName(string nomTuteur)
        {
            var pointages = await _vuePointageRepository.GetByTuteurNameAsync(nomTuteur);
            return Ok(pointages);
        }

        [HttpGet("tuteur-contact/{contact}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByTuteurContact(string contact)
        {
            var pointages = await _vuePointageRepository.GetByTuteurContactAsync(contact);
            return Ok(pointages);
        }

        [HttpGet("tuteur-statut/{statut}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByTuteurStatut(bool statut)
        {
            var pointages = await _vuePointageRepository.GetByTuteurStatutAsync(statut);
            return Ok(pointages);
        }

        // Filtres par horaire/vacation
        [HttpGet("vacation/{IdHoraire}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByVacation(int IdHoraire)
        {
            var pointages = await _vuePointageRepository.GetByVacationAsync(IdHoraire);
            return Ok(pointages);
        }

        [HttpGet("vacation-name/{nomVacation}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByVacationName(string nomVacation)
        {
            var pointages = await _vuePointageRepository.GetByVacationNameAsync(nomVacation);
            return Ok(pointages);
        }

        // Filtres par pr�sence
        [HttpGet("presence-statut/{statut}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByPresenceStatut(string statut)
        {
            var pointages = await _vuePointageRepository.GetByPresenceStatutAsync(statut);
            return Ok(pointages);
        }

        [HttpGet("date-du-jour/{dateDuJour:datetime}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByDateDuJour(DateTime dateDuJour)
        {
            var pointages = await _vuePointageRepository.GetByDateDuJourAsync(dateDuJour);
            return Ok(pointages);
        }

        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByDateRange(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var pointages = await _vuePointageRepository.GetByDateRangeAsync(dateDebut, dateFin);
            return Ok(pointages);
        }

        [HttpGet("heure-arrivee-range")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByHeureArriveeRange(
            [FromQuery] TimeSpan heureDebut,
            [FromQuery] TimeSpan heureFin)
        {
            var pointages = await _vuePointageRepository.GetByHeureArriveeRangeAsync(heureDebut, heureFin);
            return Ok(pointages);
        }

        [HttpGet("heure-depart-range")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByHeureDepartRange(
            [FromQuery] TimeSpan heureDebut,
            [FromQuery] TimeSpan heureFin)
        {
            var pointages = await _vuePointageRepository.GetByHeureDepartRangeAsync(heureDebut, heureFin);
            return Ok(pointages);
        }

        [HttpGet("retard")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByRetard(
            [FromQuery] TimeSpan heureLimite)
        {
            var pointages = await _vuePointageRepository.GetByRetardAsync(heureLimite);
            return Ok(pointages);
        }

        [HttpGet("absence")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByAbsence()
        {
            var pointages = await _vuePointageRepository.GetByAbsenceAsync();
            return Ok(pointages);
        }

        [HttpGet("presence")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByPresence()
        {
            var pointages = await _vuePointageRepository.GetByPresenceAsync();
            return Ok(pointages);
        }

        // Filtres par localisation
        [HttpGet("province/{province}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByProvince(string province)
        {
            var pointages = await _vuePointageRepository.GetByProvinceAsync(province);
            return Ok(pointages);
        }

        [HttpGet("ville/{ville}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByVille(string ville)
        {
            var pointages = await _vuePointageRepository.GetByVilleAsync(ville);
            return Ok(pointages);
        }

        [HttpGet("commune/{commune}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByCommune(string commune)
        {
            var pointages = await _vuePointageRepository.GetByCommuneAsync(commune);
            return Ok(pointages);
        }

        [HttpGet("localisation-range")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetByLocalisationRange(
            [FromQuery] string latMin,
            [FromQuery] string latMax,
            [FromQuery] string longMin,
            [FromQuery] string longMax)
        {
            var pointages = await _vuePointageRepository.GetByLocalisationRangeAsync(latMin, latMax, longMin, longMax);
            return Ok(pointages);
        }

        // Recherche g�n�rale
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest("Le terme de recherche ne peut pas �tre vide");
            }

            var pointages = await _vuePointageRepository.SearchAsync(term);
            return Ok(pointages);
        }

        // Comptages
        [HttpGet("count/site/{idSite}")]
        public async Task<ActionResult<int>> GetCountBySite(int idSite)
        {
            var count = await _vuePointageRepository.GetCountBySiteAsync(idSite);
            return Ok(count);
        }

        [HttpGet("count/Promotion/{idPromotion}")]
        public async Task<ActionResult<int>> GetCountByPromotion(int idPromotion)
        {
            var count = await _vuePointageRepository.GetCountByPromotionAsync(idPromotion);
            return Ok(count);
        }

        [HttpGet("count/Departement/{idDepartement}")]
        public async Task<ActionResult<int>> GetCountByDepartement(int idDepartement)
        {
            var count = await _vuePointageRepository.GetCountByDepartementAsync(idDepartement);
            return Ok(count);
        }

        [HttpGet("count/Faculte/{idFaculte}")]
        public async Task<ActionResult<int>> GetCountByFaculte(int idFaculte)
        {
            var count = await _vuePointageRepository.GetCountByFaculteAsync(idFaculte);
            return Ok(count);
        }

        [HttpGet("count/tuteur/{idTuteur}")]
        public async Task<ActionResult<int>> GetCountByTuteur(int idTuteur)
        {
            var count = await _vuePointageRepository.GetCountByTuteurAsync(idTuteur);
            return Ok(count);
        }

        [HttpGet("count/vacation/{IdHoraire}")]
        public async Task<ActionResult<int>> GetCountByVacation(int IdHoraire)
        {
            var count = await _vuePointageRepository.GetCountByVacationAsync(IdHoraire);
            return Ok(count);
        }

        [HttpGet("count/presence-statut/{statut}")]
        public async Task<ActionResult<int>> GetCountByPresenceStatut(string statut)
        {
            var count = await _vuePointageRepository.GetCountByPresenceStatutAsync(statut);
            return Ok(count);
        }

        [HttpGet("count/date-range")]
        public async Task<ActionResult<int>> GetCountByDateRange(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var count = await _vuePointageRepository.GetCountByDateRangeAsync(dateDebut, dateFin);
            return Ok(count);
        }

        [HttpGet("count/date-du-jour/{dateDuJour:datetime}")]
        public async Task<ActionResult<int>> GetCountByDateDuJour(DateTime dateDuJour)
        {
            var count = await _vuePointageRepository.GetCountByDateDuJourAsync(dateDuJour);
            return Ok(count);
        }

        // Statistiques de pr�sence
        [HttpGet("stats/count-presence/site/{idSite}")]
        public async Task<ActionResult<int>> GetCountPresenceBySite(
            int idSite,
            [FromQuery] DateTime dateDuJour)
        {
            var count = await _vuePointageRepository.GetCountPresenceBySiteAsync(idSite, dateDuJour);
            return Ok(count);
        }

        [HttpGet("stats/count-absence/site/{idSite}")]
        public async Task<ActionResult<int>> GetCountAbsenceBySite(
            int idSite,
            [FromQuery] DateTime dateDuJour)
        {
            var count = await _vuePointageRepository.GetCountAbsenceBySiteAsync(idSite, dateDuJour);
            return Ok(count);
        }

        [HttpGet("stats/count-retard/site/{idSite}")]
        public async Task<ActionResult<int>> GetCountRetardBySite(
            int idSite,
            [FromQuery] DateTime dateDuJour)
        {
            var count = await _vuePointageRepository.GetCountRetardBySiteAsync(idSite, dateDuJour);
            return Ok(count);
        }

        [HttpGet("stats/taux-presence/site/{idSite}")]
        public async Task<ActionResult<double>> GetTauxPresenceBySite(
            int idSite,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var taux = await _vuePointageRepository.GetTauxPresenceBySiteAsync(idSite, dateDebut, dateFin);
            return Ok(taux);
        }

        [HttpGet("stats/taux-presence/Promotion/{idPromotion}")]
        public async Task<ActionResult<double>> GetTauxPresenceByPromotion(
            int idPromotion,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var taux = await _vuePointageRepository.GetTauxPresenceByPromotionAsync(idPromotion, dateDebut, dateFin);
            return Ok(taux);
        }

        [HttpGet("stats/taux-presence/Etudiant/{idEtudiant}")]
        public async Task<ActionResult<double>> GetTauxPresenceByEtudiant(
            int idEtudiant,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var taux = await _vuePointageRepository.GetTauxPresenceByEtudiantAsync(idEtudiant, dateDebut, dateFin);
            return Ok(taux);
        }

        // Statistiques temporelles
        [HttpGet("stats/moyenne-heure-arrivee/site/{idSite}")]
        public async Task<ActionResult<TimeSpan>> GetMoyenneHeureArriveeBySite(
            int idSite,
            [FromQuery] DateTime dateDuJour)
        {
            var moyenne = await _vuePointageRepository.GetMoyenneHeureArriveeBySiteAsync(idSite, dateDuJour);
            return Ok(moyenne);
        }

        [HttpGet("stats/moyenne-heure-depart/site/{idSite}")]
        public async Task<ActionResult<TimeSpan>> GetMoyenneHeureDepartBySite(
            int idSite,
            [FromQuery] DateTime dateDuJour)
        {
            var moyenne = await _vuePointageRepository.GetMoyenneHeureDepartBySiteAsync(idSite, dateDuJour);
            return Ok(moyenne);
        }

        [HttpGet("stats/moyenne-heure-arrivee/Promotion/{idPromotion}")]
        public async Task<ActionResult<TimeSpan>> GetMoyenneHeureArriveeByPromotion(
            int idPromotion,
            [FromQuery] DateTime dateDuJour)
        {
            var moyenne = await _vuePointageRepository.GetMoyenneHeureArriveeByPromotionAsync(idPromotion, dateDuJour);
            return Ok(moyenne);
        }

        [HttpGet("stats/moyenne-heure-depart/Promotion/{idPromotion}")]
        public async Task<ActionResult<TimeSpan>> GetMoyenneHeureDepartByPromotion(
            int idPromotion,
            [FromQuery] DateTime dateDuJour)
        {
            var moyenne = await _vuePointageRepository.GetMoyenneHeureDepartByPromotionAsync(idPromotion, dateDuJour);
            return Ok(moyenne);
        }

        // === NOUVEAUX ENDPOINTS POUR LE SUIVI PARENTAL ===

        // Suivi d�taill� par parent
        [HttpGet("parent/suivi/{contactParent}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetSuiviEnfantByParent(string contactParent)
        {
            var suivi = await _vuePointageRepository.GetSuiviEnfantByParentAsync(contactParent);
            return Ok(suivi);
        }

        [HttpGet("parent/suivi/{contactParent}/date/{date:datetime}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetSuiviEnfantByParentAndDate(string contactParent, DateTime date)
        {
            var suivi = await _vuePointageRepository.GetSuiviEnfantByParentAndDateAsync(contactParent, date);
            return Ok(suivi);
        }

        [HttpGet("parent/suivi/{contactParent}/periode")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetSuiviEnfantByParentAndDateRange(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var suivi = await _vuePointageRepository.GetSuiviEnfantByParentAndDateRangeAsync(contactParent, dateDebut, dateFin);
            return Ok(suivi);
        }

        [HttpGet("parent/retards/{contactParent}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetRetardsEnfantByParent(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var retards = await _vuePointageRepository.GetRetardsEnfantByParentAsync(contactParent, dateDebut, dateFin);
            return Ok(retards);
        }

        [HttpGet("parent/absences/{contactParent}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetAbsencesEnfantByParent(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var absences = await _vuePointageRepository.GetAbsencesEnfantByParentAsync(contactParent, dateDebut, dateFin);
            return Ok(absences);
        }

        [HttpGet("parent/presences/{contactParent}")]
        public async Task<ActionResult<IEnumerable<VuePointagePresenceParSiteDTO>>> GetPresencesEnfantByParent(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var presences = await _vuePointageRepository.GetPresencesEnfantByParentAsync(contactParent, dateDebut, dateFin);
            return Ok(presences);
        }

        // Statistiques hebdomadaires
        [HttpGet("parent/stats/hebdomadaire/{contactParent}")]
        public async Task<ActionResult<object>> GetStatistiquesHebdomadairesEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebutSemaine)
        {
            var stats = await _vuePointageRepository.GetStatistiquesHebdomadairesEnfantAsync(contactParent, dateDebutSemaine);
            return Ok(stats);
        }

        [HttpGet("parent/stats/hebdomadaire/{contactParent}/semaine/{semaine}/annee/{annee}")]
        public async Task<ActionResult<object>> GetStatistiquesHebdomadairesEnfant(
            string contactParent,
            int semaine,
            int annee)
        {
            var stats = await _vuePointageRepository.GetStatistiquesHebdomadairesEnfantAsync(contactParent, semaine, annee);
            return Ok(stats);
        }

        // Statistiques mensuelles
        [HttpGet("parent/stats/mensuel/{contactParent}/mois/{mois}/annee/{annee}")]
        public async Task<ActionResult<object>> GetStatistiquesMensuellesEnfant(
            string contactParent,
            int mois,
            int annee)
        {
            var stats = await _vuePointageRepository.GetStatistiquesMensuellesEnfantAsync(contactParent, mois, annee);
            return Ok(stats);
        }

        [HttpGet("parent/stats/mensuel/{contactParent}/date/{date:datetime}")]
        public async Task<ActionResult<object>> GetStatistiquesMensuellesEnfant(
            string contactParent,
            DateTime date)
        {
            var stats = await _vuePointageRepository.GetStatistiquesMensuellesEnfantAsync(contactParent, date);
            return Ok(stats);
        }

        // Statistiques trimestrielles
        [HttpGet("parent/stats/trimestriel/{contactParent}/trimestre/{trimestre}/annee/{annee}")]
        public async Task<ActionResult<object>> GetStatistiquesTrimestriellesEnfant(
            string contactParent,
            int trimestre,
            int annee)
        {
            var stats = await _vuePointageRepository.GetStatistiquesTrimestriellesEnfantAsync(contactParent, trimestre, annee);
            return Ok(stats);
        }

        [HttpGet("parent/stats/trimestriel/{contactParent}/periode")]
        public async Task<ActionResult<object>> GetStatistiquesTrimestriellesEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var stats = await _vuePointageRepository.GetStatistiquesTrimestriellesEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(stats);
        }

        // Statistiques annuelles
        [HttpGet("parent/stats/annuel/{contactParent}/annee/{annee}")]
        public async Task<ActionResult<object>> GetStatistiquesAnnuellesEnfant(
            string contactParent,
            int annee)
        {
            var stats = await _vuePointageRepository.GetStatistiquesAnnuellesEnfantAsync(contactParent, annee);
            return Ok(stats);
        }

        // Moyennes et tendances
        [HttpGet("parent/moyenne/presence/{contactParent}")]
        public async Task<ActionResult<object>> GetMoyennePresenceEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var moyenne = await _vuePointageRepository.GetMoyennePresenceEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(moyenne);
        }

        [HttpGet("parent/moyenne/heures-arrivee/{contactParent}")]
        public async Task<ActionResult<object>> GetMoyenneHeuresArriveeEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var moyenne = await _vuePointageRepository.GetMoyenneHeuresArriveeEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(moyenne);
        }

        [HttpGet("parent/moyenne/heures-depart/{contactParent}")]
        public async Task<ActionResult<object>> GetMoyenneHeuresDepartEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var moyenne = await _vuePointageRepository.GetMoyenneHeuresDepartEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(moyenne);
        }

        [HttpGet("parent/tendance/{contactParent}")]
        public async Task<ActionResult<object>> GetTendancePresenceEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var tendance = await _vuePointageRepository.GetTendancePresenceEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(tendance);
        }

        // Alertes et notifications
        [HttpGet("parent/alertes/retards/{contactParent}")]
        public async Task<ActionResult<object>> GetAlertesRetardEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var alertes = await _vuePointageRepository.GetAlertesRetardEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(alertes);
        }

        [HttpGet("parent/alertes/absences/{contactParent}")]
        public async Task<ActionResult<object>> GetAlertesAbsenceEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var alertes = await _vuePointageRepository.GetAlertesAbsenceEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(alertes);
        }

        [HttpGet("parent/resume-jour/{contactParent}/date/{date:datetime}")]
        public async Task<ActionResult<object>> GetResumeJourEnfant(
            string contactParent,
            DateTime date)
        {
            var resume = await _vuePointageRepository.GetResumeJourEnfantAsync(contactParent, date);
            return Ok(resume);
        }

        // Comparaisons
        [HttpGet("parent/comparaison/{contactParent}")]
        public async Task<ActionResult<object>> GetComparaisonPresenceEnfant(
            string contactParent,
            [FromQuery] DateTime periode1Debut,
            [FromQuery] DateTime periode1Fin,
            [FromQuery] DateTime periode2Debut,
            [FromQuery] DateTime periode2Fin)
        {
            var comparaison = await _vuePointageRepository.GetComparaisonPresenceEnfantAsync(contactParent, periode1Debut, periode1Fin, periode2Debut, periode2Fin);
            return Ok(comparaison);
        }

        [HttpGet("parent/comparaison-Promotion/{contactParent}")]
        public async Task<ActionResult<object>> GetComparaisonAvecPromotionEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var comparaison = await _vuePointageRepository.GetComparaisonAvecPromotionEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(comparaison);
        }

        // Rapports d�taill�s
        [HttpGet("parent/rapport/complet/{contactParent}")]
        public async Task<ActionResult<object>> GetRapportCompletEnfant(
            string contactParent,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            var rapport = await _vuePointageRepository.GetRapportCompletEnfantAsync(contactParent, dateDebut, dateFin);
            return Ok(rapport);
        }

        [HttpGet("parent/rapport/mensuel/{contactParent}/mois/{mois}/annee/{annee}")]
        public async Task<ActionResult<object>> GetRapportMensuelEnfant(
            string contactParent,
            int mois,
            int annee)
        {
            var rapport = await _vuePointageRepository.GetRapportMensuelEnfantAsync(contactParent, mois, annee);
            return Ok(rapport);
        }

        [HttpGet("parent/rapport/trimestriel/{contactParent}/trimestre/{trimestre}/annee/{annee}")]
        public async Task<ActionResult<object>> GetRapportTrimestrielEnfant(
            string contactParent,
            int trimestre,
            int annee)
        {
            var rapport = await _vuePointageRepository.GetRapportTrimestrielEnfantAsync(contactParent, trimestre, annee);
            return Ok(rapport);
        }

        // Endpoint temporaire pour recr�er la vue
        [HttpPost("recreate-view")]
        public ActionResult RecreateView()
        {
            try
            {
                _vuePointageRepository.RecreateView();
                return Ok(new { message = "Vue recr��e avec succ�s" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
