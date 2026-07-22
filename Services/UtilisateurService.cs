using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace akademiaAPI.Services
{
    public class UtilisateurService : IUtilisateurRepository
    {
        private readonly akademiaDbContext _context;
        private readonly IEmailService _emailService;
        private readonly IUsernameGeneratorService _usernameGenerator;

        public UtilisateurService(akademiaDbContext context, IEmailService emailService, IUsernameGeneratorService usernameGenerator)
        {
            _context = context;
            _emailService = emailService;
            _usernameGenerator = usernameGenerator;
        }

        public async Task<IEnumerable<V_Utilisateur>> GetAllAsync()
        {
            return await _context.V_Utilisateurs
               // .Include(u => u.NomSite)
              //  .Include(u => u.NomRole)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<Utilisateur> GetByIdAsync(int id)
        {
            return await _context.Utilisateurs
              .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Statut == true)
                .FirstOrDefaultAsync(u => u.IdUtilisateur == id);
        }

        public async Task<Utilisateur> GetById(int id)
        {
            return await _context.Utilisateurs
                  .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Statut == true)
                .FirstOrDefaultAsync(u => u.IdUtilisateur == id);
        }

        public async Task<Utilisateur> GetByEmailAsync(string email)
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Statut == true)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<Utilisateur> GetByDefaultUserNameAsync(string defaultUserName)
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Statut == true)
                .FirstOrDefaultAsync(u => u.DefaultUsername == defaultUserName);
        }

        public async Task<Utilisateur> GetByReferenceAsync(Guid reference)
        {
            return await _context.Utilisateurs
              .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Statut == true)
                .FirstOrDefaultAsync(u => u.ReferenceUtilisateur == reference);
        }

        public async Task<IEnumerable<Utilisateur>> GetBySiteAsync(int idSite)
        {
            return await _context.Utilisateurs
              .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.IdUniversite == idSite)
                .Where(u => u.Statut == true)
                .OrderBy(u => u.NomUtilisateur)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Utilisateurs
                //.Include(u => u.Role)
                //.Include(u => u.Universite)
                //.Include(u => u.Universite.Sites)
                .Where(u => u.IdUniversite == idUniversite)
                .Where(u => u.Statut == true)
                .OrderBy(u => u.NomUtilisateur)
                .ThenBy(u => u.PostNomUtilisateur)
                .ThenBy(u => u.PrenomUtilisateur)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByRoleAsync(int idRole)
        {
            return await _context.Utilisateurs
               .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.IdRole == idRole)
                .Where(u => u.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByStatutAsync(bool statut)
        {
            return await _context.Utilisateurs
               .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Statut == statut)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByConnecteAsync(bool isConnecte)
        {
            return await _context.Utilisateurs
              .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.IsConnecte == isConnecte)
                .Where(u => u.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByDateCreationAsync(DateTime date)
        {
            return await _context.Utilisateurs
               .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.DateCreation.Date == date.Date)
                .Where(u => u.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin)
        {
            return await _context.Utilisateurs
               .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.DateCreation >= dateDebut && u.DateCreation <= dateFin)
                .Where(u => u.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByNomCompletAsync(string nomComplet)
        {
            return await _context.Utilisateurs
              .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => (u.NomUtilisateur + " " + u.PostNomUtilisateur + " " + u.PrenomUtilisateur)
                    .Contains(nomComplet, StringComparison.OrdinalIgnoreCase))
                .Where(u => u.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetByTelephoneAsync(string telephone)
        {
            return await _context.Utilisateurs
                 .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .Where(u => u.Telephone == telephone)
                .Where(u => u.Statut == true)
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();
        }

        public async Task<Utilisateur> CreateAsync(Utilisateur utilisateur)
        {
            utilisateur.ReferenceUtilisateur = Guid.NewGuid();
            utilisateur.DateCreation = DateTime.Now;
            utilisateur.Statut = true;
            utilisateur.IsConnecte = false;
            utilisateur.DoitChangerMotDePasse = true; // ✨ FORCER le changement de mot de passe
            
            // ✅ Générer DefaultUsername si non fourni
            if (string.IsNullOrWhiteSpace(utilisateur.DefaultUsername))
            {
                utilisateur.DefaultUsername = await _usernameGenerator.GenerateDefaultAsync();
            }
            
            // Sauvegarder le mot de passe en clair avant hashage (pour l'email)
            string motDePasseParDefaut = "123456"; // Mot de passe par défaut
            
            if (!string.IsNullOrEmpty(utilisateur.MotDePasseHash))
            {
                // Si un mot de passe est fourni, c'est celui-ci qu'on va hasher et envoyer par email
                motDePasseParDefaut = utilisateur.MotDePasseHash;
                utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(utilisateur.MotDePasseHash);
            }
            else
            {
                // Sinon, utiliser le mot de passe par défaut
                utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut);
            }
            
            _context.Utilisateurs.Add(utilisateur);
            await _context.SaveChangesAsync();
            
            // ✅ NOUVEAU : Envoyer l'email de bienvenue (si email fourni)
            if (!string.IsNullOrWhiteSpace(utilisateur.Email))
            {
                string nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}";
                
                // Récupérer le rôle et l'université
                var role = await _context.Roles.FindAsync(utilisateur.IdRole);
                var universite = await _context.Universites.FindAsync(utilisateur.IdUniversite);
                
                string nomRole = role?.Nom ?? "Utilisateur";
                string nomUniversite = universite?.NomUniversite ?? "Akademia";
                
                // Envoi asynchrone (ne bloque pas si échec)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _emailService.SendWelcomeEmailAsync(
                            utilisateur.Email,
                            nomComplet,
                            utilisateur.DefaultUsername ?? "",
                            utilisateur.Telephone ?? "",
                            motDePasseParDefaut,
                            nomRole,
                            nomUniversite
                        );
                    }
                    catch (Exception emailEx)
                    {
                        Console.WriteLine($"⚠️ Échec de l'envoi de l'email à {utilisateur.Email}: {emailEx.Message}");
                    }
                });
                
                Console.WriteLine($"📧 Email de bienvenue programmé pour {utilisateur.Email}");
            }
            else
            {
                Console.WriteLine($"⚠️ Aucun email fourni pour l'utilisateur. SMS sera envoyé ultérieurement.");
            }
            
            return utilisateur;
        }

        public async Task<Utilisateur> UpdateAsync(Utilisateur utilisateur)
        {
            var existingUtilisateur = await _context.Utilisateurs.FindAsync(utilisateur.IdUtilisateur);
            if (existingUtilisateur == null)
                return null;

            // Sauvegarder l'ancien mot de passe pour ne pas l'écraser
            var ancienMotDePasseHash = existingUtilisateur.MotDePasseHash;

            // Mettre à jour tous les champs sauf le mot de passe
            _context.Entry(existingUtilisateur).CurrentValues.SetValues(utilisateur);
            
            // Restaurer l'ancien mot de passe (il ne doit pas être modifié via cette méthode)
            existingUtilisateur.MotDePasseHash = ancienMotDePasseHash;

            await _context.SaveChangesAsync();
            return existingUtilisateur;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return false;

            _context.Utilisateurs.Remove(utilisateur);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Utilisateurs.AnyAsync(u => u.IdUtilisateur == id);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Utilisateurs.AnyAsync(u => u.Email == email);
        }

        public async Task<bool> ExistsByReferenceAsync(Guid reference)
        {
            return await _context.Utilisateurs.AnyAsync(u => u.ReferenceUtilisateur == reference);
        }

        public async Task<bool> AuthentifierAsync(string email, string motDePasse)
        {
            var utilisateur = await _context.Utilisateurs
                 .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .FirstOrDefaultAsync(u => u.Email == email || u.Telephone == email || u.NomUtilisateur == email);

            if (utilisateur == null)
                return false;

            // Vérifier si l'utilisateur est actif
            if (!utilisateur.Statut)
                return false;

            return BCrypt.Net.BCrypt.Verify(motDePasse, utilisateur.MotDePasseHash);
        }

        public async Task<bool> Authentificate(string email, string motDePasse)
        {
            var utilisateur = await _context.Utilisateurs
                 .Include(u => u.Role)
                 .Include(u => u.Universite)
                 .Include(u => u.Universite.Sites)
                .FirstOrDefaultAsync(u => u.Email == email || u.Telephone == email || u.NomUtilisateur == email);

            if (utilisateur == null)
                return false;

            // Vérifier si l'utilisateur est actif
            if (!utilisateur.Statut)
                return false;

            return BCrypt.Net.BCrypt.Verify(motDePasse, utilisateur.MotDePasseHash);
        }

        public async Task<bool> ChangerMotDePasseAsync(int id, string ancienMotDePasse, string nouveauMotDePasse)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return false;

            // Vérifier l'ancien mot de passe
            if (string.IsNullOrEmpty(utilisateur.MotDePasseHash))
                return false;

            bool ancienMotDePasseValide = BCrypt.Net.BCrypt.Verify(ancienMotDePasse, utilisateur.MotDePasseHash);
            if (!ancienMotDePasseValide)
                return false;

            // Changer le mot de passe
            utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(nouveauMotDePasse);
            
            // ✨ Mettre à jour le flag DoitChangerMotDePasse à false
            // Car l'utilisateur a changé son mot de passe
            utilisateur.DoitChangerMotDePasse = false;
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarquerCommeConnecteAsync(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return false;

            utilisateur.IsConnecte = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarquerCommeDeconnecteAsync(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return false;

            utilisateur.IsConnecte = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Notification>> GetNotificationsEnvoyeesAsync(int idUtilisateur)
        {
            return await _context.Notifications
                .Include(n => n.Destinataire)
                .Include(n => n.Site)
                .Where(n => n.IdExpediteur == idUtilisateur)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetNotificationsRecuesAsync(int idUtilisateur)
        {
            return await _context.Notifications
                .Include(n => n.Expediteur)
                .Include(n => n.Site)
                .Where(n => n.IdDestinataire == idUtilisateur)
                .OrderByDescending(n => n.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetMessagesEnvoyesAsync(int idUtilisateur)
        {
            return await _context.Messages
                .Include(m => m.IdDestinateur)
                .Include(m => m.GroupeMessage)
                .Where(m => m.IdExpediteur == idUtilisateur)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetMessagesRecusAsync(int idUtilisateur)
        {
            return await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.GroupeMessage)
                .Where(m => m.IdDestinateur == idUtilisateur)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();
        }

        public async Task<IEnumerable<Paiement>> GetPaiementsAsync(int idUtilisateur)
        {
            return await _context.Paiements
                .Include(p => p.Etudiant)
                .Include(p => p.Frais)
                .Where(p => p.IdUtilisateur == idUtilisateur)
                .OrderByDescending(p => p.DatePaiement)
                .ToListAsync();
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(id);
            if (utilisateur == null)
                return false;

            utilisateur.Statut = !utilisateur.Statut;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReinitialiserMotDePasseParAdminAsync(int idUtilisateur, string nouveauMotDePasse)
        {
            var utilisateur = await _context.Utilisateurs.FindAsync(idUtilisateur);
            if (utilisateur == null)
                return false;

            // Réinitialiser le mot de passe
            utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(nouveauMotDePasse);
            utilisateur.DoitChangerMotDePasse = true; // Forcer le changement au prochain login
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> ReinitialiserMotDePasseMasseAsync(int idUniversite, int idRole)
        {
            // Récupérer tous les utilisateurs de l'université avec le rôle spécifié
            var utilisateurs = await _context.Utilisateurs
                .Where(u => u.IdUniversite == idUniversite && u.IdRole == idRole && u.Statut == true)
                .ToListAsync();

            if (!utilisateurs.Any())
                return 0;

            // Générer un mot de passe par défaut (ex: "Password123!")
            var motDePasseParDefaut = "Password123!";
            var motDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut);

            int compteur = 0;
            foreach (var utilisateur in utilisateurs)
            {
                utilisateur.MotDePasseHash = motDePasseHash;
                utilisateur.DoitChangerMotDePasse = true; // Forcer le changement au prochain login
                compteur++;
            }

            await _context.SaveChangesAsync();
            return compteur;
        }


    }
}
