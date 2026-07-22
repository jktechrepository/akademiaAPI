using akademiaAPI.Models;
using System.Security.Claims;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour la gestion des JWT (JSON Web Tokens)
    /// </summary>
    public interface IJwtService
    {
        /// <summary>
        /// Génère un Access Token JWT pour un utilisateur
        /// </summary>
        /// <param name="utilisateur">L'utilisateur pour lequel générer le token</param>
        /// <returns>Le token JWT sous forme de string</returns>
        string GenerateAccessToken(Utilisateur utilisateur);

        /// <summary>
        /// Valide un token JWT et retourne les claims
        /// </summary>
        /// <param name="token">Le token à valider</param>
        /// <returns>ClaimsPrincipal si valide, null sinon</returns>
        ClaimsPrincipal? ValidateToken(string token);

        /// <summary>
        /// Extrait l'ID de l'utilisateur depuis un token JWT
        /// </summary>
        /// <param name="token">Le token JWT</param>
        /// <returns>L'ID de l'utilisateur, ou null si invalide</returns>
        int? GetUserIdFromToken(string token);

        /// <summary>
        /// Extrait le rôle principal de l'utilisateur depuis un token JWT
        /// </summary>
        /// <param name="token">Le token JWT</param>
        /// <returns>Le nom du rôle principal, ou null si invalide</returns>
        string? GetUserRoleFromToken(string token);

        /// <summary>
        /// Extrait tous les rôles de l'utilisateur depuis un token JWT
        /// </summary>
        /// <param name="token">Le token JWT</param>
        /// <returns>La liste de tous les rôles de l'utilisateur</returns>
        IEnumerable<string> GetUserRolesFromToken(string token);

        /// <summary>
        /// Génère un Refresh Token JWT pour un utilisateur (durée de vie: 12 heures)
        /// </summary>
        /// <param name="utilisateur">L'utilisateur pour lequel générer le refresh token</param>
        /// <returns>Le refresh token JWT sous forme de string</returns>
        string GenerateRefreshToken(Utilisateur utilisateur);

        /// <summary>
        /// Valide un refresh token et retourne l'ID de l'utilisateur
        /// </summary>
        /// <param name="refreshToken">Le refresh token à valider</param>
        /// <returns>L'ID de l'utilisateur si valide, null sinon</returns>
        int? ValidateRefreshToken(string refreshToken);
    }
}

