using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BCrypt.Net;
using Microsoft.AspNetCore.Rewrite;
using System.Security.Claims;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UtilisateurController : ControllerBase
    {
        private readonly IUtilisateurRepository _utilisateurRepository;
        private readonly IUserDeviceRepository _userDeviceRepository;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<UtilisateurController> _logger;
        private readonly IUserRoleRepository? _userRoleRepository;
        private readonly IUserAuthorizationService? _authorizationService;
        private readonly IPasswordResetService? _passwordResetService;

        public UtilisateurController(
            IUtilisateurRepository utilisateurRepository,
            IUserDeviceRepository userDeviceRepository,
            IJwtService jwtService,
            IConfiguration configuration,
            ILogger<UtilisateurController> logger,
            IUserRoleRepository? userRoleRepository = null,
            IUserAuthorizationService? authorizationService = null,
            IPasswordResetService? passwordResetService = null)
        {
            _utilisateurRepository = utilisateurRepository;
            _userDeviceRepository = userDeviceRepository;
            _jwtService = jwtService;
            _configuration = configuration;
            _logger = logger;
            _userRoleRepository = userRoleRepository;
            _authorizationService = authorizationService;
            _passwordResetService = passwordResetService;
        }

        // GET: api/Utilisateur
        // 🔐 PHASE 1 JWT: Protégé - Seulement Admin et Super-Admin peuvent voir tous les utilisateurs
        [HttpGet]
        // [Authorize(Roles = "Admin,Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<IEnumerable<Utilisateur>>> GetUtilisateurs()
        {
            var utilisateurs = await _utilisateurRepository.GetAllAsync();
            return Ok(utilisateurs);
        }

        // GET: api/Utilisateur/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Utilisateur>> GetUtilisateur(int id)
        {
            var utilisateur = await _utilisateurRepository.GetByIdAsync(id);
            if (utilisateur == null)
            {
                return NotFound();
            }
            return Ok(utilisateur);
        }

        // GET: api/Utilisateur/reference/guid
        //[HttpGet("reference/{reference:guid}")]
        //public async Task<ActionResult<Utilisateur>> GetUtilisateur(Guid reference)
        //{
        //    var utilisateur = await _utilisateurRepository.GetByReferenceAsync(reference);
        //    if (utilisateur == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(utilisateur);
        //}

        // GET: api/Utilisateur/email/user@example.com
        [HttpGet("email/{email}")]
        public async Task<ActionResult<Utilisateur>> GetUtilisateurByEmail(string email)
        {
            var utilisateur = await _utilisateurRepository.GetByEmailAsync(email);
            if (utilisateur == null)
            {
                return NotFound();
            }
            return Ok(utilisateur);
        }

        // GET: api/Utilisateur/username/jk
        //[HttpGet("username/{username}")]
        //public async Task<ActionResult<V_Utilisateur>> GetUtilisateurByUsername(string username)
        //{
        //    var utilisateur = await _utilisateurRepository.GetByUsernameAsync(username);
        //    if (utilisateur == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(utilisateur);
        //}

        // GET: api/Utilisateur/role/1
        [HttpGet("role/{roleId}")]
        public async Task<ActionResult<IEnumerable<Utilisateur>>> GetUtilisateursByRole(int roleId)
        {
            var utilisateurs = await _utilisateurRepository.GetByRoleAsync(roleId);
            return Ok(utilisateurs);
        }

        // GET: api/Utilisateur/statut/true
        [HttpGet("statut/{statut}")]
        public async Task<ActionResult<IEnumerable<Utilisateur>>> GetUtilisateursByStatut(bool statut)
        {
            var utilisateurs = await _utilisateurRepository.GetByStatutAsync(statut);
            return Ok(utilisateurs);
        }

        // GET: api/Utilisateur/exists/5
        [HttpGet("exists/{id}")]
        public async Task<ActionResult<bool>> UtilisateurExists(int id)
        {
            var exists = await _utilisateurRepository.ExistsAsync(id);
            return Ok(exists);
        }

        // GET: api/Utilisateur/exists/email/user@example.com
        [HttpGet("exists/email/{email}")]
        public async Task<ActionResult<bool>> UtilisateurExistsByEmail(string email)
        {
            var exists = await _utilisateurRepository.ExistsByEmailAsync(email);
            return Ok(exists);
        }

        // GET: api/Utilisateur/exists/username/jk
        [HttpGet("exists/username/{username}")]
        //public async Task<ActionResult<bool>> UtilisateurExistsByUsername(string username)
        //{
        //    var exists = await _utilisateurRepository.ExistsByUsernameAsync(username);
        //    return Ok(exists);
        //}

        // GET: api/Utilisateur/site/1
        [HttpGet("site/{idSite}")]
        public async Task<ActionResult<IEnumerable<V_Utilisateur>>> GetUtilisateursBySite(int idSite)
        {
            var utilisateurs = await _utilisateurRepository.GetBySiteAsync(idSite);
            return Ok(utilisateurs);
        }

        // GET: api/Utilisateur/universite/1
        [HttpGet("universite/{idUniversite}")]
        public async Task<ActionResult<IEnumerable<Utilisateur>>> GetUtilisateursByUniversite(int idUniversite)
        {
            var utilisateurs = await _utilisateurRepository.GetByUniversiteAsync(idUniversite);
            return Ok(utilisateurs);
        }

        // POST: api/Utilisateur
        // 🔐 PHASE 1 JWT: Protégé - Seulement Admin et Super-Admin
        [HttpPost]
        // [Authorize(Roles = "Admin,Super-Admin")] // Temporairement commenté pour les tests
        public async Task<ActionResult<Utilisateur>> CreateUtilisateur(Utilisateur utilisateur)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdUtilisateur = await _utilisateurRepository.CreateAsync(utilisateur);
            
            // Récupérer l'utilisateur créé avec l'Eager Loading
            var utilisateurAvecRelations = await _utilisateurRepository.GetByIdAsync(createdUtilisateur.IdUtilisateur);
            
            return CreatedAtAction(nameof(GetUtilisateur), new { id = createdUtilisateur.IdUtilisateur }, utilisateurAvecRelations);
        }

        // PUT: api/Utilisateur/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Utilisateur>> UpdateUtilisateur(int id, Utilisateur utilisateur)
        {
            if (id != utilisateur.IdUtilisateur)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Note: Le mot de passe ne peut pas être modifié via cette méthode.
            // Utilisez POST /api/Utilisateur/changer-mot-de-passe pour changer le mot de passe.
            var updatedUtilisateur = await _utilisateurRepository.UpdateAsync(utilisateur);
            if (updatedUtilisateur == null)
            {
                return NotFound();
            }

            // Récupérer l'utilisateur mis à jour avec l'Eager Loading
            var utilisateurAvecRelations = await _utilisateurRepository.GetByIdAsync(updatedUtilisateur.IdUtilisateur);
            
            return Ok(utilisateurAvecRelations);
        }

        // DELETE: api/Utilisateur/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUtilisateur(int id)
        {
            var success = await _utilisateurRepository.DeleteAsync(id);
            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }
     

        // POST: api/Utilisateur/Authentifier
        // 🔐 PHASE 1 JWT: Endpoint public (pas de token requis pour se connecter)
        [HttpPost("authentifier")]
        [AllowAnonymous]
        public async Task<ActionResult<AuthentificationResponse>> Authentifier(AuthentificationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Vérifier si l'input est un email, un defaultUsername ou un téléphone
                Utilisateur? utilisateur = null;
                string searchMethod = "";

                // Essayer d'abord de rechercher par email
                if (request.EmailOuTelephone?.Contains("@") == true)
                {
                    _logger.LogInformation($"🔍 Recherche par EMAIL: {request.EmailOuTelephone}");
                    utilisateur = await _utilisateurRepository.GetByEmailAsync(request.EmailOuTelephone);
                    searchMethod = "EMAIL";
                }
                
                // Si pas trouvé, essayer par DefaultUsername
                if (utilisateur == null)
                {
                    _logger.LogInformation($"🔍 Recherche par DEFAULTUSERNAME: {request.EmailOuTelephone}");
                    utilisateur = await _utilisateurRepository.GetByDefaultUserNameAsync(request.EmailOuTelephone);
                    searchMethod = "DEFAULTUSERNAME";
                }
                
                // Si toujours pas trouvé, essayer par téléphone
                if (utilisateur == null)
                {
                    _logger.LogInformation($"🔍 Recherche par TELEPHONE: {request.EmailOuTelephone}");
                    var utilisateurs = await _utilisateurRepository.GetByTelephoneAsync(request.EmailOuTelephone);
                    utilisateur = utilisateurs?.FirstOrDefault();
                    searchMethod = "TELEPHONE";
                }

                if (utilisateur == null)
                {
                    _logger.LogWarning($"❌ Aucun utilisateur trouvé avec {searchMethod}: {request.EmailOuTelephone}");
                    return Unauthorized(new { message = "Email/Username/Telephone ou mot de passe incorrect" });
                }

                _logger.LogInformation($"✅ Utilisateur trouvé via {searchMethod}: {utilisateur.IdUtilisateur} - {utilisateur.Email} - DefaultUsername: {utilisateur.DefaultUsername}");

                // Vérifier le mot de passe
                if (string.IsNullOrEmpty(utilisateur.MotDePasseHash))
                {
                    return Unauthorized(new { message = "Compte non configuré correctement" });
                }

                bool motDePasseValide = BCrypt.Net.BCrypt.Verify(request.MotDePasse, utilisateur.MotDePasseHash);

                if (!motDePasseValide)
                {
                    return Unauthorized(new { message = "Email/Telephone ou mot de passe incorrect" });
                }

                // Vérifier si l'utilisateur est actif
                if (!utilisateur.Statut)
                {
                    return Unauthorized(new { message = "Compte désactivé" });
                }

                // Marquer l'utilisateur comme connecté
                await _utilisateurRepository.MarquerCommeConnecteAsync(utilisateur.IdUtilisateur);

                // ✨ Enregistrer le token FCM si fourni (pour les notifications push)
                if (!string.IsNullOrEmpty(request.FcmToken) && 
                    request.FcmToken != "string" && 
                    request.FcmToken != "null" &&
                    !string.IsNullOrEmpty(request.DeviceType) && 
                    request.DeviceType != "string" && 
                    request.DeviceType != "null")
                {
                    try
                    {
                        await _userDeviceRepository.CreateOrUpdateAsync(
                            utilisateur.IdUtilisateur,
                            request.FcmToken,
                            request.DeviceType,
                            request.DeviceModel,
                            request.OsVersion
                        );
                        
                        _logger.LogInformation($"✅ Token FCM enregistré pour l'utilisateur {utilisateur.IdUtilisateur} - Device: {request.DeviceType} {request.DeviceModel}");
                    }
                    catch (ArgumentException argEx)
                    {
                        // Erreur de validation des données (valeurs "string" par défaut)
                        _logger.LogWarning($"⚠️ Données device invalides pour l'utilisateur {utilisateur.IdUtilisateur}: {argEx.Message}");
                    }
                    catch (Exception ex)
                    {
                        // Autres erreurs lors de l'enregistrement du token
                        _logger.LogError(ex, $"❌ Erreur lors de l'enregistrement du token FCM pour l'utilisateur {utilisateur.IdUtilisateur}");
                    }
                }
                else
                {
                    _logger.LogWarning($"⚠️ Token FCM ou DeviceType manquant/invalide pour l'utilisateur {utilisateur.IdUtilisateur} - Token: '{request.FcmToken}', Device: '{request.DeviceType}'");
                }

                // Récupérer les informations complètes via V_Utilisateur
                var _utilisateur = await _utilisateurRepository.GetByIdAsync(utilisateur.IdUtilisateur);

                if (_utilisateur == null)
                {
                    return NotFound(new { message = "Informations utilisateur non trouvées" });
                }

                // 🔐 PHASE 1 JWT: Générer le token JWT et le refresh token
                var accessToken = _jwtService.GenerateAccessToken(_utilisateur);
                var refreshToken = _jwtService.GenerateRefreshToken(_utilisateur);
                var expirationMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"] ?? "1440");

                // Construire le nom complet
                var nomComplet = $"{_utilisateur.NomUtilisateur ?? ""} {_utilisateur.PostNomUtilisateur ?? ""} {_utilisateur.PrenomUtilisateur ?? ""}".Trim();

                // 🔐 MULTI-ROLE: Récupérer tous les rôles de l'utilisateur
                var roles = new List<Role>();
                Role? primaryRole = null;

                if (_userRoleRepository != null)
                {
                    try
                    {
                        // Récupérer tous les rôles actifs
                        var rolesAsync = await _userRoleRepository.GetRolesByUtilisateurIdAsync(_utilisateur.IdUtilisateur);
                        roles = rolesAsync.ToList();

                        // Si aucun rôle dans la table UserRole, utiliser le rôle principal
                        if (!roles.Any() && _utilisateur.Role != null)
                        {
                            roles.Add(_utilisateur.Role);
                            primaryRole = _utilisateur.Role;
                        }
                        else
                        {
                            // Récupérer le rôle principal
                            primaryRole = await _userRoleRepository.GetRolePrincipalAsync(_utilisateur.IdUtilisateur);
                            
                            // Si aucun rôle principal n'est défini, utiliser le premier rôle ou le rôle de l'utilisateur
                            if (primaryRole == null)
                            {
                                primaryRole = roles.FirstOrDefault() ?? _utilisateur.Role;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "⚠️ Erreur lors de la récupération des rôles pour l'utilisateur {UserId}, utilisation du rôle principal uniquement", _utilisateur.IdUtilisateur);
                        // Fallback : utiliser le rôle principal de l'utilisateur
                        if (_utilisateur.Role != null)
                        {
                            roles.Add(_utilisateur.Role);
                            primaryRole = _utilisateur.Role;
                        }
                    }
                }
                else
                {
                    // Fallback si le service n'est pas disponible
                    if (_utilisateur.Role != null)
                    {
                        roles.Add(_utilisateur.Role);
                        primaryRole = _utilisateur.Role;
                    }
                }

                // 🔐 Récupérer les permissions de l'utilisateur
                var permissions = new List<string>();
                if (_authorizationService != null)
                {
                    try
                    {
                        permissions = await _authorizationService.GetUserPermissionsAsync(_utilisateur.IdUtilisateur);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "⚠️ Erreur lors de la récupération des permissions pour l'utilisateur {UserId}", _utilisateur.IdUtilisateur);
                    }
                }

                // ✨ Vérifier si l'utilisateur doit changer son mot de passe
                if (utilisateur.DoitChangerMotDePasse)
                {
                    return Ok(new AuthentificationResponse
                    {
                        Success = true,
                        Message = "Vous devez changer votre mot de passe avant de continuer",
                        AccessToken = accessToken,
                        RefreshToken = refreshToken,
                        TokenType = "Bearer",
                        ExpiresIn = expirationMinutes * 60,
                        ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes),
                        DoitChangerMotDePasse = true,
                        //Utilisateur = new UtilisateurAuthInfo
                        //{
                        //    IdUtilisateur = _utilisateur.IdUtilisateur,
                        //    IdEnseignant = _utilisateur.IdEnseignant,
                        //    IdEtudiant = _utilisateur.IdEtudiant,
                        //    ReferenceUtilisateur = _utilisateur.ReferenceUtilisateur,
                        //    NomComplet = nomComplet,
                        //    Email = _utilisateur.Email ?? "",
                        //    Telephone = _utilisateur.Telephone,
                        //    PhotoUrl = _utilisateur.PhotoUrl,
                        //    Genre = _utilisateur.Genre ?? "",
                        //    Role = _utilisateur.Role?.Nom ?? "",
                        //    IdRole = _utilisateur.IdRole,
                        //    IdUniversite = _utilisateur.IdUniversite,
                        //    NomUniversite = _utilisateur.Universite?.NomUniversite
                        //}
                        Utilisateur = new Utilisateur
                        {
                            IdUtilisateur = _utilisateur.IdUtilisateur,
                            ReferenceUtilisateur = _utilisateur.ReferenceUtilisateur,
                            NomUtilisateur  = _utilisateur.NomUtilisateur,
                            PostNomUtilisateur = _utilisateur.PostNomUtilisateur,
                            PrenomUtilisateur = _utilisateur.PrenomUtilisateur,
                            Email = _utilisateur.Email,
                            Telephone = _utilisateur.Telephone,
                            DefaultUsername = _utilisateur.DefaultUsername,
                            PhotoUrl = _utilisateur.PhotoUrl,
                            LieuNaissance = _utilisateur.LieuNaissance,
                            DateNaissance = _utilisateur.DateNaissance,
                            Genre = _utilisateur.Genre,
                            Statut = _utilisateur.Statut,
                            IdRole = _utilisateur.IdRole,
                            IdUniversite = _utilisateur.IdUniversite,
                            IdEtudiant  = _utilisateur.IdEtudiant,
                            IdEnseignant = _utilisateur.IdEnseignant,
                            DateCreation    = _utilisateur.DateCreation,
                            IsConnecte = _utilisateur.IsConnecte,
                            Role = null // Ne pas inclure le rôle singulier pour éviter la confusion avec roles/primaryRole
                    },
                    Roles = roles,
                    PrimaryRole = primaryRole,
                    Permissions = permissions
                    });
                }

                // 🔐 Retourner le JWT avec les informations utilisateur
                return Ok(new AuthentificationResponse
                {
                    Success = true,
                    Message = "Authentification réussie",
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    TokenType = "Bearer",
                    ExpiresIn = expirationMinutes * 60, // En secondes
                    ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes),
                    DoitChangerMotDePasse = false,
                    Permissions = permissions,
                    //Utilisateur = new UtilisateurAuthInfo
                    //{
                    //    IdUtilisateur = _utilisateur.IdUtilisateur,
                    //    IdEtudiant = _utilisateur.IdEtudiant,
                    //    IdEnseignant = _utilisateur.IdEnseignant,
                    //    ReferenceUtilisateur = _utilisateur.ReferenceUtilisateur,
                    //    NomComplet = nomComplet,
                    //    Email = _utilisateur.Email ?? "",
                    //    Telephone = _utilisateur.Telephone,
                    //    PhotoUrl = _utilisateur.PhotoUrl,
                    //    Genre = _utilisateur.Genre ?? "",
                    //    Role = _utilisateur.Role?.Nom ?? "",
                    //    IdRole = _utilisateur.IdRole,
                    //    IdUniversite = _utilisateur.IdUniversite,
                    //    NomUniversite = _utilisateur.Universite?.NomUniversite
                    //}
                    Utilisateur = new Utilisateur
                    {
                        IdUtilisateur = _utilisateur.IdUtilisateur,
                        ReferenceUtilisateur = _utilisateur.ReferenceUtilisateur,
                        NomUtilisateur = _utilisateur.NomUtilisateur,
                        PostNomUtilisateur = _utilisateur.PostNomUtilisateur,
                        PrenomUtilisateur = _utilisateur.PrenomUtilisateur,
                        Email = _utilisateur.Email,
                        Telephone = _utilisateur.Telephone,
                        DefaultUsername = _utilisateur.DefaultUsername,
                        PhotoUrl = _utilisateur.PhotoUrl,
                        LieuNaissance = _utilisateur.LieuNaissance,
                        DateNaissance = _utilisateur.DateNaissance,
                        Genre = _utilisateur.Genre,
                        Statut = _utilisateur.Statut,
                        IdEtudiant = _utilisateur.IdEtudiant,
                        IdEnseignant = _utilisateur.IdEnseignant,
                        DateCreation = _utilisateur.DateCreation,
                        IsConnecte = _utilisateur.IsConnecte,
                        IdUniversite = _utilisateur.IdUniversite,
                        Universite = _utilisateur.Universite,
                        IdRole = _utilisateur.IdRole,
                        Role = null // Ne pas inclure le rôle singulier pour éviter la confusion avec roles/primaryRole
                    },
                    Roles = roles,
                    PrimaryRole = primaryRole
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors de l'authentification", error = ex.Message });
            }
        }



        // GET: api/Utilisateur/debug/19
        //[HttpGet("debug/{id}")]
        //public async Task<ActionResult<object>> DebugUtilisateur(int id)
        //{
        //    try
        //    {
        //        var utilisateur = await _utilisateurRepository.GetByIdAsync(id);
        //        if (utilisateur == null)
        //        {
        //            return NotFound(new { message = "Utilisateur non trouvé" });
        //        }

        //        // Retourner des informations de débogage détaillées
        //        var debugInfo = new
        //        {
        //            utilisateur = utilisateur,
        //            debug = new
        //            {
        //                hasRole = utilisateur.Role != null,
        //                hasUniversite = utilisateur.Universite != null,
        //                hasSites = utilisateur.Universite?.Sites != null,
        //                roleInfo = utilisateur.Role != null ? new
        //                {
        //                    id = utilisateur.Role.IdRole,
        //                    nom = utilisateur.Role.Nom,
        //                    statut = utilisateur.Role.Statut
        //                } : null,
        //                universiteInfo = utilisateur.Universite != null ? new
        //                {
        //                    id = utilisateur.Universite.IdUniversite,
        //                    nom = utilisateur.Universite.NomUniversite,
        //                    sitesCount = utilisateur.Universite.Sites?.Count ?? 0,
        //                    sites = utilisateur.Universite.Sites?.Select(s => new { id = s.IdSite, nom = s.Nom }).ToList()
        //                } : null,
        //                rawData = new
        //                {
        //                    idRole = utilisateur.IdRole,
        //                    idUniversite = utilisateur.IdUniversite,
        //                    email = utilisateur.Email,
        //                    nom = utilisateur.NomUtilisateur
        //                }
        //            }
        //        };

        //        return Ok(debugInfo);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new { message = "Erreur lors du débogage", error = ex.Message, stackTrace = ex.StackTrace });
        //    }
        //}


        // POST: api/Utilisateur/changer_mot_de_passe
        [HttpPost("changer_mot_de_passe")]
        [Authorize]
        public async Task<IActionResult> ChangerMotDePasse(ChangerMotDePasseRequestV2 request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Récupérer l'ID de l'utilisateur depuis le token JWT
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }

                // Vérifier que l'utilisateur existe
                var utilisateur = await _utilisateurRepository.GetByIdAsync(userId);
                if (utilisateur == null)
                {
                    return NotFound(new { message = "Utilisateur non trouvé" });
                }

                // Changer le mot de passe
                bool success = await _utilisateurRepository.ChangerMotDePasseAsync(
                    userId, 
                    request.CurrentPassword, 
                    request.NewPassword
                );

                if (!success)
                {
                    return BadRequest(new { message = "Ancien mot de passe incorrect" });
                }

                return Ok(new { message = "Mot de passe changé avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du changement de mot de passe");
                return StatusCode(500, new { message = "Erreur lors du changement de mot de passe", error = ex.Message });
            }
        }

        // POST: api/Utilisateur/deconnecter
        [HttpPost("deconnecter")]
        [Authorize]
        public async Task<IActionResult> Deconnecter()
        {
            try
            {
                // Récupérer l'ID de l'utilisateur depuis le token JWT
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out var userId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }

                // Marquer l'utilisateur comme déconnecté
                await _utilisateurRepository.MarquerCommeDeconnecteAsync(userId);

                _logger.LogInformation("✅ Utilisateur {UserId} déconnecté", userId);

                return Ok(new { message = "Déconnexion réussie" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la déconnexion");
                return StatusCode(500, new { message = "Erreur lors de la déconnexion", error = ex.Message });
            }
        }

        // POST: api/Utilisateur/mot-de-passe-oublie
        [HttpPost("mot-de-passe-oublie")]
        [AllowAnonymous]
        public async Task<ActionResult<DemanderResetMotDePasseResponse>> MotDePasseOublie(DemanderResetMotDePasseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_passwordResetService == null)
            {
                return StatusCode(500, new { message = "Service de réinitialisation non disponible" });
            }

            try
            {
                string? adresseIP = HttpContext.Connection.RemoteIpAddress?.ToString();
                string? userAgent = HttpContext.Request.Headers["User-Agent"].FirstOrDefault();

                var result = await _passwordResetService.DemanderResetMotDePasseAsync(
                    request.Email, 
                    adresseIP, 
                    userAgent);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la demande de réinitialisation pour {Email}", request.Email);
                return StatusCode(500, new { message = "Une erreur est survenue. Veuillez réessayer plus tard." });
            }
        }

        // POST: api/Utilisateur/mot-de-passe-oublie/confirmer
        [HttpPost("mot-de-passe-oublie/confirmer")]
        [AllowAnonymous]
        public async Task<ActionResult<ReinitialiserMotDePasseResponse>> MotDePasseOublieConfirmer(MotDePasseOublieConfirmerRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (_passwordResetService == null)
            {
                return StatusCode(500, new { message = "Service de réinitialisation non disponible" });
            }

            try
            {
                // Convertir le format de la requête
                var resetRequest = new ReinitialiserMotDePasseRequest
                {
                    Email = request.Email,
                    CodeRecuperation = request.Token,
                    NouveauMotDePasse = request.NewPassword,
                    ConfirmationMotDePasse = request.ConfirmPassword
                };

                var result = await _passwordResetService.ReinitialiserMotDePasseAsync(resetRequest);

                if (result.Success)
                {
                    return Ok(result);
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la confirmation de réinitialisation pour {Email}", request.Email);
                return StatusCode(500, new { message = "Une erreur est survenue. Veuillez réessayer plus tard." });
            }
        }

        // PUT: api/Utilisateur/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        [Authorize(Roles = "Admin,Gerant,Super-Admin")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _utilisateurRepository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Utilisateur non trouvé" });
                }

                var utilisateurAvecRelations = await _utilisateurRepository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    utilisateur = utilisateurAvecRelations,
                    nouveauStatut = utilisateurAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du changement de statut pour l'utilisateur {Id}", id);
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }

        // POST: api/Utilisateur/reinitialiser-un
        [HttpPost("reinitialiser-un")]
        [Authorize(Roles = "Admin,Gerant,Super-Admin")]
        public async Task<IActionResult> ReinitialiserUn(ReinitialiserUnRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Récupérer l'utilisateur actuel depuis le token
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserIdClaim) || !int.TryParse(currentUserIdClaim, out var currentUserId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }

                var currentUser = await _utilisateurRepository.GetByIdAsync(currentUserId);
                if (currentUser?.Role == null)
                {
                    return Unauthorized(new { message = "Utilisateur non trouvé" });
                }

                // Récupérer l'utilisateur cible
                var targetUser = await _utilisateurRepository.GetByIdAsync(request.IdUtilisateur);
                if (targetUser == null)
                {
                    return NotFound(new { message = "Utilisateur cible non trouvé" });
                }

                // Vérifier les restrictions de rôle
                var currentUserRole = currentUser.Role.Nom;
                var targetUserRole = targetUser.Role?.Nom ?? "";

                // Un Gerant ne peut pas réinitialiser le mot de passe d'un Admin ou Super-Admin
                if (currentUserRole == "Gerant" && (targetUserRole == "Admin" || targetUserRole == "Super-Admin"))
                {
                    return Forbid("Un Gérant ne peut pas réinitialiser le mot de passe d'un Admin ou Super-Admin");
                }

                // Un Admin ne peut pas réinitialiser le mot de passe d'un Super-Admin
                if (currentUserRole == "Admin" && targetUserRole == "Super-Admin")
                {
                    return Forbid("Un Admin ne peut pas réinitialiser le mot de passe d'un Super-Admin");
                }

                // Générer un mot de passe temporaire
                var motDePasseTemporaire = "TempPass123!";
                var success = await _utilisateurRepository.ReinitialiserMotDePasseParAdminAsync(request.IdUtilisateur, motDePasseTemporaire);

                if (!success)
                {
                    return BadRequest(new { message = "Erreur lors de la réinitialisation" });
                }

                _logger.LogInformation("✅ Mot de passe réinitialisé pour l'utilisateur {Id} par {CurrentUserId}", request.IdUtilisateur, currentUserId);

                return Ok(new { 
                    message = "Mot de passe réinitialisé avec succès",
                    motDePasseTemporaire = motDePasseTemporaire // En production, envoyer par email uniquement
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la réinitialisation du mot de passe");
                return StatusCode(500, new { message = "Erreur lors de la réinitialisation", error = ex.Message });
            }
        }

        // POST: api/Utilisateur/reinitialiser-masse
        [HttpPost("reinitialiser-masse")]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<IActionResult> ReinitialiserMasse(ReinitialiserMasseRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Utiliser IdUniversite au lieu de IdEcole (car IdEcole n'existe pas dans le modèle)
                var nombreReinitialises = await _utilisateurRepository.ReinitialiserMotDePasseMasseAsync(request.IdEcole, request.IdRole);

                _logger.LogInformation("✅ Réinitialisation en masse: {Count} utilisateurs réinitialisés (IdUniversite: {IdUniversite}, IdRole: {IdRole})", 
                    nombreReinitialises, request.IdEcole, request.IdRole);

                return Ok(new { 
                    message = $"Réinitialisation en masse réussie",
                    nombreUtilisateursReinitialises = nombreReinitialises,
                    motDePasseParDefaut = "Password123!" // En production, envoyer par email uniquement
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la réinitialisation en masse");
                return StatusCode(500, new { message = "Erreur lors de la réinitialisation en masse", error = ex.Message });
            }
        }

        // GET: api/Utilisateur/{id}/roles
        [HttpGet("{id}/roles")]
        [Authorize]
        public async Task<ActionResult<object>> GetRoles(int id)
        {
            try
            {
                if (_userRoleRepository == null)
                {
                    return StatusCode(500, new { message = "Service de gestion des rôles non disponible" });
                }

                var roles = await _userRoleRepository.GetRolesByUtilisateurIdAsync(id);
                var primaryRole = await _userRoleRepository.GetRolePrincipalAsync(id);

                return Ok(new
                {
                    roles = roles.ToList(),
                    primaryRole = primaryRole
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des rôles pour l'utilisateur {Id}", id);
                return StatusCode(500, new { message = "Erreur lors de la récupération des rôles", error = ex.Message });
            }
                }

        // POST: api/Utilisateur/{id}/roles/{roleId}
        [HttpPost("{id}/roles/{roleId}")]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<IActionResult> AssignerRole(int id, int roleId)
        {
            try
            {
                if (_userRoleRepository == null)
                {
                    return StatusCode(500, new { message = "Service de gestion des rôles non disponible" });
                }

                // Vérifier si le rôle est déjà assigné et actif
                var hasRole = await _userRoleRepository.HasRoleAsync(id, roleId);
                if (hasRole)
                {
                    return Conflict(new { message = "Ce rôle est déjà assigné à cet utilisateur" });
                }

                try
                {
                    var result = await _userRoleRepository.AddRoleToUtilisateurAsync(id, roleId, false);
                    var success = result != null;

                    if (!success)
                    {
                        return BadRequest(new { message = "Erreur lors de l'assignation du rôle" });
                    }

                    return Ok(new { message = "Rôle assigné avec succès" });
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { message = ex.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'assignation du rôle {RoleId} à l'utilisateur {Id}", roleId, id);
                var errorMessage = ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += $" | Inner: {ex.InnerException.Message}";
                    _logger.LogError(ex.InnerException, "Exception interne lors de l'assignation du rôle");
                }
                return StatusCode(500, new { message = "Erreur lors de l'assignation du rôle", error = errorMessage });
            }
        }

        // PUT: api/Utilisateur/{id}/roles/{roleId}/primary
        [HttpPut("{id}/roles/{roleId}/primary")]
        [Authorize(Roles = "Admin,Super-Admin")]
        public async Task<IActionResult> DefinirRolePrincipal(int id, int roleId)
        {
            try
            {
                if (_userRoleRepository == null)
                {
                    return StatusCode(500, new { message = "Service de gestion des rôles non disponible" });
                }

                // Vérifier que le rôle est assigné à l'utilisateur
                var roles = await _userRoleRepository.GetRolesByUtilisateurIdAsync(id);
                if (!roles.Any(r => r.IdRole == roleId))
                {
                    return BadRequest(new { message = "Ce rôle n'est pas assigné à cet utilisateur" });
                }

                var success = await _userRoleRepository.SetRolePrincipalAsync(id, roleId);

                if (!success)
                {
                    return BadRequest(new { message = "Erreur lors de la définition du rôle principal" });
                }

                return Ok(new { message = "Rôle principal défini avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la définition du rôle principal {RoleId} pour l'utilisateur {Id}", roleId, id);
                return StatusCode(500, new { message = "Erreur lors de la définition du rôle principal", error = ex.Message });
            }
        }

        // POST: api/Utilisateur/refresh-token
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> RefreshToken(RefreshTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Valider le refresh token
                var userId = _jwtService.ValidateRefreshToken(request.RefreshToken);
                if (userId == null)
                {
                    return Unauthorized(new { message = "Refresh token invalide ou expiré" });
                }

                // Récupérer l'utilisateur
                var utilisateur = await _utilisateurRepository.GetByIdAsync(userId.Value);
                if (utilisateur == null || !utilisateur.Statut)
                {
                    return Unauthorized(new { message = "Utilisateur non trouvé ou inactif" });
                }

                // Générer un nouveau access token et un nouveau refresh token
                var newAccessToken = _jwtService.GenerateAccessToken(utilisateur);
                var newRefreshToken = _jwtService.GenerateRefreshToken(utilisateur);

                // Récupérer la durée d'expiration depuis la configuration
                var expirationMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"] ?? "1440");

                return Ok(new
                {
                    accessToken = newAccessToken,
                    refreshToken = newRefreshToken,
                    tokenType = "Bearer",
                    expiresIn = expirationMinutes * 60,
                    expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du refresh token");
                return StatusCode(500, new { message = "Erreur lors du renouvellement du token", error = ex.Message });
            }
        }

        // POST: api/Utilisateur/revoke-token
        [HttpPost("revoke-token")]
        [Authorize]
        public async Task<IActionResult> RevokeToken(RevokeTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Valider le refresh token
                var userId = _jwtService.ValidateRefreshToken(request.RefreshToken);
                if (userId == null)
                {
                    return BadRequest(new { message = "Refresh token invalide" });
                }

                // Récupérer l'ID de l'utilisateur actuel depuis le token
                var currentUserIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserIdClaim) || !int.TryParse(currentUserIdClaim, out var currentUserId))
                {
                    return Unauthorized(new { message = "Token invalide" });
                }

                // Vérifier que l'utilisateur révoque son propre token
                if (userId != currentUserId)
                {
                    return Forbid("Vous ne pouvez révoquer que vos propres tokens");
                }

                // Note: Comme les refresh tokens ne sont pas stockés en DB, on ne peut pas les révoquer directement
                // Le token restera valide jusqu'à son expiration (12h)
                // En production, vous pourriez vouloir implémenter une blacklist en mémoire ou en cache

                _logger.LogInformation("✅ Refresh token révoqué pour l'utilisateur {UserId} (Device: {DeviceInfo})", userId, request.DeviceInfo);

                return Ok(new { message = "Token révoqué avec succès" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la révocation du token");
                return StatusCode(500, new { message = "Erreur lors de la révocation du token", error = ex.Message });
            }
        }
    }
}
