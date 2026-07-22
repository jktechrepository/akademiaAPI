using akademiaAPI.Models;

namespace akademiaAPI.Services.Repositories
{
    public interface IUtilisateurRepository
    {
        Task<Utilisateur> GetById(int id);
        Task<IEnumerable<V_Utilisateur>> GetAllAsync();
        Task<Utilisateur> GetByIdAsync(int id);
        Task<Utilisateur> GetByEmailAsync(string email);
        Task<Utilisateur> GetByDefaultUserNameAsync(string email);
        Task<Utilisateur> GetByReferenceAsync(Guid reference);
        Task<IEnumerable<Utilisateur>> GetBySiteAsync(int idSite);
        Task<IEnumerable<Utilisateur>> GetByUniversiteAsync(int idUniversite);
        Task<IEnumerable<Utilisateur>> GetByRoleAsync(int idRole);
        Task<IEnumerable<Utilisateur>> GetByStatutAsync(bool statut);
        Task<IEnumerable<Utilisateur>> GetByConnecteAsync(bool isConnecte);
        Task<IEnumerable<Utilisateur>> GetByDateCreationAsync(DateTime date);
        Task<IEnumerable<Utilisateur>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);
        Task<IEnumerable<Utilisateur>> GetByNomCompletAsync(string nomComplet);
        Task<IEnumerable<Utilisateur>> GetByTelephoneAsync(string telephone);
        Task<Utilisateur> CreateAsync(Utilisateur utilisateur);
        Task<Utilisateur> UpdateAsync(Utilisateur utilisateur);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByReferenceAsync(Guid reference);
        Task<bool> AuthentifierAsync(string email, string motDePasse);
        Task<bool> Authentificate(string email, string motDePasse);
        Task<bool> ChangerMotDePasseAsync(int id, string ancienMotDePasse, string nouveauMotDePasse);
        Task<bool> MarquerCommeConnecteAsync(int id);
        Task<bool> MarquerCommeDeconnecteAsync(int id);
        Task<IEnumerable<Notification>> GetNotificationsEnvoyeesAsync(int idUtilisateur);
        Task<IEnumerable<Notification>> GetNotificationsRecuesAsync(int idUtilisateur);
        Task<IEnumerable<Message>> GetMessagesEnvoyesAsync(int idUtilisateur);
        Task<IEnumerable<Message>> GetMessagesRecusAsync(int idUtilisateur);
        Task<IEnumerable<Paiement>> GetPaiementsAsync(int idUtilisateur);
        Task<bool> ToggleStatutAsync(int id);
        
        /// <summary>
        /// Réinitialise le mot de passe d'un utilisateur (par admin, sans ancien mot de passe)
        /// </summary>
        Task<bool> ReinitialiserMotDePasseParAdminAsync(int idUtilisateur, string nouveauMotDePasse);
        
        /// <summary>
        /// Réinitialise le mot de passe de plusieurs utilisateurs en masse
        /// </summary>
        Task<int> ReinitialiserMotDePasseMasseAsync(int idEcole, int idRole);
    }
}
