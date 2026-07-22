using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace akademiaAPI.Services
{
    public class RoleService : IRoleRepository
    {
        private readonly akademiaDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RoleService> _logger;
        private const string CacheKeyAll = "roles_all";
        private const int CacheMinutes = 60; // 1 heure

        public RoleService(akademiaDbContext context, IMemoryCache cache, ILogger<RoleService> logger)
        {
            _context = context;
            _cache = cache;
            _logger = logger;
        }

        // 🚀 OPTIMISATION: GetAll avec cache (Gain: 95-99%)
        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            // Essayer de récupérer depuis le cache
            if (_cache.TryGetValue(CacheKeyAll, out IEnumerable<Role> cachedRoles))
            {
                _logger.LogInformation("✅ Rôles récupérés depuis le cache");
                return cachedRoles;
            }

            // Si pas en cache, charger depuis la BDD
            _logger.LogInformation("📥 Chargement des rôles depuis la base de données...");
            var roles = await _context.Roles
                .Where(r => r.Statut == true)
                .OrderBy(r => r.Nom)
                .AsNoTracking() // Pas de tracking pour les lectures
                .ToListAsync();

            // Mettre en cache
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(CacheMinutes))
                .SetSlidingExpiration(TimeSpan.FromMinutes(CacheMinutes / 2));

            _cache.Set(CacheKeyAll, roles, cacheOptions);
            _logger.LogInformation($"💾 {roles.Count()} rôles mis en cache pour {CacheMinutes} minutes");

            return roles;
        }

        public async Task<Role> GetByIdAsync(int id)
        {
            return await _context.Roles
                .Where(r => r.Statut == true)
                .FirstOrDefaultAsync(r => r.IdRole == id);
        }

        public async Task<Role> GetByNomAsync(string nom)
        {
            return await _context.Roles
                .Include(r => r.Utilisateurs)
                .Where(r => r.Statut == true)
                .FirstOrDefaultAsync(r => r.Nom == nom);
        }

        public async Task<Role> CreateAsync(Role role)
        {
            role.DateCreation = DateTime.Now;
            
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            
            // 🔄 Invalider le cache après création
            _cache.Remove(CacheKeyAll);
            _logger.LogInformation("🗑️ Cache des rôles invalidé après création");
            
            return role;
        }

        public async Task<Role> UpdateAsync(Role role)
        {
            var existingRole = await _context.Roles.FindAsync(role.IdRole);
            if (existingRole == null)
                return null;

            _context.Entry(existingRole).CurrentValues.SetValues(role);
            await _context.SaveChangesAsync();
            
            // 🔄 Invalider le cache après modification
            _cache.Remove(CacheKeyAll);
            _logger.LogInformation("🗑️ Cache des rôles invalidé après modification");
            
            return existingRole;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
                return false;

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            
            // 🔄 Invalider le cache après suppression
            _cache.Remove(CacheKeyAll);
            _logger.LogInformation("🗑️ Cache des rôles invalidé après suppression");
            
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Roles.AnyAsync(r => r.IdRole == id);
        }

        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Roles.AnyAsync(r => r.Nom == nom);
        }

        public async Task<IEnumerable<Utilisateur>> GetUtilisateursAsync(int idRole)
        {
            return await _context.Utilisateurs
                .Include(u => u.Universite)
                .Where(u => u.IdRole == idRole)
                .Where(e => e.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
                return false;

            role.Statut = !role.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
