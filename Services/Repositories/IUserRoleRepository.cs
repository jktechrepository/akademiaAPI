using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour la gestion des rôles utilisateur (multi-rôle)
    /// </summary>
    public interface IUserRoleRepository
    {
        /// <summary>
        /// Récupère tous les rôles actifs d'un utilisateur
        /// </summary>
        Task<IEnumerable<Role>> GetRolesByUtilisateurIdAsync(int idUtilisateur);

        /// <summary>
        /// Récupère le rôle principal d'un utilisateur
        /// </summary>
        Task<Role?> GetRolePrincipalAsync(int idUtilisateur);

        /// <summary>
        /// Vérifie si un utilisateur a un rôle spécifique
        /// </summary>
        Task<bool> HasRoleAsync(int idUtilisateur, int idRole);

        /// <summary>
        /// Vérifie si un utilisateur a un rôle par son nom
        /// </summary>
        Task<bool> HasRoleByNameAsync(int idUtilisateur, string nomRole);

        /// <summary>
        /// Ajoute un rôle à un utilisateur
        /// </summary>
        Task<UserRole> AddRoleToUtilisateurAsync(int idUtilisateur, int idRole, bool estRolePrincipal = false);

        /// <summary>
        /// Supprime un rôle d'un utilisateur (soft delete)
        /// </summary>
        Task<bool> RemoveRoleFromUtilisateurAsync(int idUtilisateur, int idRole);

        /// <summary>
        /// Définit un rôle comme rôle principal
        /// </summary>
        Task<bool> SetRolePrincipalAsync(int idUtilisateur, int idRole);

        /// <summary>
        /// Récupère tous les utilisateurs ayant un rôle spécifique
        /// </summary>
        Task<IEnumerable<Utilisateur>> GetUtilisateursByRoleIdAsync(int idRole);

        /// <summary>
        /// Récupère tous les utilisateurs ayant un rôle par son nom
        /// </summary>
        Task<IEnumerable<Utilisateur>> GetUtilisateursByRoleNameAsync(string nomRole);
    }
}

