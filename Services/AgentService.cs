using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;
using System.Linq;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour la gestion des Agents (personnel administratif, technique, etc.)
    /// </summary>
    public class AgentService : IAgentRepository
    {
        private readonly akademiaDbContext _context;
        private readonly IUsernameGeneratorService _usernameGenerator;
        private readonly IEmailService _emailService;
        private readonly ILogger<AgentService> _logger;

        public AgentService(
            akademiaDbContext context,
            IUsernameGeneratorService usernameGenerator,
            IEmailService emailService,
            ILogger<AgentService> logger)
        {
            _context = context;
            _usernameGenerator = usernameGenerator;
            _emailService = emailService;
            _logger = logger;
        }

        #region CRUD DE BASE

        public async Task<IEnumerable<Agent>> GetAllAsync()
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true)
                .OrderByDescending(a => a.DateCreation)
                .ToListAsync();
        }

        public async Task<Agent> GetByIdAsync(int id)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true)
                .FirstOrDefaultAsync(a => a.IdAgent == id);
        }

        public async Task<Agent> GetByMatriculeAsync(string matricule)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true)
                .FirstOrDefaultAsync(a => a.Matricule == matricule);
        }

        public async Task<Agent> CreateAsync(Agent agent)
        {
            agent.DateCreation = DateTime.Now;
            agent.Statut = true;

            _context.Agents.Add(agent);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✅ Agent créé: {agent.Nom} {agent.Prenom} (ID: {agent.IdAgent})");

            return agent;
        }

        public async Task<Agent> UpdateAsync(Agent agent)
        {
            agent.DateModification = DateTime.Now;

            _context.Entry(agent).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"✏️ Agent mis à jour: {agent.Nom} {agent.Prenom} (ID: {agent.IdAgent})");

            return agent;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var agent = await _context.Agents.FindAsync(id);
            if (agent == null)
                return false;

            // Soft delete
            agent.Statut = false;
            agent.DateModification = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation($"🗑️ Agent désactivé: {agent.Nom} {agent.Prenom} (ID: {id})");

            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Agents.AnyAsync(a => a.IdAgent == id && a.Statut == true);
        }

        #endregion

        #region RECHERCHES SPÉCIFIQUES

        public async Task<IEnumerable<Agent>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.IdUniversite == idUniversite && a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetBySiteAsync(int idSite)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.IdSite == idSite && a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByTypeAgentAsync(string typeAgent)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.TypeAgent == typeAgent && a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByFonctionAsync(string fonction)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Fonction == fonction && a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByDepartementAsync(string departement)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Departement == departement && a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByTypeContratAsync(string typeContrat)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.TypeContrat == typeContrat && a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByEmailAsync(string email)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Email == email && a.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByTelephoneAsync(string telephone)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Telephone == telephone && a.Statut == true)
                .ToListAsync();
        }

        #endregion

        #region RECHERCHES AVANCÉES

        public async Task<IEnumerable<Agent>> SearchAsync(string searchTerm)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true && (
                    a.Nom.Contains(searchTerm) ||
                    a.Postnom.Contains(searchTerm) ||
                    a.Prenom.Contains(searchTerm) ||
                    a.Matricule.Contains(searchTerm) ||
                    (a.Email != null && a.Email.Contains(searchTerm)) ||
                    (a.Telephone != null && a.Telephone.Contains(searchTerm)) ||
                    (a.Fonction != null && a.Fonction.Contains(searchTerm)) ||
                    (a.Departement != null && a.Departement.Contains(searchTerm))
                ))
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetActifsAsync()
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetInactifsAsync()
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == false)
                .OrderBy(a => a.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetByDateEmbaucheRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true && 
                    a.DateEmbauche.HasValue && 
                    a.DateEmbauche.Value >= dateDebut && 
                    a.DateEmbauche.Value <= dateFin)
                .OrderBy(a => a.DateEmbauche)
                .ToListAsync();
        }

        public async Task<IEnumerable<Agent>> GetContratExpirantAsync(DateTime dateReference, int joursAvance)
        {
            var dateLimit = dateReference.AddDays(joursAvance);

            return await _context.Agents
                .Include(a => a.Universite)
                .Include(a => a.Site)
                .Where(a => a.Statut == true &&
                    a.DateFinContrat.HasValue &&
                    a.DateFinContrat.Value >= dateReference &&
                    a.DateFinContrat.Value <= dateLimit)
                .OrderBy(a => a.DateFinContrat)
                .ToListAsync();
        }

        #endregion

        #region STATISTIQUES

        public async Task<int> CountByTypeAsync(string typeAgent)
        {
            return await _context.Agents
                .Where(a => a.TypeAgent == typeAgent && a.Statut == true)
                .CountAsync();
        }

        public async Task<int> CountByUniversiteAsync(int idUniversite)
        {
            return await _context.Agents
                .Where(a => a.IdUniversite == idUniversite && a.Statut == true)
                .CountAsync();
        }

        public async Task<int> CountBySiteAsync(int idSite)
        {
            return await _context.Agents
                .Where(a => a.IdSite == idSite && a.Statut == true)
                .CountAsync();
        }

        public async Task<Dictionary<string, int>> GetStatistiquesByTypeAsync()
        {
            return await _context.Agents
                .Where(a => a.Statut == true)
                .GroupBy(a => a.TypeAgent)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Type, x => x.Count);
        }

        #endregion

        #region BULK OPERATIONS

        public async Task<List<Agent>> CreateBulkAsync(List<Agent> agents)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var agent in agents)
                {
                    agent.DateCreation = DateTime.Now;
                    agent.Statut = true;
                    _context.Agents.Add(agent);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation($"✅ {agents.Count} agents créés en masse");

                return agents;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "❌ Erreur lors de la création en masse d'agents");
                throw;
            }
        }

        public async Task<bool> UpdateBulkAsync(List<Agent> agents)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                foreach (var agent in agents)
                {
                    agent.DateModification = DateTime.Now;
                    _context.Entry(agent).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation($"✅ {agents.Count} agents mis à jour en masse");

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "❌ Erreur lors de la mise à jour en masse d'agents");
                throw;
            }
        }

        #endregion

        #region GESTION DU COMPTE UTILISATEUR

        public async Task<Agent> CreateWithUserAccountAsync(Agent agent, string? motDePasse = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Créer l'agent
                agent.DateCreation = DateTime.Now;
                agent.Statut = true;
                _context.Agents.Add(agent);
                await _context.SaveChangesAsync(); // Pour obtenir l'IdAgent

                // 2. Récupérer le rôle "Agent"
                var roleAgent = await _context.Roles.FirstOrDefaultAsync(r => r.Nom == "Agent");
                if (roleAgent == null)
                {
                    // Créer le rôle s'il n'existe pas
                    roleAgent = new Role
                    {
                        Nom = "Agent",
                        Statut = true,
                        DateCreation = DateTime.Now
                    };
                    _context.Roles.Add(roleAgent);
                    await _context.SaveChangesAsync();
                }

                // 3. Générer un username unique
                var username = await _usernameGenerator.GenerateUniqueUsernameAsync(
                    agent.Nom,
                    agent.Prenom);

                // 4. Générer un mot de passe temporaire si non fourni
                if (string.IsNullOrEmpty(motDePasse))
                {
                    motDePasse = $"Agent{agent.Matricule}!";
                }

                // 5. Créer le compte utilisateur
                var utilisateur = new Utilisateur
                {
                    ReferenceUtilisateur = Guid.NewGuid(),
                    NomUtilisateur = agent.Nom,
                    PostNomUtilisateur = agent.Postnom,
                    PrenomUtilisateur = agent.Prenom,
                    Email = agent.Email ?? $"{username}@akademia.local",
                    Telephone = agent.Telephone,
                    DefaultUsername = username,
                    PhotoUrl = agent.PhotoUrl,
                    LieuNaissance = agent.LieuNaissance,
                    DateNaissance = agent.DateNaissance,
                    Genre = agent.Genre,
                    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasse),
                    Statut = true,
                    DateCreation = DateTime.Now,
                    IsConnecte = false,
                    DoitChangerMotDePasse = true, // Forcer le changement au premier login
                    IdRole = roleAgent.IdRole,
                    IdUniversite = agent.IdUniversite,
                    IdAgent = agent.IdAgent, // Lien avec l'agent
                    Province = agent.Province,
                    Ville = agent.Ville,
                    Commune = agent.Commune,
                    Quartier = agent.Quartier,
                    Avenue = agent.Avenue,
                    Numero = agent.Numero
                };

                _context.Utilisateurs.Add(utilisateur);
                await _context.SaveChangesAsync();

                var nomUniversite = "Akademia";
                if (agent.IdUniversite.HasValue)
                {
                    var universite = await _context.Universites
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.IdUniversite == agent.IdUniversite.Value);

                    if (universite != null && !string.IsNullOrWhiteSpace(universite.NomUniversite))
                    {
                        nomUniversite = universite.NomUniversite;
                    }
                }

                var nomComplet = string.Join(" ", new[]
                {
                    utilisateur.PrenomUtilisateur,
                    utilisateur.NomUtilisateur,
                    utilisateur.PostNomUtilisateur
                }.Where(part => !string.IsNullOrWhiteSpace(part))).Trim();

                var telephone = string.IsNullOrWhiteSpace(utilisateur.Telephone)
                    ? agent.Telephone ?? string.Empty
                    : utilisateur.Telephone;
 
                // 6. Envoyer l'email de bienvenue (non-bloquant)
                if (!string.IsNullOrEmpty(agent.Email))
                {
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _emailService.SendWelcomeEmailAsync(
                                utilisateur.Email ?? string.Empty,
                                string.IsNullOrWhiteSpace(nomComplet) ? utilisateur.Email ?? "Nouvel Agent" : nomComplet,
                                utilisateur.DefaultUsername ?? username,
                                telephone,
                                motDePasse,
                                roleAgent.Nom,
                                nomUniversite);
                            _logger.LogInformation($"📧 Email de bienvenue envoyé à {agent.Email}");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, $"⚠️ Échec d'envoi email à {agent.Email}");
                        }
                    });
                }

                await transaction.CommitAsync();

                _logger.LogInformation(
                    $"✅ Agent créé avec compte utilisateur: {agent.Nom} {agent.Prenom} " +
                    $"(Agent ID: {agent.IdAgent}, User ID: {utilisateur.IdUtilisateur}, Username: {username})");

                return agent;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "❌ Erreur lors de la création de l'agent avec compte utilisateur");
                throw;
            }
        }

        #endregion
    }
}

