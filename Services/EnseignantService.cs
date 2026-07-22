using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;

namespace akademiaAPI.Services
{
    public class EnseignantService : IEnseignantRepository
    {
        private readonly akademiaDbContext _context;
        private readonly IUsernameGeneratorService _usernameGenerator;
        private readonly IEmailService _emailService;

        public EnseignantService(akademiaDbContext context, IUsernameGeneratorService usernameGenerator, IEmailService emailService)
        {
            _context = context;
            _usernameGenerator = usernameGenerator;
            _emailService = emailService;
        }

        public async Task<IEnumerable<Enseignant>> GetAllAsync()
        {
            return await _context.Enseignants
                .Include(e => e.Universite)
                .Where(e => e.Statut == true)
                .OrderByDescending(e => e.DateCreation)
                .ToListAsync();
        }

        public async Task<Enseignant> GetByIdAsync(int id)
        {
            return await _context.Enseignants
                .Include(e => e.Universite)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.IdEnseignant == id);
        }

        public async Task<Enseignant> GetByMatriculeAsync(string matricule)
        {
            return await _context.Enseignants
                .Include(e => e.Universite)
                .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(e => e.Matricule == matricule);
        }

        public async Task<IEnumerable<Enseignant>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Enseignants
                .Where(e => e.IdUniversite == idUniversite)
                .Where(e => e.Statut == true)
                .OrderByDescending(e => e.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Enseignant>> GetBySpecialiteAsync(string specialite)
        {
            return await _context.Enseignants
                .Where(e => e.Specialite == specialite)
                .Where(e => e.Statut == true)
                .OrderByDescending(e => e.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Enseignant>> GetByTypeEngagementAsync(string typeEngagement)
        {
            return await _context.Enseignants
                .Where(e => e.TypeEngagement == typeEngagement)
                .Where(e => e.Statut == true)
                .OrderByDescending(e => e.DateCreation)
                .ToListAsync();
        }

        public async Task<IEnumerable<Enseignant>> GetByStatutAsync(bool statut)
        {
            return await _context.Enseignants
                .Include(e => e.Universite)
                .Where(e => e.Statut == statut)
                .OrderByDescending(e => e.DateCreation)
                .ToListAsync();
        }

        public async Task<Enseignant> CreateAsync(Enseignant enseignant)
        {
            enseignant.DateCreation = DateTime.Now;
            
            _context.Enseignants.Add(enseignant);
            await _context.SaveChangesAsync();
            
            // Créer automatiquement un compte utilisateur pour l'enseignant
            await CreateDefaultEnseignantUserAsync(enseignant);
            
            return enseignant;
        }
        
        /// <summary>
        /// Crée automatiquement un utilisateur Enseignant par défaut lors de la création
        /// Applique la même logique que pour les étudiants
        /// </summary>
        private async Task<UtilisateurInfo?> CreateDefaultEnseignantUserAsync(Enseignant enseignant)
        {
            try
            {
                // Récupérer le rôle Enseignant
                var enseignantRole = await _context.Roles.FirstOrDefaultAsync(r => r.Nom == "Enseignant");
                if (enseignantRole == null)
                {
                    // Créer le rôle Enseignant s'il n'existe pas
                    enseignantRole = new Role
                    {
                        Nom = "Enseignant",
                        DateCreation = DateTime.Now
                    };
                    _context.Roles.Add(enseignantRole);
                    await _context.SaveChangesAsync();
                }

                // ✅ NOUVEAU : Utiliser l'email de l'enseignant s'il est fourni
                // Sinon, utiliser une valeur par défaut vide (l'email n'est plus obligatoire)
                string email = enseignant.EmailEnseignant ?? "";
                
                // Générer le DefaultUsername pour l'enseignant
                // Format: {Matricule}{3 chiffres aléatoires}
                string defaultUsername = await _usernameGenerator.GenerateForEtudiantAsync(enseignant.Matricule ?? "");
                
                // Utiliser le téléphone de l'enseignant s'il existe
                string telephone = enseignant.TelephoneEnseignant ?? "";
                
                // Le mot de passe par défaut est simple : 123456
                // L'utilisateur DOIT le changer à la première connexion
                string motDePasseParDefaut = "123456";
                
                // Créer l'utilisateur Enseignant par défaut
                var enseignantUser = new Utilisateur
                {
                    IdEnseignant = enseignant.IdEnseignant,
                    ReferenceUtilisateur = Guid.NewGuid(),
                    NomUtilisateur = enseignant.Nom,
                    PostNomUtilisateur = enseignant.Postnom,
                    PrenomUtilisateur = enseignant.Prenom,
                    Email = email,
                    DefaultUsername = defaultUsername,
                    Telephone = telephone,
                    PhotoUrl = enseignant.PhotoUrl,
                    LieuNaissance = "", // Les enseignants n'ont pas de lieu de naissance dans le modèle
                    DateNaissance = enseignant.DateNaissance,
                    Genre = enseignant.Genre,
                    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut),
                    Statut = true,
                    DateCreation = DateTime.Now,
                    IsConnecte = false,
                    DoitChangerMotDePasse = true, // ✨ FORCER le changement de mot de passe à la première connexion
                    IdRole = enseignantRole.IdRole,
                    IdUniversite = enseignant.IdUniversite ?? 1, // Utiliser l'université de l'enseignant
                    // Copier l'adresse de l'enseignant
                    Province = enseignant.Province,
                    Ville = enseignant.Ville,
                    Commune = enseignant.Commune,
                    Quartier = enseignant.Quartier,
                    Avenue = enseignant.Avenue,
                    Numero = enseignant.Numero
                };

                _context.Utilisateurs.Add(enseignantUser);
                await _context.SaveChangesAsync();
                
                Console.WriteLine($"Utilisateur Enseignant créé pour '{enseignant.Nom} {enseignant.Prenom}' - Email: {enseignantUser.Email}, Mot de passe: {motDePasseParDefaut}");
                
                // ✅ NOUVEAU : Envoyer l'email de bienvenue (si email fourni)
                if (!string.IsNullOrWhiteSpace(email))
                {
                    string nomComplet = $"{enseignantUser.PrenomUtilisateur} {enseignantUser.NomUtilisateur} {enseignantUser.PostNomUtilisateur}";
                    
                    // Récupérer le nom de l'université
                    var universite = await _context.Universites.FindAsync(enseignant.IdUniversite);
                    string nomUniversite = universite?.NomUniversite ?? "Akademia";
                    
                    // Envoi asynchrone (ne bloque pas si échec)
                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await _emailService.SendWelcomeEmailAsync(
                                email,
                                nomComplet,
                                defaultUsername,
                                telephone,
                                motDePasseParDefaut,
                                "Enseignant",
                                nomUniversite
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
                    Console.WriteLine($"⚠️ Aucun email fourni pour l'enseignant '{enseignant.Nom} {enseignant.Prenom}'. SMS sera envoyé ultérieurement.");
                }
                
                // Retourner les informations du compte créé
                return new UtilisateurInfo
                {
                    IdUtilisateur = enseignantUser.IdUtilisateur,
                    IdEnseignant = enseignant.IdEnseignant,
                    Email = enseignantUser.Email,
                    Telephone = enseignantUser.Telephone ?? "",
                    MotDePasseParDefaut = motDePasseParDefaut,
                    NomComplet = $"{enseignantUser.PrenomUtilisateur} {enseignantUser.NomUtilisateur} {enseignantUser.PostNomUtilisateur}",
                    Role = "Enseignant"
                };
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne pas faire échouer la création de l'enseignant
                Console.WriteLine($"Erreur lors de la création de l'utilisateur Enseignant par défaut: {ex.Message}");
                return null;
            }
        }

        public async Task<Enseignant> UpdateAsync(Enseignant enseignant)
        {
            var existingEnseignant = await _context.Enseignants.FindAsync(enseignant.IdEnseignant);
            if (existingEnseignant == null)
                return null;

            _context.Entry(existingEnseignant).CurrentValues.SetValues(enseignant);
            await _context.SaveChangesAsync();
            return existingEnseignant;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var enseignant = await _context.Enseignants.FindAsync(id);
            if (enseignant == null)
                return false;

            _context.Enseignants.Remove(enseignant);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Enseignants.AnyAsync(e => e.IdEnseignant == id);
        }

        public async Task<bool> ExistsByMatriculeAsync(string matricule)
        {
            return await _context.Enseignants.AnyAsync(e => e.Matricule == matricule);
        }

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var enseignant = await _context.Enseignants.FindAsync(id);
            if (enseignant == null)
                return false;

            enseignant.Statut = !enseignant.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
