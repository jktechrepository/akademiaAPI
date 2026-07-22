using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service d'autorisation implémentant la logique de permissions par rôle
    /// </summary>
    public class AuthorizationService : IUserAuthorizationService
    {
        private readonly akademiaDbContext _context;
        private readonly ILogger<AuthorizationService> _logger;

        public AuthorizationService(akademiaDbContext context, ILogger<AuthorizationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Matrice des permissions par rôle et ressource
        /// </summary>
        private readonly Dictionary<string, Dictionary<string, List<string>>> _permissions = new()
        {
            ["Super-Admin"] = new()
            {
                ["Universite"] = new() { "Create", "Read", "Update", "Delete" },
                ["Site"] = new() { "Create", "Read", "Update", "Delete" },
                ["Faculte"] = new() { "Create", "Read", "Update", "Delete" },
                ["Departement"] = new() { "Create", "Read", "Update", "Delete" },
                ["Option"] = new() { "Create", "Read", "Update", "Delete" },
                ["Promotion"] = new() { "Create", "Read", "Update", "Delete" },
                ["Etudiant"] = new() { "Create", "Read", "Update", "Delete" },
                ["Enseignant"] = new() { "Create", "Read", "Update", "Delete" },
                ["Utilisateur"] = new() { "Create", "Read", "Update", "Delete" },
                ["Role"] = new() { "Create", "Read", "Update", "Delete" },
                ["Note"] = new() { "Create", "Read", "Update", "Delete" },
                ["Cours"] = new() { "Create", "Read", "Update", "Delete" },
                ["Presence"] = new() { "Create", "Read", "Update", "Delete" },
                ["Frais"] = new() { "Create", "Read", "Update", "Delete" },
                ["Inscription"] = new() { "Create", "Read", "Update", "Delete" }
            },
            ["Admin"] = new()
            {
                ["Universite"] = new() { "Read" }, // Son université uniquement
                ["Site"] = new() { "Read" }, // Sites de son université
                ["Faculte"] = new() { "Create", "Read", "Update" },
                ["Departement"] = new() { "Create", "Read", "Update" },
                ["Option"] = new() { "Create", "Read", "Update" },
                ["Promotion"] = new() { "Create", "Read", "Update" },
                ["Etudiant"] = new() { "Create", "Read", "Update" },
                ["Enseignant"] = new() { "Create", "Read", "Update" },
                ["Utilisateur"] = new() { "Create", "Read", "Update" },
                ["Note"] = new() { "Create", "Read", "Update" },
                ["Cours"] = new() { "Create", "Read", "Update" },
                ["Presence"] = new() { "Create", "Read", "Update" },
                ["Frais"] = new() { "Create", "Read", "Update" },
                ["Inscription"] = new() { "Create", "Read", "Update" }
            },
            ["Personnel"] = new()
            {
                ["Site"] = new() { "Read" }, // Son site uniquement
                ["Faculte"] = new() { "Read" },
                ["Departement"] = new() { "Read" },
                ["Option"] = new() { "Read" },
                ["Promotion"] = new() { "Read" },
                ["Etudiant"] = new() { "Read" },
                ["Enseignant"] = new() { "Read" },
                ["Note"] = new() { "Read" },
                ["Cours"] = new() { "Read" },
                ["Presence"] = new() { "Read" },
                ["Frais"] = new() { "Read" },
                ["Inscription"] = new() { "Read" }
            },
            ["Enseignant"] = new()
            {
                ["Etudiant"] = new() { "Read" }, // Étudiants de ses cours
                ["Note"] = new() { "Create", "Read", "Update" }, // Ses cours
                ["Cours"] = new() { "Read" }, // Ses cours
                ["Presence"] = new() { "Create", "Read", "Update" }, // Ses cours
                ["Inscription"] = new() { "Read" }
            },
            ["CP"] = new()
            {
                ["Etudiant"] = new() { "Read" }, // Sa promotion
                ["Note"] = new() { "Read" }, // Sa promotion
                ["Cours"] = new() { "Read" }, // Sa promotion
                ["Presence"] = new() { "Read" }, // Sa promotion
                ["Inscription"] = new() { "Read" }
            },
            ["Etudiant"] = new()
            {
                ["Etudiant"] = new() { "Read" }, // Lui-même
                ["Note"] = new() { "Read" }, // Ses notes
                ["Cours"] = new() { "Read" }, // Ses cours
                ["Presence"] = new() { "Read" }, // Ses présences
                ["Inscription"] = new() { "Read" }
            },
            ["Parent"] = new()
            {
                ["Etudiant"] = new() { "Read" }, // Ses enfants
                ["Note"] = new() { "Read" }, // Notes de ses enfants
                ["Cours"] = new() { "Read" }, // Cours de ses enfants
                ["Presence"] = new() { "Read" }, // Présences de ses enfants
                ["Inscription"] = new() { "Read" }
            }
        };

        public async Task<bool> CanAccessAsync(int userId, string resource, string action)
        {
            try
            {
                var user = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.IdUtilisateur == userId);

                if (user?.Role == null)
                {
                    _logger.LogWarning("Utilisateur {UserId} non trouvé ou sans rôle", userId);
                    return false;
                }

                var hasPermission = _permissions.ContainsKey(user.Role.Nom) &&
                                   _permissions[user.Role.Nom].ContainsKey(resource) &&
                                   _permissions[user.Role.Nom][resource].Contains(action);

                _logger.LogInformation("Vérification permission: User {UserId} ({Role}) -> {Resource}.{Action} = {Result}",
                    userId, user.Role.Nom, resource, action, hasPermission);

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la vérification des permissions pour l'utilisateur {UserId}", userId);
                return false;
            }
        }

        public async Task<IEnumerable<T>> FilterByScopeAsync<T>(IEnumerable<T> data, int userId)
        {
            try
            {
                var userScope = await GetUserScopeAsync(userId);
                
                _logger.LogInformation("Filtrage des données pour l'utilisateur {UserId} ({Role})", 
                    userId, userScope.RoleName);

                // Le filtrage spécifique sera implémenté selon le type d'entité
                return data; // Placeholder - sera implémenté selon les besoins
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du filtrage des données pour l'utilisateur {UserId}", userId);
                return new List<T>();
            }
        }

        public async Task<bool> IsInScopeAsync(int userId, int targetId, string scope)
        {
            try
            {
                var userScope = await GetUserScopeAsync(userId);

                return scope switch
                {
                    "University" => userScope.UniversityId.HasValue && 
                                   await IsEntityInUniversity(targetId, userScope.UniversityId.Value),
                    "Site" => userScope.SiteId.HasValue && 
                             await IsEntityInSite(targetId, userScope.SiteId.Value),
                    "Promotion" => userScope.PromotionId.HasValue && 
                                  targetId == userScope.PromotionId.Value,
                    "Course" => userScope.CourseIds.Contains(targetId),
                    "Student" => userScope.StudentIds.Contains(targetId),
                    _ => false
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la vérification du scope pour l'utilisateur {UserId}", userId);
                return false;
            }
        }

        public async Task<UserScope> GetUserScopeAsync(int userId)
        {
            try
            {
                var user = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Include(u => u.Universite)
                    .FirstOrDefaultAsync(u => u.IdUtilisateur == userId);

                if (user?.Role == null)
                {
                    throw new InvalidOperationException($"Utilisateur {userId} non trouvé");
                }

                var scope = new UserScope
                {
                    UserId = userId,
                    RoleName = user.Role.Nom,
                    UniversityId = user.IdUniversite
                };

                // Récupérer les informations spécifiques selon le rôle
                switch (user.Role.Nom)
                {
                    case "Enseignant":
                        // TODO: Ajouter une relation Utilisateur -> Enseignant
                        // Pour l'instant, on utilise une logique temporaire
                        break;

                    case "CP":
                        // Pour le CP, on récupère la promotion depuis l'utilisateur
                        // TODO: Ajouter une relation Utilisateur -> Promotion pour les CP
                        // Pour l'instant, on utilise une logique temporaire
                        break;

                    case "Etudiant":
                        // Pour l'étudiant, on récupère ses informations depuis l'utilisateur
                        // TODO: Ajouter une relation Utilisateur -> Etudiant
                        // Pour l'instant, on utilise une logique temporaire
                        break;

                    case "Parent":
                        // Récupérer les enfants (relation Parent-Enfant à implémenter)
                        // TODO: Implémenter la relation Parent-Enfant
                        break;
                }

                _logger.LogInformation("Scope utilisateur {UserId}: {Role}, Université: {UniversityId}, Site: {SiteId}, Promotion: {PromotionId}",
                    userId, scope.RoleName, scope.UniversityId, scope.SiteId, scope.PromotionId);

                return scope;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du scope pour l'utilisateur {UserId}", userId);
                throw;
            }
        }

        public async Task<IQueryable<T>> ApplyScopeFilterAsync<T>(IQueryable<T> query, int userId)
        {
            try
            {
                var userScope = await GetUserScopeAsync(userId);

                // Le filtrage spécifique sera implémenté selon le type d'entité
                // Pour l'instant, on retourne la requête sans modification
                return query;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'application du filtre de scope pour l'utilisateur {UserId}", userId);
                return query.Where(x => false); // Retourne une requête vide en cas d'erreur
            }
        }

        /// <summary>
        /// Récupère toutes les permissions d'un utilisateur sous forme de liste de strings (ex: "Utilisateur.Create", "Note.Read")
        /// </summary>
        public async Task<List<string>> GetUserPermissionsAsync(int userId)
        {
            try
            {
                var user = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.IdUtilisateur == userId);

                if (user?.Role == null)
                {
                    _logger.LogWarning("Utilisateur {UserId} non trouvé ou sans rôle", userId);
                    return new List<string>();
                }

                var permissions = new List<string>();

                // Récupérer les permissions du rôle principal
                if (_permissions.ContainsKey(user.Role.Nom))
                {
                    foreach (var resource in _permissions[user.Role.Nom])
                    {
                        foreach (var action in resource.Value)
                        {
                            permissions.Add($"{resource.Key}.{action}");
                        }
                    }
                }

                // 🔐 MULTI-ROLE: Récupérer les permissions de tous les rôles de l'utilisateur
                // Note: Pour l'instant, on utilise le rôle principal uniquement
                // TODO: Implémenter la logique pour fusionner les permissions de tous les rôles

                _logger.LogInformation("Permissions récupérées pour l'utilisateur {UserId} ({Role}): {Count} permissions",
                    userId, user.Role.Nom, permissions.Count);

                return permissions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des permissions pour l'utilisateur {UserId}", userId);
                return new List<string>();
            }
        }

        #region Méthodes privées

        private async Task<bool> IsEntityInUniversity(int entityId, int universityId)
        {
            // Logique spécifique selon le type d'entité
            // À implémenter selon les besoins
            return await Task.FromResult(true);
        }

        private async Task<bool> IsEntityInSite(int entityId, int siteId)
        {
            // Logique spécifique selon le type d'entité
            // À implémenter selon les besoins
            return await Task.FromResult(true);
        }

        #endregion
    }
}
