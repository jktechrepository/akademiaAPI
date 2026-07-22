using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour la gestion des rôles utilisateur (multi-rôle)
    /// </summary>
    public class UserRoleService : IUserRoleRepository
    {
        private readonly akademiaDbContext _context;
        private readonly ILogger<UserRoleService> _logger;

        public UserRoleService(akademiaDbContext context, ILogger<UserRoleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Role>> GetRolesByUtilisateurIdAsync(int idUtilisateur)
        {
            return await _context.UserRoles
                .Where(ur => ur.IdUtilisateur == idUtilisateur && ur.Statut)
                .Include(ur => ur.Role)
                .Where(ur => ur.Role != null && ur.Role.Statut)
                .Select(ur => ur.Role!)
                .ToListAsync();
        }

        public async Task<Role?> GetRolePrincipalAsync(int idUtilisateur)
        {
            var utilisateurRole = await _context.UserRoles
                .Where(ur => ur.IdUtilisateur == idUtilisateur 
                    && ur.IsPrimary 
                    && ur.Statut)
                .Include(ur => ur.Role)
                .FirstOrDefaultAsync();

            if (utilisateurRole?.Role != null && utilisateurRole.Role.Statut)
            {
                return utilisateurRole.Role;
            }

            // Si aucun rôle principal n'est défini, retourner le premier rôle actif
            var premierRole = await _context.UserRoles
                .Where(ur => ur.IdUtilisateur == idUtilisateur && ur.Statut)
                .Include(ur => ur.Role)
                .Where(ur => ur.Role != null && ur.Role.Statut)
                .Select(ur => ur.Role!)
                .FirstOrDefaultAsync();

            return premierRole;
        }

        public async Task<bool> HasRoleAsync(int idUtilisateur, int idRole)
        {
            return await _context.UserRoles
                .AnyAsync(ur => ur.IdUtilisateur == idUtilisateur 
                    && ur.IdRole == idRole 
                    && ur.Statut);
        }

        public async Task<bool> HasRoleByNameAsync(int idUtilisateur, string nomRole)
        {
            return await _context.UserRoles
                .Where(ur => ur.IdUtilisateur == idUtilisateur && ur.Statut)
                .Include(ur => ur.Role)
                .AnyAsync(ur => ur.Role != null 
                    && ur.Role.Statut 
                    && ur.Role.Nom.ToLower() == nomRole.ToLower());
        }

        public async Task<UserRole> AddRoleToUtilisateurAsync(int idUtilisateur, int idRole, bool estRolePrincipal = false)
        {
            // Vérifier si l'utilisateur existe
            var utilisateur = await _context.Utilisateurs.FindAsync(idUtilisateur);
            if (utilisateur == null)
            {
                throw new ArgumentException($"L'utilisateur avec l'ID {idUtilisateur} n'existe pas.");
            }

            // Vérifier si le rôle existe
            var role = await _context.Roles.FindAsync(idRole);
            if (role == null)
            {
                throw new ArgumentException($"Le rôle avec l'ID {idRole} n'existe pas.");
            }

            // Vérifier si l'utilisateur a déjà ce rôle
            var existingRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.IdUtilisateur == idUtilisateur && ur.IdRole == idRole);

            if (existingRole != null)
            {
                // Réactiver le rôle s'il était désactivé
                if (!existingRole.Statut)
                {
                    existingRole.Statut = true;
                    existingRole.DateAttribution = DateTime.Now;
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("✅ Rôle {RoleId} réactivé pour l'utilisateur {UserId}", idRole, idUtilisateur);
                    return existingRole;
                }
                else
                {
                    throw new InvalidOperationException($"L'utilisateur a déjà le rôle {role.Nom}.");
                }
            }

            // Si on définit ce rôle comme principal, désactiver les autres rôles principaux
            if (estRolePrincipal)
            {
                var autresRolesPrincipaux = await _context.UserRoles
                    .Where(ur => ur.IdUtilisateur == idUtilisateur && ur.IsPrimary)
                    .ToListAsync();

                foreach (var autreRole in autresRolesPrincipaux)
                {
                    autreRole.IsPrimary = false;
                }
            }

            // Créer le nouveau rôle utilisateur
            var utilisateurRole = new UserRole
            {
                IdUtilisateur = idUtilisateur,
                IdRole = idRole,
                IsPrimary = estRolePrincipal,
                Statut = true,
                DateAttribution = DateTime.Now
            };

            _context.UserRoles.Add(utilisateurRole);
            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Rôle {RoleId} ({RoleName}) ajouté à l'utilisateur {UserId} (Principal: {IsPrincipal})", 
                idRole, role.Nom, idUtilisateur, estRolePrincipal);

            return utilisateurRole;
        }

        public async Task<bool> RemoveRoleFromUtilisateurAsync(int idUtilisateur, int idRole)
        {
            var utilisateurRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.IdUtilisateur == idUtilisateur && ur.IdRole == idRole);

            if (utilisateurRole == null)
            {
                return false;
            }

            // Soft delete
            utilisateurRole.Statut = false;

            // Si c'était le rôle principal, le retirer
            if (utilisateurRole.IsPrimary)
            {
                utilisateurRole.IsPrimary = false;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Rôle {RoleId} retiré de l'utilisateur {UserId}", idRole, idUtilisateur);

            return true;
        }

        public async Task<bool> SetRolePrincipalAsync(int idUtilisateur, int idRole)
        {
            // Vérifier que l'utilisateur a ce rôle
            var utilisateurRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.IdUtilisateur == idUtilisateur 
                    && ur.IdRole == idRole 
                    && ur.Statut);

            if (utilisateurRole == null)
            {
                throw new InvalidOperationException($"L'utilisateur n'a pas le rôle avec l'ID {idRole}.");
            }

            // Désactiver les autres rôles principaux
            var autresRolesPrincipaux = await _context.UserRoles
                .Where(ur => ur.IdUtilisateur == idUtilisateur 
                    && ur.IsPrimary 
                    && ur.IdRole != idRole)
                .ToListAsync();

            foreach (var autreRole in autresRolesPrincipaux)
            {
                autreRole.IsPrimary = false;
            }

            // Définir ce rôle comme principal
            utilisateurRole.IsPrimary = true;
            await _context.SaveChangesAsync();

            _logger.LogInformation("✅ Rôle {RoleId} défini comme rôle principal pour l'utilisateur {UserId}", 
                idRole, idUtilisateur);

            return true;
        }

        public async Task<IEnumerable<Utilisateur>> GetUtilisateursByRoleIdAsync(int idRole)
        {
            return await _context.UserRoles
                .Where(ur => ur.IdRole == idRole && ur.Statut)
                .Include(ur => ur.Utilisateur)
                .Where(ur => ur.Utilisateur != null && ur.Utilisateur.Statut)
                .Select(ur => ur.Utilisateur!)
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetUtilisateursByRoleNameAsync(string nomRole)
        {
            return await _context.UserRoles
                .Where(ur => ur.Statut)
                .Include(ur => ur.Role)
                .Include(ur => ur.Utilisateur)
                .Where(ur => ur.Role != null 
                    && ur.Role.Statut 
                    && ur.Role.Nom.ToLower() == nomRole.ToLower()
                    && ur.Utilisateur != null 
                    && ur.Utilisateur.Statut)
                .Select(ur => ur.Utilisateur!)
                .Distinct()
                .ToListAsync();
        }
    }
}

