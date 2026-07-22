
using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace akademiaAPI.Services
{
    public class InscriptionService : IInscriptionRepository
    {
        private readonly akademiaDbContext _context;
        private readonly string _connectionString;
        private readonly IUsernameGeneratorService _usernameGenerator;
        private readonly IEmailService _emailService;

        public InscriptionService(akademiaDbContext context, IConfiguration configuration, IUsernameGeneratorService usernameGenerator, IEmailService emailService)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("AkademiaConnection");
            _usernameGenerator = usernameGenerator;
            _emailService = emailService;
        }

        public async Task<IEnumerable<Inscription>> GetAllAsync()
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.Site)
                .Include(i => i.AnneeAccademique)
                .Where(e => e.Statut == true)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }

        public async Task<Inscription> GetByIdAsync(int id)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.Site)
                .Include(i => i.AnneeAccademique)
             //   .Where(e => e.Statut == true)
                .FirstOrDefaultAsync(i => i.IdInscription == id);
        }

        public async Task<IEnumerable<Inscription>> GetBySiteAsync(int idSite)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.AnneeAccademique)
                .Where(i => i.IdSite == idSite)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
        public async Task<IEnumerable<Inscription>> GetByUniversiteAsync(int idUniversite)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.AnneeAccademique)
                .Include(i => i.Site)
                .ThenInclude(s => s.Universite)
                .Where(i => i.Site.IdUniversite == idUniversite)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
        public async Task<IEnumerable<Inscription>> GetByPromotionAsync(int idPromotion)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Site)
                .Include(i => i.AnneeAccademique)
                .Where(i => i.IdPromotion == idPromotion)
                .Where(e => e.Statut == true)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
        public async Task<IEnumerable<Inscription>> GetByAnneeAccademiqueAsync(int idAnneeAccademique)
        {
            return await _context.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.Promotion)
                .Include(i => i.Site)
                .Where(i => i.IdAnneeAccademique == idAnneeAccademique)
                .Where(e => e.Statut == true)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
        public async Task<IEnumerable<Inscription>> GetByEtudiantAsync(int idEtudiant)
        {
            return await _context.Inscriptions
                .Include(i => i.Promotion)
                .Include(i => i.Site)
                .Include(i => i.AnneeAccademique)
                .Where(i => i.IdEtudiant == idEtudiant)
                .Where(e => e.Statut == true)
                .OrderByDescending(i => i.DateInscription)
                .ToListAsync();
        }
        public string GenerateMatriculeEtudiant(string nomSite, CreateInscriptionDto inscriptionDto)
        {
            string matriculeEtudiant = string.Empty;

            // A. Les 3 premiers caractères du nom de l'école
            var motsSite = nomSite.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (motsSite.Length >= 3)
            {
                matriculeEtudiant += string.Concat(motsSite.Take(3).Select(m => char.ToUpper(m[0])));
            }
            else if (motsSite.Length == 2)
            {
                var mot1 = motsSite[0];
                var mot2 = motsSite[1];
                matriculeEtudiant += char.ToUpper(mot1[0]);
                matriculeEtudiant += mot1.Length > 1 ? char.ToUpper(mot1[1]) : 'X';
                matriculeEtudiant += char.ToUpper(mot2[0]);
            }
            else if (motsSite.Length == 1)
            {
                var mot = motsSite[0];
                matriculeEtudiant += mot.Length >= 3
                    ? mot.Substring(0, 3).ToUpper()
                    : mot.ToUpper().PadRight(3, 'X'); // Remplissage si trop court
            }

            // B. Initiales du nom et prénom de l'élève
            matriculeEtudiant += !string.IsNullOrWhiteSpace(inscriptionDto.NomEtudiant) ? char.ToUpper(inscriptionDto.NomEtudiant[0]) : 'X';
            matriculeEtudiant += !string.IsNullOrWhiteSpace(inscriptionDto.PrenomEtudiant) ? char.ToUpper(inscriptionDto.PrenomEtudiant[0]) : 'X';

            // C. Deux derniers chiffres de l'année en cours
            matriculeEtudiant += DateTime.Now.Year.ToString().Substring(2);

            // D. Initiale de la commune
            matriculeEtudiant += !string.IsNullOrWhiteSpace(inscriptionDto.CommuneEtudiant) ? char.ToUpper(inscriptionDto.CommuneEtudiant[0]) : 'X';

            // E. Initiale du quartier
            matriculeEtudiant += !string.IsNullOrWhiteSpace(inscriptionDto.QuartierEtudiant) ? char.ToUpper(inscriptionDto.QuartierEtudiant[0]) : 'X';

            // F. Initiale de l'avenue
            matriculeEtudiant += !string.IsNullOrWhiteSpace(inscriptionDto.AvenueEtudiant) ? char.ToUpper(inscriptionDto.AvenueEtudiant[0]) : 'X';

            return matriculeEtudiant;
        }
        public async Task<Inscription> UpdateAsync(Inscription inscription)
        {
            var existingInscription = await _context.Inscriptions.FindAsync(inscription.IdInscription);
            if (existingInscription == null)
                return null;

            _context.Entry(existingInscription).CurrentValues.SetValues(inscription);
            await _context.SaveChangesAsync();
            return existingInscription;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
                return false;

            _context.Inscriptions.Remove(inscription);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Inscriptions.AnyAsync(i => i.IdInscription == id);
        }
        // =============================================
        // NOUVELLE MÉTHODE SANS PROCÉDURE STOCKÉE
        // =============================================
        
        /// <summary>
        /// Crée une inscription simplifiée pour université (2 cas : Nouvel élève, Réinscription)
        /// </summary>
        public async Task<InscriptionResult> CreateInscriptionAsync(CreateInscriptionDto inscriptionDto)
        {
            var result = new InscriptionResult();

            // Utiliser la stratégie d'exécution pour MySQL qui supporte les transactions
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        int? newIdEtudiant = null;
                        int? newIdInscription = null;

                        // Vérifier si c'est une Réinscription
                        if (inscriptionDto.IdEtudiantExistant.HasValue && inscriptionDto.IdEtudiantExistant.Value > 0)
                        {
                            // Cas d'une Réinscription
                            inscriptionDto.Type = "Réinscription";
                            newIdEtudiant = inscriptionDto.IdEtudiantExistant.Value;

                            // Mettre à jour le statut de l'élève
                            var etudiant = await _context.Etudiants.FindAsync(inscriptionDto.IdEtudiantExistant.Value);
                            if (etudiant != null)
                            {
                                etudiant.Statut = true;
                                etudiant.IdPromotion = inscriptionDto.IdPromotion;
                                // Mettre à jour les infos tuteur si fournies
                                if (!string.IsNullOrEmpty(inscriptionDto.NomCompletTuteur))
                                    etudiant.NomCompletTuteur = inscriptionDto.NomCompletTuteur;
                                if (!string.IsNullOrEmpty(inscriptionDto.TelephoneTuteur))
                                    etudiant.TelephoneTuteur = inscriptionDto.TelephoneTuteur;
                                
                                await _context.SaveChangesAsync();
                            }

                            result.Message = "Réinscription effectuée avec succès.";
                        }
                        else
                        {
                            // Cas d'un nouvel élève
                            inscriptionDto.Type = "Inscription";

                            // Créer le nouvel Etudiant avec les infos tuteur intégrées
                            var nouvelEtudiant = new Etudiant
                            {
                                ReferenceEtudiant = Guid.NewGuid(),
                                EmailEtudiant = inscriptionDto.EmailEtudiant,
                                Nom = inscriptionDto.NomEtudiant,
                                Postnom = inscriptionDto.PostnomEtudiant,
                                Prenom = inscriptionDto.PrenomEtudiant,
                                NomComplet = $"{inscriptionDto.NomEtudiant} {inscriptionDto.PostnomEtudiant} {inscriptionDto.PrenomEtudiant}",
                                Genre = inscriptionDto.GenreEtudiant,
                                DateNaissance = inscriptionDto.DateNaissanceEtudiant,
                                LieuNaissance = inscriptionDto.LieuNaissanceEtudiant,
                                Nationalite = inscriptionDto.NationaliteEtudiant,
                                Commentaire = inscriptionDto.CommentaireEtudiant,
                                IdPromotion = inscriptionDto.IdPromotion,
                                Statut = true,
                                DateCreation = DateTime.Now,
                                PhotoUrl = inscriptionDto.PhotoEtudiantUrl,
                                Matricule = inscriptionDto.MatriculeEtudiant,
                                // Informations tuteur intégrées
                                NomCompletTuteur = inscriptionDto.NomCompletTuteur,
                                TelephoneTuteur = inscriptionDto.TelephoneTuteur,
                                // Champs d'adresse hérités
                                Province = inscriptionDto.ProvinceEtudiant,
                                Ville = inscriptionDto.VilleEtudiant,
                                Commune = inscriptionDto.CommuneEtudiant,
                                Quartier = inscriptionDto.QuartierEtudiant,
                                Avenue = inscriptionDto.AvenueEtudiant,
                                Numero = inscriptionDto.NumeroEtudiant
                            };

                            _context.Etudiants.Add(nouvelEtudiant);
                            await _context.SaveChangesAsync();
                            newIdEtudiant = nouvelEtudiant.IdEtudiant;

                            // Créer automatiquement un compte utilisateur pour l'étudiant
                            var utilisateurInfo = await CreateDefaultEtudiantUserAsync(nouvelEtudiant, inscriptionDto.IdSite);
                            result.CompteUtilisateur = utilisateurInfo;

                            result.Message = "Inscription effectuée avec succès.";
                        }

                        // Créer l'inscription
                        var inscription = new Inscription
                        {
                            Type = inscriptionDto.Type,
                            IdEtudiant = newIdEtudiant.Value,
                            IdSite = inscriptionDto.IdSite,
                            IdPromotion = inscriptionDto.IdPromotion,
                            IdAnneeAccademique = inscriptionDto.IdAnneeAccademique,
                            DateInscription = inscriptionDto.DateInscription,
                            StatutInscription = inscriptionDto.StatutInscription,
                            DateCreation = DateTime.Now
                        };

                        _context.Inscriptions.Add(inscription);
                        await _context.SaveChangesAsync();
                        newIdInscription = inscription.IdInscription;

                        // Assigner les valeurs de sortie
                        result.IdInscription = newIdInscription;
                        result.IdEtudiant = newIdEtudiant;
                        result.Success = true;

                        // Récupérer l'inscription complète avec les relations
                        if (result.Success && result.IdInscription.HasValue)
                        {
                            result.Inscription = await GetByIdAsync(result.IdInscription.Value);
                        }

                        await transaction.CommitAsync();
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        result.Success = false;
                        result.Message = $"Erreur lors de l'inscription : {ex.Message}";
                        result.IdInscription = null;
                        result.IdEtudiant = null;
                        throw; // Re-throw pour que la stratégie puisse gérer les retries
                    }
                }
            });

            return result;
        }

        /// <summary>
        /// Crée automatiquement un utilisateur Etudiant par défaut lors de l'inscription
        /// Applique la même logique que la création d'Admin pour une Université
        /// </summary>
        private async Task<UtilisateurInfo?> CreateDefaultEtudiantUserAsync(Etudiant etudiant, int idSite)
        {
            try
            {
                // Récupérer le rôle Etudiant
                var etudiantRole = await _context.Roles.FirstOrDefaultAsync(r => r.Nom == "Etudiant");
                if (etudiantRole == null)
                {
                    // Créer le rôle Etudiant s'il n'existe pas
                    etudiantRole = new Role
                    {
                        Nom = "Etudiant",
                        DateCreation = DateTime.Now
                    };
                    _context.Roles.Add(etudiantRole);
                    await _context.SaveChangesAsync();
                }

                // Récupérer l'IdUniversite via le Site
                var site = await _context.Sites
                    .Include(s => s.Universite)
                    .FirstOrDefaultAsync(s => s.IdSite == idSite);
                
                if (site == null || site.IdUniversite == null)
                {
                    Console.WriteLine($"Erreur: Site ou Université non trouvé pour IdSite {idSite}");
                    return null;
                }

                // ✅ NOUVEAU : Utiliser l'email de l'étudiant s'il est fourni
                // Sinon, utiliser une valeur par défaut vide (l'email n'est plus obligatoire)
                string email = etudiant.EmailEtudiant ?? "";
                
                // Générer le DefaultUsername pour l'étudiant
                // Format: {Matricule}{3 chiffres aléatoires}
                string defaultUsername = await _usernameGenerator.GenerateForEtudiantAsync(etudiant.Matricule ?? "");
                
                // Utiliser le téléphone du tuteur s'il existe, sinon une valeur par défaut
                string telephone = etudiant.TelephoneTuteur ?? "";
                
                // Le mot de passe par défaut est simple : 123456
                // L'utilisateur DOIT le changer à la première connexion
                string motDePasseParDefaut = "123456";
                
                // Créer l'utilisateur Etudiant par défaut
                var etudiantUser = new Utilisateur
                {
                    IdEtudiant = etudiant.IdEtudiant,
                    ReferenceUtilisateur = Guid.NewGuid(),
                    NomUtilisateur = etudiant.Nom,
                    PostNomUtilisateur = etudiant.Postnom,
                    PrenomUtilisateur = etudiant.Prenom,
                    Email = email,
                    DefaultUsername = defaultUsername,
                    Telephone = telephone,
                    PhotoUrl = etudiant.PhotoUrl,
                    LieuNaissance = etudiant.LieuNaissance,
                    DateNaissance = etudiant.DateNaissance,
                    Genre = etudiant.Genre,
                    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut),
                    Statut = true,
                    DateCreation = DateTime.Now,
                    IsConnecte = false,
                    DoitChangerMotDePasse = true, // ✨ FORCER le changement de mot de passe à la première connexion
                    IdRole = etudiantRole.IdRole,
                    IdUniversite = site.IdUniversite.Value,
                    // Copier l'adresse de l'étudiant
                    Province = etudiant.Province,
                    Ville = etudiant.Ville,
                    Commune = etudiant.Commune,
                    Quartier = etudiant.Quartier,
                    Avenue = etudiant.Avenue,
                    Numero = etudiant.Numero
                };

                _context.Utilisateurs.Add(etudiantUser);
                await _context.SaveChangesAsync();
                
                Console.WriteLine($"Utilisateur Etudiant créé pour '{etudiant.NomComplet}' - Email: {etudiantUser.Email}, Mot de passe: {motDePasseParDefaut}");
                
                // ✅ NOUVEAU : Envoyer l'email de bienvenue (si email fourni)
                if (!string.IsNullOrWhiteSpace(email))
                {
                    string nomComplet = $"{etudiantUser.PrenomUtilisateur} {etudiantUser.NomUtilisateur} {etudiantUser.PostNomUtilisateur}";
                    string nomUniversite = site.Universite?.NomUniversite ?? "Akademia";
                    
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
                                "Etudiant",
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
                    Console.WriteLine($"⚠️ Aucun email fourni pour l'étudiant '{etudiant.NomComplet}'. SMS sera envoyé ultérieurement.");
                }
                
                // Retourner les informations du compte créé
                return new UtilisateurInfo
                {
                    IdUtilisateur = etudiantUser.IdUtilisateur,
                    IdEtudiant = etudiantUser.IdEtudiant,
                    Email = etudiantUser.Email,
                    DefaultUsername = etudiantUser.DefaultUsername ?? "",
                    Telephone = etudiantUser.Telephone ?? "",
                    MotDePasseParDefaut = motDePasseParDefaut,
                    NomComplet = $"{etudiantUser.PrenomUtilisateur} {etudiantUser.NomUtilisateur} {etudiantUser.PostNomUtilisateur}",
                    Role = "Etudiant"
                };
            }
            catch (Exception ex)
            {
                // Log l'erreur mais ne pas faire échouer l'inscription
                Console.WriteLine($"Erreur lors de la création de l'utilisateur Etudiant par défaut: {ex.Message}");
                return null;
            }
        }
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var inscription = await _context.Inscriptions.FindAsync(id);
            if (inscription == null)
                return false;

            inscription.Statut = !inscription.Statut;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
