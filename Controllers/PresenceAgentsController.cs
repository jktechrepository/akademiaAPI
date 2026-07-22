using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    /// <summary>
    /// Contrôleur pour la gestion du pointage de présence du personnel (Enseignants et Agents)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PresenceAgentsController : ControllerBase
    {
        private readonly IPresenceAgentsRepository _presenceRepository;
        private readonly ILogger<PresenceAgentsController> _logger;

        public PresenceAgentsController(
            IPresenceAgentsRepository presenceRepository,
            ILogger<PresenceAgentsController> logger)
        {
            _presenceRepository = presenceRepository;
            _logger = logger;
        }

        #region CRUD DE BASE

        /// <summary>
        /// Récupère toutes les présences
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresences()
        {
            try
            {
                var presences = await _presenceRepository.GetAllAsync();
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des présences");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère une présence par son ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<PresenceAgents>> GetPresence(int id)
        {
            try
            {
                var presence = await _presenceRepository.GetByIdAsync(id);

                if (presence == null)
                {
                    return NotFound(new { message = $"Présence avec ID {id} introuvable" });
                }

                return Ok(presence);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de la présence {id}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Crée manuellement une présence
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<PresenceAgents>> CreatePresence([FromBody] PresenceAgents presence)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdPresence = await _presenceRepository.CreateAsync(presence);

                return CreatedAtAction(
                    nameof(GetPresence),
                    new { id = createdPresence.IdPresenceAgents },
                    createdPresence);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de la présence");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Met à jour une présence
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<PresenceAgents>> UpdatePresence(int id, [FromBody] PresenceAgents presence)
        {
            try
            {
                if (id != presence.IdPresenceAgents)
                {
                    return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID de la présence" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var updatedPresence = await _presenceRepository.UpdateAsync(presence);

                return Ok(updatedPresence);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour de la présence {id}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Supprime (désactive) une présence
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePresence(int id)
        {
            try
            {
                var result = await _presenceRepository.DeleteAsync(id);

                if (!result)
                {
                    return NotFound(new { message = $"Présence avec ID {id} introuvable" });
                }

                return Ok(new { message = $"Présence {id} supprimée avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de la présence {id}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region POINTAGE

        /// <summary>
        /// Pointer l'arrivée d'un personnel (Enseignant ou Agent)
        /// </summary>
        [HttpPost("pointer-arrivee")]
        public async Task<ActionResult<PresenceAgents>> PointerArrivee([FromBody] PointerArriveeRequest request)
        {
            try
            {
                // Validation
                if (request.IdEnseignant == null && request.IdAgent == null)
                {
                    return BadRequest(new { message = "Vous devez fournir soit IdEnseignant soit IdAgent" });
                }

                if (request.IdEnseignant != null && request.IdAgent != null)
                {
                    return BadRequest(new { message = "Vous ne pouvez pas fournir à la fois IdEnseignant et IdAgent" });
                }

                var typePersonnel = request.IdEnseignant != null ? "Enseignant" : "Agent";

                // Vérifier si déjà pointé
                var idPersonnel = request.IdEnseignant ?? request.IdAgent.Value;
                var dejaPointe = await _presenceRepository.HasPointeAujourdhui(idPersonnel, typePersonnel);

                if (dejaPointe)
                {
                    return BadRequest(new { message = "Vous avez déjà pointé votre arrivée aujourd'hui" });
                }

                // Pointer
                var presence = await _presenceRepository.PointerArriveeAsync(
                    request.IdEnseignant,
                    request.IdAgent,
                    typePersonnel,
                    request.DatePresence ?? DateTime.Now,
                    request.HeureArrivee,
                    request.ModePointage ?? "Manuel",
                    request.IdSite,
                    request.Longitude,
                    request.Latitude);

                return CreatedAtAction(
                    nameof(GetPresence),
                    new { id = presence.IdPresenceAgents },
                    new
                    {
                        message = "✅ Arrivée pointée avec succès",
                        presence = presence
                    });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du pointage d'arrivée");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Pointer le départ d'un personnel
        /// </summary>
        [HttpPost("pointer-depart/{idPresence}")]
        public async Task<ActionResult<PresenceAgents>> PointerDepart(int idPresence, [FromBody] PointerDepartRequest request)
        {
            try
            {
                var presence = await _presenceRepository.PointerDepartAsync(idPresence, request.HeureDepart);

                return Ok(new
                {
                    message = "✅ Départ pointé avec succès",
                    presence = presence,
                    minutesTravaillees = presence.MinutesTravaillees,
                    heuresTravaillees = presence.MinutesTravaillees.HasValue 
                        ? Math.Round(presence.MinutesTravaillees.Value / 60.0, 2) 
                        : 0
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du pointage de départ");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Pointer via badge (arrivée ou départ)
        /// </summary>
        [HttpPost("pointer-badge")]
        public async Task<ActionResult<PresenceAgents>> PointerBadge([FromBody] PointerBadgeRequest request)
        {
            try
            {
                var presence = await _presenceRepository.PointerBadgeAsync(
                    request.NumeroBadge,
                    request.DatePresence ?? DateTime.Now,
                    request.Heure,
                    request.TypePointage, // "Arrivee" ou "Depart"
                    request.IdSite);

                var message = request.TypePointage == "Arrivee" 
                    ? "✅ Arrivée pointée avec succès via badge"
                    : "✅ Départ pointé avec succès via badge";

                return Ok(new { message = message, presence = presence });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du pointage badge");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RECHERCHES PAR PERSONNEL

        /// <summary>
        /// Récupère les présences d'un enseignant
        /// </summary>
        [HttpGet("enseignant/{idEnseignant}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesByEnseignant(int idEnseignant)
        {
            try
            {
                var presences = await _presenceRepository.GetByEnseignantAsync(idEnseignant);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences de l'enseignant {idEnseignant}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les présences d'un agent
        /// </summary>
        [HttpGet("agent/{idAgent}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesByAgent(int idAgent)
        {
            try
            {
                var presences = await _presenceRepository.GetByAgentAsync(idAgent);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences de l'agent {idAgent}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RECHERCHES PAR DATE

        /// <summary>
        /// Récupère les présences d'une date spécifique
        /// </summary>
        [HttpGet("date/{date}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesByDate(DateTime date)
        {
            try
            {
                var presences = await _presenceRepository.GetByDateAsync(date);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences du {date:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les présences entre deux dates
        /// </summary>
        [HttpGet("date-range")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesByDateRange(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            try
            {
                var presences = await _presenceRepository.GetByDateRangeAsync(dateDebut, dateFin);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences du {dateDebut:yyyy-MM-dd} au {dateFin:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les présences d'un mois spécifique
        /// </summary>
        [HttpGet("mois/{annee}/{mois}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesByMonth(int annee, int mois)
        {
            try
            {
                var presences = await _presenceRepository.GetByMonthAsync(mois, annee);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences de {mois}/{annee}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RECHERCHES PAR SITE

        /// <summary>
        /// Récupère les présences d'un site
        /// </summary>
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesBySite(int idSite)
        {
            try
            {
                var presences = await _presenceRepository.GetBySiteAsync(idSite);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences du site {idSite}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les présences d'un site pour une date donnée
        /// </summary>
        [HttpGet("site/{idSite}/date/{date}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesBySiteAndDate(int idSite, DateTime date)
        {
            try
            {
                var presences = await _presenceRepository.GetBySiteAndDateAsync(idSite, date);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présences du site {idSite} pour le {date:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RECHERCHES PAR STATUT

        /// <summary>
        /// Récupère les personnels présents d'une date
        /// </summary>
        [HttpGet("presents/{date}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresents(DateTime date, [FromQuery] int? idSite = null)
        {
            try
            {
                var presences = await _presenceRepository.GetPresentsAsync(date, idSite);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des présents du {date:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les personnels absents d'une date
        /// </summary>
        [HttpGet("absents/{date}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetAbsents(DateTime date, [FromQuery] int? idSite = null)
        {
            try
            {
                var presences = await _presenceRepository.GetAbsentsAsync(date, idSite);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des absents du {date:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les personnels en retard d'une date
        /// </summary>
        [HttpGet("retards/{date}")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetRetards(DateTime date, [FromQuery] int? idSite = null)
        {
            try
            {
                var presences = await _presenceRepository.GetRetardsAsync(date, idSite);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des retards du {date:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region VALIDATION

        /// <summary>
        /// Valider une présence
        /// </summary>
        [HttpPost("valider/{idPresence}")]
        public async Task<ActionResult<PresenceAgents>> ValiderPresence(
            int idPresence, 
            [FromBody] ValidationRequest request)
        {
            try
            {
                var presence = await _presenceRepository.ValiderPresenceAsync(
                    idPresence, 
                    request.IdValidateur, 
                    request.Commentaire);

                return Ok(new
                {
                    message = "✅ Présence validée avec succès",
                    presence = presence
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la validation de la présence {idPresence}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Rejeter une présence
        /// </summary>
        [HttpPost("rejeter/{idPresence}")]
        public async Task<ActionResult<PresenceAgents>> RejeterPresence(
            int idPresence, 
            [FromBody] ValidationRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Commentaire))
                {
                    return BadRequest(new { message = "Le motif du rejet est requis" });
                }

                var presence = await _presenceRepository.RejeterPresenceAsync(
                    idPresence, 
                    request.IdValidateur, 
                    request.Commentaire);

                return Ok(new
                {
                    message = "❌ Présence rejetée",
                    presence = presence
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors du rejet de la présence {idPresence}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les présences non validées
        /// </summary>
        [HttpGet("non-validees")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetPresencesNonValidees()
        {
            try
            {
                var presences = await _presenceRepository.GetPresencesNonValideesAsync();
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des présences non validées");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region JUSTIFICATION

        /// <summary>
        /// Justifier une absence
        /// </summary>
        [HttpPost("justifier/{idPresence}")]
        public async Task<ActionResult<PresenceAgents>> JustifierAbsence(
            int idPresence, 
            [FromBody] JustificationRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Motif))
                {
                    return BadRequest(new { message = "Le motif est requis" });
                }

                var presence = await _presenceRepository.JustifierAbsenceAsync(
                    idPresence, 
                    request.Motif, 
                    request.DocumentJustificatifUrl);

                return Ok(new
                {
                    message = "✅ Absence justifiée avec succès",
                    presence = presence
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la justification de l'absence {idPresence}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les absences non justifiées
        /// </summary>
        [HttpGet("absences-non-justifiees")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetAbsencesNonJustifiees(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            try
            {
                var presences = await _presenceRepository.GetAbsencesNonJustifieesAsync(dateDebut, dateFin);
                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des absences non justifiées");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region STATISTIQUES

        /// <summary>
        /// Statistiques d'un jour spécifique
        /// </summary>
        [HttpGet("statistiques/jour/{date}")]
        public async Task<ActionResult> GetStatistiquesJour(DateTime date, [FromQuery] int? idSite = null)
        {
            try
            {
                var stats = await _presenceRepository.GetStatistiquesJourAsync(date, idSite);
                var total = stats.Values.Sum();

                return Ok(new
                {
                    date = date.ToString("yyyy-MM-dd"),
                    idSite = idSite,
                    total = total,
                    statistiques = stats
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des statistiques du {date:yyyy-MM-dd}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Statistiques d'un mois
        /// </summary>
        [HttpGet("statistiques/mois/{annee}/{mois}")]
        public async Task<ActionResult> GetStatistiquesMois(int annee, int mois, [FromQuery] int? idSite = null)
        {
            try
            {
                var stats = await _presenceRepository.GetStatistiquesMoisAsync(mois, annee, idSite);
                var total = stats.Values.Sum();

                return Ok(new
                {
                    mois = mois,
                    annee = annee,
                    idSite = idSite,
                    total = total,
                    statistiques = stats
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des statistiques de {mois}/{annee}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Statistiques d'un personnel sur une période
        /// </summary>
        [HttpGet("statistiques/personnel")]
        public async Task<ActionResult> GetStatistiquesPersonnel(
            [FromQuery] int idPersonnel,
            [FromQuery] string typePersonnel,
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin)
        {
            try
            {
                if (typePersonnel != "Enseignant" && typePersonnel != "Agent")
                {
                    return BadRequest(new { message = "TypePersonnel doit être 'Enseignant' ou 'Agent'" });
                }

                var stats = await _presenceRepository.GetStatistiquesPersonnelAsync(
                    idPersonnel, 
                    typePersonnel, 
                    dateDebut, 
                    dateFin);

                return Ok(new
                {
                    idPersonnel = idPersonnel,
                    typePersonnel = typePersonnel,
                    periode = new { debut = dateDebut.ToString("yyyy-MM-dd"), fin = dateFin.ToString("yyyy-MM-dd") },
                    statistiques = stats
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques du personnel");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RAPPORTS

        /// <summary>
        /// Rapport mensuel d'un personnel
        /// </summary>
        [HttpGet("rapport/mensuel")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetRapportMensuel(
            [FromQuery] int idPersonnel,
            [FromQuery] string typePersonnel,
            [FromQuery] int mois,
            [FromQuery] int annee)
        {
            try
            {
                var presences = await _presenceRepository.GetRapportMensuelAsync(
                    idPersonnel, 
                    typePersonnel, 
                    mois, 
                    annee);

                return Ok(new
                {
                    idPersonnel = idPersonnel,
                    typePersonnel = typePersonnel,
                    mois = mois,
                    annee = annee,
                    totalJours = presences.Count(),
                    presences = presences
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la génération du rapport mensuel");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Rapport des retards sur une période
        /// </summary>
        [HttpGet("rapport/retards")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetRapportRetards(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin,
            [FromQuery] int? idSite = null)
        {
            try
            {
                var retards = await _presenceRepository.GetRapportRetardsAsync(dateDebut, dateFin, idSite);

                return Ok(new
                {
                    periode = new { debut = dateDebut.ToString("yyyy-MM-dd"), fin = dateFin.ToString("yyyy-MM-dd") },
                    idSite = idSite,
                    totalRetards = retards.Count(),
                    retards = retards
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la génération du rapport des retards");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Rapport des absences sur une période
        /// </summary>
        [HttpGet("rapport/absences")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> GetRapportAbsences(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin,
            [FromQuery] int? idSite = null)
        {
            try
            {
                var absences = await _presenceRepository.GetRapportAbsencesAsync(dateDebut, dateFin, idSite);

                return Ok(new
                {
                    periode = new { debut = dateDebut.ToString("yyyy-MM-dd"), fin = dateFin.ToString("yyyy-MM-dd") },
                    idSite = idSite,
                    totalAbsences = absences.Count(),
                    absences = absences
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la génération du rapport des absences");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Rapport d'assiduité sur une période
        /// </summary>
        [HttpGet("rapport/assiduite")]
        public async Task<ActionResult> GetRapportAssiduite(
            [FromQuery] DateTime dateDebut,
            [FromQuery] DateTime dateFin,
            [FromQuery] int? idSite = null)
        {
            try
            {
                var rapport = await _presenceRepository.GetRapportAssiduiteAsync(dateDebut, dateFin, idSite);

                return Ok(new
                {
                    periode = new { debut = dateDebut.ToString("yyyy-MM-dd"), fin = dateFin.ToString("yyyy-MM-dd") },
                    idSite = idSite,
                    totalPersonnels = rapport.Count,
                    rapport = rapport
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la génération du rapport d'assiduité");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RECHERCHE

        /// <summary>
        /// Recherche avancée de présences
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<PresenceAgents>>> SearchPresences(
            [FromQuery] string searchTerm,
            [FromQuery] DateTime? dateDebut = null,
            [FromQuery] DateTime? dateFin = null,
            [FromQuery] int? idSite = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(new { message = "Le terme de recherche est requis" });
                }

                var presences = await _presenceRepository.SearchAsync(searchTerm, dateDebut, dateFin, idSite);

                return Ok(presences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la recherche de présences avec le terme '{searchTerm}'");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion
    }

    #region DTOs de requête

    public class PointerArriveeRequest
    {
        public int? IdEnseignant { get; set; }
        public int? IdAgent { get; set; }
        public DateTime? DatePresence { get; set; }
        public TimeSpan HeureArrivee { get; set; }
        public string? ModePointage { get; set; }
        public int? IdSite { get; set; }
        public string? Longitude { get; set; }
        public string? Latitude { get; set; }
    }

    public class PointerDepartRequest
    {
        public TimeSpan HeureDepart { get; set; }
    }

    public class PointerBadgeRequest
    {
        public string NumeroBadge { get; set; }
        public DateTime? DatePresence { get; set; }
        public TimeSpan Heure { get; set; }
        public string TypePointage { get; set; } // "Arrivee" ou "Depart"
        public int? IdSite { get; set; }
    }

    public class ValidationRequest
    {
        public int IdValidateur { get; set; }
        public string? Commentaire { get; set; }
    }

    public class JustificationRequest
    {
        public string Motif { get; set; }
        public string? DocumentJustificatifUrl { get; set; }
    }

    #endregion
}

