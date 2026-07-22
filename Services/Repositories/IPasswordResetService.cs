using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;

namespace akademiaAPI.Services.Repositories
{
    /// <summary>
    /// Interface pour le service de réinitialisation de mot de passe
    /// </summary>
    public interface IPasswordResetService
    {
        /// <summary>
        /// Demande une réinitialisation de mot de passe pour un utilisateur
        /// </summary>
        /// <param name="email">Email de l'utilisateur</param>
        /// <param name="adresseIP">Adresse IP de la demande (optionnel)</param>
        /// <param name="userAgent">User-Agent du navigateur (optionnel)</param>
        /// <returns>Résultat de la demande avec informations sur le code généré</returns>
        Task<DemanderResetMotDePasseResponse> DemanderResetMotDePasseAsync(
            string email, 
            string? adresseIP = null, 
            string? userAgent = null);

        /// <summary>
        /// Réinitialise le mot de passe d'un utilisateur avec un code de récupération
        /// </summary>
        /// <param name="request">Informations de réinitialisation</param>
        /// <returns>Résultat de la réinitialisation</returns>
        Task<ReinitialiserMotDePasseResponse> ReinitialiserMotDePasseAsync(
            ReinitialiserMotDePasseRequest request);

        /// <summary>
        /// Vérifie la validité d'un code de récupération
        /// </summary>
        /// <param name="request">Email et code à vérifier</param>
        /// <returns>Informations sur la validité du code</returns>
        Task<VerifierCodeRecuperationResponse> VerifierCodeRecuperationAsync(
            VerifierCodeRecuperationRequest request);

        /// <summary>
        /// Génère un code de récupération unique
        /// </summary>
        /// <returns>Code à 6 chiffres</returns>
        string GenererCodeRecuperation();

        /// <summary>
        /// Nettoie les tokens expirés (maintenance)
        /// </summary>
        /// <returns>Nombre de tokens supprimés</returns>
        Task<int> NettoyerTokensExpiresAsync();

        /// <summary>
        /// Invalide tous les tokens actifs pour un utilisateur (sécurité)
        /// </summary>
        /// <param name="idUtilisateur">ID de l'utilisateur</param>
        /// <returns>Nombre de tokens invalidés</returns>
        Task<int> InvaliderTokensUtilisateurAsync(int idUtilisateur);
    }
}
