using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class UniversiteService : IUniversiteRepository
    {
        private readonly akademiaDbContext _context;
        private readonly IEmailService _emailService;

        public UniversiteService(akademiaDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<IEnumerable<Universite>> GetAllAsync()
        {
            return await _context.Universites
                .Include(u => u.Sites)
                .Where(u => u.Statut == true)
                .ToListAsync();
        }

        public async Task<Universite?> GetByIdAsync(int id)
        {
            return await _context.Universites
                .Include(u => u.Sites)
                .Where(u => u.Statut == true)
                .FirstOrDefaultAsync(u => u.IdUniversite == id);
        }

        public async Task<Universite> CreateAsync(Universite universite)
        {
            universite.DateCreation = DateTime.Now;
            _context.Universites.Add(universite);
            await _context.SaveChangesAsync();
            
            // Créer automatiquement un utilisateur Admin pour cette université
            await CreateDefaultAdminUserAsync(universite);
            
            return universite;
        }

        public async Task<Universite?> UpdateAsync(int id, Universite universite)
        {
            var existingUniversite = await _context.Universites.FindAsync(id);
            if (existingUniversite == null)
                return null;

            existingUniversite.NomUniversite = universite.NomUniversite;
            existingUniversite.Description = universite.Description;
            existingUniversite.Logo = universite.Logo;
            existingUniversite.Telephone = universite.Telephone;
            existingUniversite.EmailContact = universite.EmailContact;
            existingUniversite.SiteWeb = universite.SiteWeb;

            await _context.SaveChangesAsync();
            return existingUniversite;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var universite = await _context.Universites.FindAsync(id);
            if (universite == null)
                return false;

            _context.Universites.Remove(universite);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Universites.AnyAsync(u => u.IdUniversite == id);
        }

        public async Task<Universite?> GetByNomAsync(string nom)
        {
            return await _context.Universites
                .Include(u => u.Sites)
                .FirstOrDefaultAsync(u => u.NomUniversite == nom);
        }

        public async Task<bool> ExistsByNomAsync(string nom)
        {
            return await _context.Universites.AnyAsync(u => u.NomUniversite == nom);
        }

        public async Task<IEnumerable<Utilisateur>> GetUtilisateursAsync(int idUniversite)
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                .Where(u => u.IdUniversite == idUniversite)
                .Where(e => e.Statut == true)
                .ToListAsync();
        }

        public async Task<IEnumerable<Utilisateur>> GetAdminUsersAsync(int idUniversite)
        {
            return await _context.Utilisateurs
                .Include(u => u.Role)
                .Include(u => u.Universite)
                .Where(u => u.IdUniversite == idUniversite)
                .Where(u => u.Role!.Nom == "Admin")
                .Where(u => u.Statut == true)
                .OrderBy(u => u.NomUtilisateur)
                .ThenBy(u => u.PostNomUtilisateur)
                .ThenBy(u => u.PrenomUtilisateur)
                .ToListAsync();
        }

        /// <summary>
        /// Crée automatiquement un utilisateur Admin par défaut pour l'université
        /// </summary>
        private async Task CreateDefaultAdminUserAsync(Universite universite)
        {
            try
            {
                // Récupérer le rôle Admin
                var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Nom == "Admin");
                if (adminRole == null)
                {
                    // Créer le rôle Admin s'il n'existe pas
                    adminRole = new Role
                    {
                        Nom = "Admin",
                        DateCreation = DateTime.Now
                    };
                    _context.Roles.Add(adminRole);
                    await _context.SaveChangesAsync();
                }

                // Générer un nom d'utilisateur basé sur le nom de l'université
                string nomUniversite = universite.NomUniversite?.Trim().Replace(" ", "").ToLower() ?? "admin";
                
                // ✅ NOUVEAU : Utiliser l'email de contact de l'université s'il est fourni
                // Sinon, utiliser une valeur par défaut vide (l'email n'est plus obligatoire)
                string email = universite.EmailContact ?? "";
                
                // Mot de passe par défaut
                string motDePasseParDefaut = "Admin";
                
                // Créer l'utilisateur Admin par défaut
                var adminUser = new Utilisateur
                {
                    ReferenceUtilisateur = Guid.NewGuid(),
                    NomUtilisateur = nomUniversite,
                    PostNomUtilisateur = "Administrateur",
                    PrenomUtilisateur = "Admin",
                    Email = email,
                    DefaultUsername = $"admin{universite.IdUniversite}",
                    Telephone = universite.Telephone ?? "",
                    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut),
                    Statut = true,
                    DateCreation = DateTime.Now,
                    IsConnecte = false,
                    DoitChangerMotDePasse = true, // ✨ FORCER le changement de mot de passe
                    IdRole = adminRole.IdRole,
                    IdUniversite = universite.IdUniversite
                };

                _context.Utilisateurs.Add(adminUser);
                await _context.SaveChangesAsync();
                
                Console.WriteLine($"Utilisateur Admin créé pour l'université '{universite.NomUniversite}' - Email: {adminUser.Email}, Mot de passe: {motDePasseParDefaut}");
                
                // ✅ NOUVEAU : Envoyer l'email de bienvenue (si email fourni)
                if (!string.IsNullOrWhiteSpace(email))
                {
                    string nomCompletAdmin = $"{adminUser.PrenomUtilisateur} {adminUser.PostNomUtilisateur}";
                    
                    // Envoi asynchrone (ne bloque pas si échec)
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _emailService.SendWelcomeEmailAsync(
                                email,
                                nomCompletAdmin,
                                adminUser.DefaultUsername ?? "",
                                adminUser.Telephone ?? "",
                                motDePasseParDefaut,
                                "Admin",
                                universite.NomUniversite ?? "Akademia"
                            );
                        }
                        catch (Exception emailEx)
                        {
                            Console.WriteLine($"⚠️ Échec de l'envoi de l'email à {email}: {emailEx.Message}");
                        }
                    });
                    
                    Console.WriteLine($"📧 Email de bienvenue programmé pour {email}");
                }
                else
                {
                    Console.WriteLine($"⚠️ Aucun email fourni pour l'université '{universite.NomUniversite}'. SMS sera envoyé ultérieurement.");
                }
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne pas faire échouer la création de l'université
                Console.WriteLine($"Erreur lors de la création de l'utilisateur Admin par défaut: {ex.Message}");
            }
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var universite = await _context.Universites.FindAsync(id);
            if (universite == null)
                return false;

            // Sauvegarder le nouveau statut
            var nouveauStatut = !universite.Statut;
            universite.Statut = nouveauStatut;

            // Si on désactive l'université, désactiver aussi tous les utilisateurs et sites associés
            if (!nouveauStatut)
            {
                // Désactiver tous les utilisateurs de cette université
                var utilisateurs = await _context.Utilisateurs
                    .Where(u => u.IdUniversite == id)
                    .ToListAsync();
                
                foreach (var utilisateur in utilisateurs)
                {
                    utilisateur.Statut = false;
                }

                // Désactiver tous les sites de cette université
                var sites = await _context.Sites
                    .Where(s => s.IdUniversite == id)
                    .ToListAsync();
                
                foreach (var site in sites)
                {
                    site.Statut = false;
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
