using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service de réinitialisation de mot de passe
    /// </summary>
    public class PasswordResetService : IPasswordResetService
    {
        private readonly akademiaDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<PasswordResetService> _logger;
        private static readonly Random _random = new Random();

        // Configuration
        private const int DUREE_VALIDITE_MINUTES = 15; // Code valide 15 minutes
        private const int MAX_TENTATIVES_PAR_HEURE = 5; // Max 5 demandes par heure par email
        private const int MAX_TENTATIVES_PAR_JOUR = 10; // Max 10 demandes par jour par email

        public PasswordResetService(
            akademiaDbContext context, 
            IEmailService emailService, 
            ILogger<PasswordResetService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        /// <summary>
        /// Demande une réinitialisation de mot de passe pour un utilisateur
        /// </summary>
        public async Task<DemanderResetMotDePasseResponse> DemanderResetMotDePasseAsync(
            string email, 
            string? adresseIP = null, 
            string? userAgent = null)
        {
            try
            {
                _logger.LogInformation($"🔐 Demande de réinitialisation de mot de passe pour l'email: {email}");

                // 1. Vérifier que l'email existe dans la base de données
                _logger.LogInformation($"🔍 Recherche de l'utilisateur avec l'email: {email}");
                
                // D'abord, chercher sans condition sur le statut pour diagnostiquer
                var utilisateurTest = await _context.Utilisateurs
                    .FirstOrDefaultAsync(u => u.Email == email);
                
                if (utilisateurTest == null)
                {
                    _logger.LogWarning($"❌ Aucun utilisateur trouvé avec l'email: {email}");
                }
                else
                {
                    _logger.LogInformation($"✅ Utilisateur trouvé: ID={utilisateurTest.IdUtilisateur}, Statut={utilisateurTest.Statut}, Email={utilisateurTest.Email}");
                }

                // Maintenant, chercher avec la condition de statut
                var utilisateur = await _context.Utilisateurs
                    .FirstOrDefaultAsync(u => u.Email == email && u.Statut == true);

                if (utilisateur == null)
                {
                    _logger.LogWarning($"⚠️ Tentative de réinitialisation pour un email inexistant ou utilisateur inactif: {email}");
                    // Pour des raisons de sécurité, on ne révèle pas si l'email existe ou non
                    return new DemanderResetMotDePasseResponse
                    {
                        Success = true, // On retourne toujours true pour la sécurité
                        Message = $"Si cet email existe dans notre système, vous recevrez un code de récupération.",
                        DureeValiditeMinutes = DUREE_VALIDITE_MINUTES
                    };
                }

                _logger.LogInformation($"✅ Utilisateur trouvé et actif: ID={utilisateur.IdUtilisateur}, Nom={utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur}");

                // 2. Vérifier les limites de taux (rate limiting)
                var limiteDepassee = await VerifierLimitesTauxAsync(email);
                if (limiteDepassee)
                {
                    _logger.LogWarning($"⚠️ Limite de taux dépassée pour l'email: {email}");
                    return new DemanderResetMotDePasseResponse
                    {
                        Success = false,
                        Message = "Trop de demandes de réinitialisation. Veuillez attendre avant de réessayer."
                    };
                }

                // 3. Invalider tous les tokens actifs pour cet utilisateur (sécurité)
                await InvaliderTokensUtilisateurAsync(utilisateur.IdUtilisateur);

                // 4. Générer un nouveau code de récupération
                string code = GenererCodeRecuperation();
                var dateExpiration = DateTime.Now.AddMinutes(DUREE_VALIDITE_MINUTES);

                // 5. Créer le token de réinitialisation
                var resetToken = new PasswordResetToken
                {
                    Code = code,
                    Email = email,
                    IdUtilisateur = utilisateur.IdUtilisateur,
                    DateCreation = DateTime.Now,
                    DateExpiration = dateExpiration,
                    EstUtilise = false,
                    AdresseIP = adresseIP,
                    UserAgent = userAgent
                };

                _context.PasswordResetTokens.Add(resetToken);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Code de réinitialisation généré pour {email}: {code}");

                // 6. Envoyer l'email avec le code (en arrière-plan)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        string nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}";
                        await _emailService.SendPasswordResetEmailAsync(email, nomComplet, code);
                        _logger.LogInformation($"📧 Email de réinitialisation envoyé à {email}");
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogError(emailEx, $"❌ Échec de l'envoi de l'email de réinitialisation à {email}");
                    }
                });

                return new DemanderResetMotDePasseResponse
                {
                    Success = true,
                    Message = $"Un code de récupération a été envoyé à votre adresse email.",
                    DureeValiditeMinutes = DUREE_VALIDITE_MINUTES,
                    DateExpiration = dateExpiration
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur lors de la demande de réinitialisation pour {email}");
                return new DemanderResetMotDePasseResponse
                {
                    Success = false,
                    Message = "Une erreur est survenue. Veuillez réessayer plus tard."
                };
            }
        }

        /// <summary>
        /// Réinitialise le mot de passe d'un utilisateur avec un code de récupération
        /// </summary>
        public async Task<ReinitialiserMotDePasseResponse> ReinitialiserMotDePasseAsync(
            ReinitialiserMotDePasseRequest request)
        {
            try
            {
                _logger.LogInformation($"🔐 Tentative de réinitialisation de mot de passe pour {request.Email}");

                // 1. Vérifier que l'utilisateur existe
                var utilisateur = await _context.Utilisateurs
                    .Include(u => u.Role)
                    .Include(u => u.Universite)
                    .FirstOrDefaultAsync(u => u.Email == request.Email && u.Statut == true);

                if (utilisateur == null)
                {
                    return new ReinitialiserMotDePasseResponse
                    {
                        Success = false,
                        Message = "Utilisateur non trouvé."
                    };
                }

                // 2. Vérifier le code de récupération
                var resetToken = await _context.PasswordResetTokens
                    .FirstOrDefaultAsync(t => 
                        t.Email == request.Email && 
                        t.Code == request.CodeRecuperation && 
                        t.IdUtilisateur == utilisateur.IdUtilisateur);

                if (resetToken == null)
                {
                    _logger.LogWarning($"⚠️ Code de récupération invalide pour {request.Email}: {request.CodeRecuperation}");
                    return new ReinitialiserMotDePasseResponse
                    {
                        Success = false,
                        Message = "Code de récupération invalide."
                    };
                }

                // 3. Vérifier que le token est encore valide
                if (!resetToken.EstValide)
                {
                    string message = resetToken.EstUtilise 
                        ? "Ce code de récupération a déjà été utilisé." 
                        : "Ce code de récupération a expiré.";
                    
                    _logger.LogWarning($"⚠️ Token invalide pour {request.Email}: {message}");
                    return new ReinitialiserMotDePasseResponse
                    {
                        Success = false,
                        Message = message
                    };
                }

                // 4. Marquer le token comme utilisé
                resetToken.EstUtilise = true;
                resetToken.DateUtilisation = DateTime.Now;

                // 5. Mettre à jour le mot de passe de l'utilisateur
                utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(request.NouveauMotDePasse);
                utilisateur.DoitChangerMotDePasse = false; // Le mot de passe a été changé

                await _context.SaveChangesAsync();

                _logger.LogInformation($"✅ Mot de passe réinitialisé avec succès pour {request.Email}");

                // 6. Envoyer l'email de confirmation (en arrière-plan)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        string nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}";
                        await _emailService.SendPasswordChangedConfirmationEmailAsync(
                            request.Email, 
                            nomComplet, 
                            DateTime.Now
                        );
                        _logger.LogInformation($"📧 Email de confirmation de changement de mot de passe envoyé à {request.Email}");
                    }
                    catch (Exception emailEx)
                    {
                        _logger.LogError(emailEx, $"❌ Échec de l'envoi de l'email de confirmation à {request.Email}");
                    }
                });

                // 7. Préparer la réponse
                var utilisateurInfo = new UtilisateurInfo
                {
                    IdUtilisateur = utilisateur.IdUtilisateur,
                    Email = utilisateur.Email ?? "",
                    Telephone = utilisateur.Telephone ?? "",
                    NomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur} {utilisateur.PostNomUtilisateur}",
                    Role = utilisateur.Role?.Nom ?? ""
                };

                return new ReinitialiserMotDePasseResponse
                {
                    Success = true,
                    Message = "Votre mot de passe a été réinitialisé avec succès. Vous pouvez maintenant vous connecter.",
                    Utilisateur = utilisateurInfo
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur lors de la réinitialisation pour {request.Email}");
                return new ReinitialiserMotDePasseResponse
                {
                    Success = false,
                    Message = "Une erreur est survenue lors de la réinitialisation. Veuillez réessayer."
                };
            }
        }

        /// <summary>
        /// Vérifie la validité d'un code de récupération
        /// </summary>
        public async Task<VerifierCodeRecuperationResponse> VerifierCodeRecuperationAsync(
            VerifierCodeRecuperationRequest request)
        {
            try
            {
                var resetToken = await _context.PasswordResetTokens
                    .FirstOrDefaultAsync(t => 
                        t.Email == request.Email && 
                        t.Code == request.CodeRecuperation);

                if (resetToken == null)
                {
                    return new VerifierCodeRecuperationResponse
                    {
                        EstValide = false,
                        Message = "Code de récupération invalide."
                    };
                }

                if (!resetToken.EstValide)
                {
                    string message = resetToken.EstUtilise 
                        ? "Ce code a déjà été utilisé." 
                        : "Ce code a expiré.";
                    
                    return new VerifierCodeRecuperationResponse
                    {
                        EstValide = false,
                        Message = message
                    };
                }

                return new VerifierCodeRecuperationResponse
                {
                    EstValide = true,
                    Message = "Code de récupération valide.",
                    DureeVieRestanteMinutes = (int)resetToken.DureeVieRestante.TotalMinutes,
                    DateExpiration = resetToken.DateExpiration
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"❌ Erreur lors de la vérification du code pour {request.Email}");
                return new VerifierCodeRecuperationResponse
                {
                    EstValide = false,
                    Message = "Une erreur est survenue lors de la vérification."
                };
            }
        }

        /// <summary>
        /// Génère un code de récupération unique à 6 chiffres
        /// </summary>
        public string GenererCodeRecuperation()
        {
            return _random.Next(100000, 999999).ToString();
        }

        /// <summary>
        /// Vérifie les limites de taux (rate limiting)
        /// </summary>
        private async Task<bool> VerifierLimitesTauxAsync(string email)
        {
            var maintenant = DateTime.Now;
            var ilYUneHeure = maintenant.AddHours(-1);
            var ilYUnJour = maintenant.AddDays(-1);

            // Vérifier les demandes de la dernière heure
            var demandesHeure = await _context.PasswordResetTokens
                .CountAsync(t => t.Email == email && t.DateCreation >= ilYUneHeure);

            if (demandesHeure >= MAX_TENTATIVES_PAR_HEURE)
            {
                _logger.LogWarning($"⚠️ Limite horaire dépassée pour {email}: {demandesHeure} demandes");
                return true;
            }

            // Vérifier les demandes des dernières 24h
            var demandesJour = await _context.PasswordResetTokens
                .CountAsync(t => t.Email == email && t.DateCreation >= ilYUnJour);

            if (demandesJour >= MAX_TENTATIVES_PAR_JOUR)
            {
                _logger.LogWarning($"⚠️ Limite journalière dépassée pour {email}: {demandesJour} demandes");
                return true;
            }

            return false;
        }

        /// <summary>
        /// Nettoie les tokens expirés (maintenance)
        /// </summary>
        public async Task<int> NettoyerTokensExpiresAsync()
        {
            var maintenant = DateTime.Now;
            var tokensExpires = await _context.PasswordResetTokens
                .Where(t => t.DateExpiration < maintenant)
                .ToListAsync();

            if (tokensExpires.Any())
            {
                _context.PasswordResetTokens.RemoveRange(tokensExpires);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"🧹 {tokensExpires.Count} tokens expirés supprimés");
            }

            return tokensExpires.Count;
        }

        /// <summary>
        /// Invalide tous les tokens actifs pour un utilisateur (sécurité)
        /// </summary>
        public async Task<int> InvaliderTokensUtilisateurAsync(int idUtilisateur)
        {
            var tokensActifs = await _context.PasswordResetTokens
                .Where(t => t.IdUtilisateur == idUtilisateur && !t.EstUtilise && t.DateExpiration > DateTime.Now)
                .ToListAsync();

            foreach (var token in tokensActifs)
            {
                token.EstUtilise = true;
                token.DateUtilisation = DateTime.Now;
            }

            if (tokensActifs.Any())
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation($"🔒 {tokensActifs.Count} tokens invalidés pour l'utilisateur {idUtilisateur}");
            }

            return tokensActifs.Count;
        }
    }
}
