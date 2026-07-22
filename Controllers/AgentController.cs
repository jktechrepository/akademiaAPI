using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Controllers
{
    /// <summary>
    /// Contrôleur pour la gestion des Agents (personnel administratif, technique, sécurité, etc.)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AgentController : ControllerBase
    {
        private readonly IAgentRepository _agentRepository;
        private readonly akademiaDbContext _context;
        private readonly ILogger<AgentController> _logger;

        public AgentController(
            IAgentRepository agentRepository,
            akademiaDbContext context,
            ILogger<AgentController> logger)
        {
            _agentRepository = agentRepository;
            _context = context;
            _logger = logger;
        }

        #region CRUD DE BASE

        /// <summary>
        /// Récupère tous les agents
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgents()
        {
            try
            {
                var agents = await _agentRepository.GetAllAsync();
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des agents");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère tous les agents avec leurs comptes utilisateur
        /// </summary>
        [HttpGet("with-accounts")]
        public async Task<ActionResult<IEnumerable<object>>> GetAgentsWithAccounts()
        {
            try
            {
                var agents = await _agentRepository.GetAllAsync();
                var response = new List<object>();

                foreach (var agent in agents)
                {
                    // Récupérer le compte utilisateur associé
                    var utilisateur = await _context.Utilisateurs
                        .Include(u => u.Role)
                        .Where(u => (u.Email == agent.Email && !string.IsNullOrEmpty(agent.Email)) ||
                                   (agent.Matricule != null && u.DefaultUsername.Contains(agent.Matricule.ToLower())))
                        .Where(u => u.Role.Nom == "Agent")
                        .OrderByDescending(u => u.DateCreation)
                        .FirstOrDefaultAsync();

                    response.Add(new
                    {
                        agent = agent,
                        compteUtilisateur = utilisateur != null ? new
                        {
                            idUtilisateur = utilisateur.IdUtilisateur,
                            idAgent = utilisateur.IdAgent,
                            email = utilisateur.Email,
                            telephone = utilisateur.Telephone,
                            defaultUsername = utilisateur.DefaultUsername,
                            nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                            role = "Agent",
                            statutConnexion = utilisateur.Statut,
                            dateCreation = utilisateur.DateCreation,
                            doitChangerMotDePasse = utilisateur.DoitChangerMotDePasse
                        } : null
                    });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des agents avec comptes");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère un agent par son ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<Agent>> GetAgent(int id)
        {
            try
            {
                var agent = await _agentRepository.GetByIdAsync(id);

                if (agent == null)
                {
                    return NotFound(new { message = $"Agent avec ID {id} introuvable" });
                }

                // Récupérer le compte utilisateur associé
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => (u.Email == agent.Email && !string.IsNullOrEmpty(agent.Email)) ||
                               (agent.Matricule != null && u.DefaultUsername.Contains(agent.Matricule.ToLower())))
                    .Where(u => u.Role.Nom == "Agent")
                    .OrderByDescending(u => u.DateCreation)
                    .FirstOrDefaultAsync();

                var response = new
                {
                    agent = agent,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        idUtilisateur = utilisateur.IdUtilisateur,
                        idAgent = utilisateur.IdAgent,
                        email = utilisateur.Email,
                        telephone = utilisateur.Telephone,
                        defaultUsername = utilisateur.DefaultUsername,
                        nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                        role = "Agent",
                        statutConnexion = utilisateur.Statut,
                        dateCreation = utilisateur.DateCreation,
                        doitChangerMotDePasse = utilisateur.DoitChangerMotDePasse
                    } : null
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de l'agent {id}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère un agent par son matricule
        /// </summary>
        [HttpGet("matricule/{matricule}")]
        public async Task<ActionResult<Agent>> GetAgentByMatricule(string matricule)
        {
            try
            {
                var agent = await _agentRepository.GetByMatriculeAsync(matricule);

                if (agent == null)
                {
                    return NotFound(new { message = $"Agent avec matricule {matricule} introuvable" });
                }

                return Ok(agent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération de l'agent par matricule {matricule}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Crée un nouvel agent (sans compte utilisateur)
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Agent>> CreateAgent([FromBody] Agent agent)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Vérifier unicité du matricule
                var existingAgent = await _agentRepository.GetByMatriculeAsync(agent.Matricule);
                if (existingAgent != null)
                {
                    return BadRequest(new { message = $"Un agent avec le matricule {agent.Matricule} existe déjà" });
                }

                var createdAgent = await _agentRepository.CreateAsync(agent);

                return CreatedAtAction(
                    nameof(GetAgent),
                    new { id = createdAgent.IdAgent },
                    createdAgent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'agent");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Crée un agent avec création automatique du compte utilisateur
        /// </summary>
        [HttpPost("with-account")]
        public async Task<ActionResult<Agent>> CreateAgentWithAccount(
            [FromBody] Agent agent,
            [FromQuery] string? motDePasse = null)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // Vérifier unicité du matricule
                var existingAgent = await _agentRepository.GetByMatriculeAsync(agent.Matricule);
                if (existingAgent != null)
                {
                    return BadRequest(new { message = $"Un agent avec le matricule {agent.Matricule} existe déjà" });
                }

                // Créer agent + compte utilisateur
                var createdAgent = await _agentRepository.CreateWithUserAccountAsync(agent, motDePasse);

                // Récupérer le compte créé
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Where(u => u.IdAgent == createdAgent.IdAgent)
                    .FirstOrDefaultAsync();

                var response = new
                {
                    agent = createdAgent,
                    compteUtilisateur = utilisateur != null ? new
                    {
                        idUtilisateur = utilisateur.IdUtilisateur,
                        email = utilisateur.Email,
                        defaultUsername = utilisateur.DefaultUsername,
                        motDePasseTemporaire = motDePasse ?? $"Agent{agent.Matricule}!",
                        doitChangerMotDePasse = true
                    } : null,
                    message = "✅ Agent créé avec succès avec compte utilisateur. Email de bienvenue envoyé."
                };

                return CreatedAtAction(
                    nameof(GetAgent),
                    new { id = createdAgent.IdAgent },
                    response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création de l'agent avec compte");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Met à jour un agent
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<Agent>> UpdateAgent(int id, [FromBody] Agent agent)
        {
            try
            {
                if (id != agent.IdAgent)
                {
                    return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID de l'agent" });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var existingAgent = await _agentRepository.GetByIdAsync(id);
                if (existingAgent == null)
                {
                    return NotFound(new { message = $"Agent avec ID {id} introuvable" });
                }

                var updatedAgent = await _agentRepository.UpdateAsync(agent);

                return Ok(updatedAgent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la mise à jour de l'agent {id}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Supprime (désactive) un agent
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAgent(int id)
        {
            try
            {
                var result = await _agentRepository.DeleteAsync(id);

                if (!result)
                {
                    return NotFound(new { message = $"Agent avec ID {id} introuvable" });
                }

                return Ok(new { message = $"Agent {id} désactivé avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la suppression de l'agent {id}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region RECHERCHES SPÉCIFIQUES

        /// <summary>
        /// Récupère les agents d'une université
        /// </summary>
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsByUniversite(int idUniversite)
        {
            try
            {
                var agents = await _agentRepository.GetByUniversiteAsync(idUniversite);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des agents de l'université {idUniversite}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents d'un site
        /// </summary>
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsBySite(int idSite)
        {
            try
            {
                var agents = await _agentRepository.GetBySiteAsync(idSite);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des agents du site {idSite}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents par type
        /// </summary>
        [HttpGet("type/{typeAgent}")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsByType(string typeAgent)
        {
            try
            {
                var agents = await _agentRepository.GetByTypeAgentAsync(typeAgent);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des agents de type {typeAgent}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents par fonction
        /// </summary>
        [HttpGet("fonction/{fonction}")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsByFonction(string fonction)
        {
            try
            {
                var agents = await _agentRepository.GetByFonctionAsync(fonction);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des agents de fonction {fonction}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents par département
        /// </summary>
        [HttpGet("departement/{departement}")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsByDepartement(string departement)
        {
            try
            {
                var agents = await _agentRepository.GetByDepartementAsync(departement);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des agents du département {departement}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents par type de contrat
        /// </summary>
        [HttpGet("contrat/{typeContrat}")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsByTypeContrat(string typeContrat)
        {
            try
            {
                var agents = await _agentRepository.GetByTypeContratAsync(typeContrat);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la récupération des agents de type contrat {typeContrat}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Recherche d'agents (nom, prénom, matricule, email, téléphone, fonction, département)
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Agent>>> SearchAgents([FromQuery] string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return BadRequest(new { message = "Le terme de recherche est requis" });
                }

                var agents = await _agentRepository.SearchAsync(searchTerm);
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la recherche d'agents avec le terme '{searchTerm}'");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents actifs
        /// </summary>
        [HttpGet("actifs")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsActifs()
        {
            try
            {
                var agents = await _agentRepository.GetActifsAsync();
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des agents actifs");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les agents inactifs
        /// </summary>
        [HttpGet("inactifs")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetAgentsInactifs()
        {
            try
            {
                var agents = await _agentRepository.GetInactifsAsync();
                return Ok(agents);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des agents inactifs");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Récupère les contrats expirant bientôt
        /// </summary>
        [HttpGet("contrats-expirants")]
        public async Task<ActionResult<IEnumerable<Agent>>> GetContratsExpirants(
            [FromQuery] int joursAvance = 30)
        {
            try
            {
                var agents = await _agentRepository.GetContratExpirantAsync(DateTime.Now, joursAvance);
                return Ok(new
                {
                    joursAvance = joursAvance,
                    dateReference = DateTime.Now.ToString("yyyy-MM-dd"),
                    dateLimit = DateTime.Now.AddDays(joursAvance).ToString("yyyy-MM-dd"),
                    count = agents.Count(),
                    agents = agents
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des contrats expirants");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region STATISTIQUES

        /// <summary>
        /// Statistiques des agents par type
        /// </summary>
        [HttpGet("statistiques/types")]
        public async Task<ActionResult> GetStatistiquesByType()
        {
            try
            {
                var stats = await _agentRepository.GetStatistiquesByTypeAsync();
                var total = stats.Values.Sum();

                return Ok(new
                {
                    total = total,
                    parType = stats,
                    dateGeneration = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des statistiques par type");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Nombre d'agents par université
        /// </summary>
        [HttpGet("statistiques/universite/{idUniversite}")]
        public async Task<ActionResult> GetCountByUniversite(int idUniversite)
        {
            try
            {
                var count = await _agentRepository.CountByUniversiteAsync(idUniversite);
                return Ok(new { idUniversite = idUniversite, count = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors du comptage des agents de l'université {idUniversite}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Nombre d'agents par site
        /// </summary>
        [HttpGet("statistiques/site/{idSite}")]
        public async Task<ActionResult> GetCountBySite(int idSite)
        {
            try
            {
                var count = await _agentRepository.CountBySiteAsync(idSite);
                return Ok(new { idSite = idSite, count = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors du comptage des agents du site {idSite}");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region BULK OPERATIONS

        /// <summary>
        /// Création en masse d'agents (sans comptes utilisateurs)
        /// </summary>
        [HttpPost("bulk")]
        public async Task<ActionResult> BulkCreateAgents([FromBody] List<Agent> agents)
        {
            try
            {
                if (agents == null || !agents.Any())
                {
                    return BadRequest(new { message = "La liste des agents est vide" });
                }

                var createdAgents = await _agentRepository.CreateBulkAsync(agents);

                return Ok(new
                {
                    message = $"✅ {createdAgents.Count} agents créés avec succès",
                    count = createdAgents.Count,
                    agents = createdAgents
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création en masse d'agents");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        /// <summary>
        /// Création en masse d'agents avec comptes utilisateurs
        /// </summary>
        [HttpPost("bulk-with-accounts")]
        public async Task<ActionResult> BulkCreateAgentsWithAccounts(
            [FromBody] List<Agent> agents,
            [FromQuery] string? defaultPassword = null)
        {
            try
            {
                if (agents == null || !agents.Any())
                {
                    return BadRequest(new { message = "La liste des agents est vide" });
                }

                var results = new List<object>();
                var successCount = 0;
                var errorCount = 0;

                foreach (var agent in agents)
                {
                    try
                    {
                        var motDePasse = defaultPassword ?? $"Agent{agent.Matricule}!";
                        var createdAgent = await _agentRepository.CreateWithUserAccountAsync(agent, motDePasse);
                        
                        results.Add(new
                        {
                            success = true,
                            agent = createdAgent,
                            username = $"Voir email envoyé à {agent.Email}"
                        });
                        
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Erreur pour l'agent {agent.Nom} {agent.Prenom}");
                        
                        results.Add(new
                        {
                            success = false,
                            agent = new { nom = agent.Nom, prenom = agent.Prenom, matricule = agent.Matricule },
                            error = ex.Message
                        });
                        
                        errorCount++;
                    }
                }

                return Ok(new
                {
                    message = $"✅ {successCount} agent(s) créé(s), ❌ {errorCount} erreur(s)",
                    totalTraites = agents.Count,
                    succes = successCount,
                    erreurs = errorCount,
                    resultats = results
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création en masse d'agents avec comptes");
                return StatusCode(500, new { message = "Erreur serveur", error = ex.Message });
            }
        }

        #endregion

        #region UTILITAIRES

        /// <summary>
        /// Récupère les types d'agents disponibles
        /// </summary>
        [HttpGet("types-disponibles")]
        public ActionResult GetTypesDisponibles()
        {
            var types = new[]
            {
                "Administratif",
                "Technique",
                "Sécurité",
                "Comptabilité",
                "Ressources Humaines",
                "Secrétariat",
                "Maintenance",
                "Bibliothèque",
                "Laboratoire",
                "Autre"
            };

            return Ok(new { types = types });
        }

        /// <summary>
        /// Récupère les types de contrat disponibles
        /// </summary>
        [HttpGet("types-contrat-disponibles")]
        public ActionResult GetTypesContratDisponibles()
        {
            var types = new[]
            {
                "CDI",
                "CDD",
                "Permanent",
                "Temporaire",
                "Stagiaire",
                "Consultant",
                "Freelance"
            };

            return Ok(new { types = types });
        }

        #endregion
    }
}

