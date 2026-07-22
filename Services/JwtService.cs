using akademiaAPI.Models;
using akademiaAPI.Services.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour la génération et la validation des JWT
    /// </summary>
    public class JwtService : IJwtService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtService> _logger;
        private readonly IUserRoleRepository? _userRoleRepository;
        private readonly string _secretKey;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expirationMinutes;

        public JwtService(IConfiguration configuration, ILogger<JwtService> logger, IUserRoleRepository? userRoleRepository = null)
        {
            _configuration = configuration;
            _logger = logger;
            _userRoleRepository = userRoleRepository;

            // Récupérer la configuration JWT depuis appsettings.json
            _secretKey = _configuration["Jwt:SecretKey"] 
                ?? throw new InvalidOperationException("La clé secrète JWT n'est pas configurée dans appsettings.json");
            
            _issuer = _configuration["Jwt:Issuer"] ?? "AkademiaAPI";
            _audience = _configuration["Jwt:Audience"] ?? "AkademiaApp";
            
            if (!int.TryParse(_configuration["Jwt:AccessTokenExpirationMinutes"], out _expirationMinutes))
            {
                _expirationMinutes = 1440; // 24 heures par défaut
            }

            _logger.LogInformation("🔐 Service JWT initialisé - Expiration: {Minutes} minutes", _expirationMinutes);
        }

        /// <summary>
        /// Génère un Access Token JWT pour un utilisateur
        /// </summary>
        public string GenerateAccessToken(Utilisateur utilisateur)
        {
            try
            {
                // Créer le nom complet
                var nomComplet = $"{utilisateur.NomUtilisateur ?? ""} {utilisateur.PostNomUtilisateur ?? ""} {utilisateur.PrenomUtilisateur ?? ""}".Trim();
                
                // Récupérer tous les rôles de l'utilisateur (multi-rôle)
                var roles = new List<Role>();
                var rolePrincipal = utilisateur.Role; // Rôle principal (compatibilité)
                
                if (_userRoleRepository != null)
                {
                    try
                    {
                        var rolesAsync = _userRoleRepository.GetRolesByUtilisateurIdAsync(utilisateur.IdUtilisateur);
                        roles = rolesAsync.Result.ToList();
                        
                        // Si aucun rôle dans la table UserRole, utiliser le rôle principal
                        if (!roles.Any() && rolePrincipal != null)
                        {
                            roles.Add(rolePrincipal);
                        }
                        
                        // Récupérer le rôle principal depuis UserRole
                        var rolePrincipalAsync = _userRoleRepository.GetRolePrincipalAsync(utilisateur.IdUtilisateur);
                        var rolePrincipalFromTable = rolePrincipalAsync.Result;
                        if (rolePrincipalFromTable != null)
                        {
                            rolePrincipal = rolePrincipalFromTable;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "⚠️ Erreur lors de la récupération des rôles pour l'utilisateur {UserId}, utilisation du rôle principal uniquement", utilisateur.IdUtilisateur);
                        if (rolePrincipal != null)
                        {
                            roles.Add(rolePrincipal);
                        }
                    }
                }
                else if (rolePrincipal != null)
                {
                    // Fallback si le service n'est pas disponible
                    roles.Add(rolePrincipal);
                }
                
                // Créer les claims (revendications) du token
                var claims = new List<Claim>
                {
                    // Claims standard
                    new Claim(ClaimTypes.NameIdentifier, utilisateur.IdUtilisateur.ToString()),
                    new Claim(ClaimTypes.Email, utilisateur.Email ?? ""),
                    new Claim(ClaimTypes.Name, nomComplet),
                    
                    // Claims personnalisés
                    new Claim("IdUtilisateur", utilisateur.IdUtilisateur.ToString()),
                    new Claim("NomUtilisateur", utilisateur.NomUtilisateur ?? ""),
                    new Claim("PostNomUtilisateur", utilisateur.PostNomUtilisateur ?? ""),
                    new Claim("PrenomUtilisateur", utilisateur.PrenomUtilisateur ?? ""),
                    new Claim("NomComplet", nomComplet),
                    new Claim("IdRole", utilisateur.IdRole.ToString()), // Rôle principal (compatibilité)
                    new Claim("IdUniversite", utilisateur.IdUniversite?.ToString() ?? "0"),
                    
                    // Métadonnées
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Token ID unique
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()) // Issued At
                };

                // Ajouter tous les rôles dans les claims
                if (roles.Any())
                {
                    // Rôle principal (pour compatibilité avec l'ancien système)
                    var rolePrincipalNom = rolePrincipal?.Nom ?? roles.First().Nom;
                    claims.Add(new Claim(ClaimTypes.Role, rolePrincipalNom));
                    claims.Add(new Claim("RoleName", rolePrincipalNom));
                    
                    // Tous les rôles (multi-rôle)
                    foreach (var role in roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role.Nom));
                        claims.Add(new Claim("Roles", role.Nom)); // Claim personnalisé pour tous les rôles
                    }
                    
                    // Liste des IDs de rôles (séparés par des virgules)
                    var roleIds = string.Join(",", roles.Select(r => r.IdRole));
                    claims.Add(new Claim("RoleIds", roleIds));
                    
                    // Liste des noms de rôles (séparés par des virgules)
                    var roleNames = string.Join(",", roles.Select(r => r.Nom));
                    claims.Add(new Claim("RoleNames", roleNames));
                }
                else
                {
                    // Fallback si aucun rôle n'est trouvé
                    claims.Add(new Claim(ClaimTypes.Role, "Utilisateur"));
                    claims.Add(new Claim("RoleName", "Utilisateur"));
                }

                // Ajouter le nom de l'université si disponible
                if (utilisateur.Universite != null)
                {
                    claims.Add(new Claim("UniversiteNom", utilisateur.Universite.NomUniversite ?? ""));
                }

                // Créer la clé de signature
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Créer le token
                var token = new JwtSecurityToken(
                    issuer: _issuer,
                    audience: _audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(_expirationMinutes),
                    signingCredentials: credentials
                );

                // Générer la string du token
                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                var rolesList = roles.Any() ? string.Join(", ", roles.Select(r => r.Nom)) : "Aucun";
                _logger.LogInformation(
                    "🔑 JWT généré pour l'utilisateur {UserId} ({Email}) - Rôles: {Roles} - Expiration: {ExpirationMinutes} min",
                    utilisateur.IdUtilisateur,
                    utilisateur.Email,
                    rolesList,
                    _expirationMinutes
                );

                return tokenString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la génération du JWT pour l'utilisateur {UserId}", utilisateur.IdUtilisateur);
                throw;
            }
        }

        /// <summary>
        /// Valide un token JWT et retourne les claims
        /// </summary>
        public ClaimsPrincipal? ValidateToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_secretKey);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero // Pas de tolérance d'horloge
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                return principal;
            }
            catch (SecurityTokenExpiredException)
            {
                _logger.LogWarning("⚠️ Token expiré lors de la validation");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "⚠️ Token invalide lors de la validation");
                return null;
            }
        }

        /// <summary>
        /// Extrait l'ID de l'utilisateur depuis un token JWT
        /// </summary>
        public int? GetUserIdFromToken(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null)
                return null;

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdClaim, out var userId))
            {
                return userId;
            }

            return null;
        }

        /// <summary>
        /// Extrait le rôle principal de l'utilisateur depuis un token JWT
        /// </summary>
        public string? GetUserRoleFromToken(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null)
                return null;

            return principal.FindFirst(ClaimTypes.Role)?.Value;
        }

        /// <summary>
        /// Extrait tous les rôles de l'utilisateur depuis un token JWT
        /// </summary>
        public IEnumerable<string> GetUserRolesFromToken(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null)
                return Enumerable.Empty<string>();

            return principal.FindAll(ClaimTypes.Role).Select(c => c.Value).Distinct();
        }

        /// <summary>
        /// Génère un Refresh Token JWT pour un utilisateur (durée de vie: 12 heures)
        /// </summary>
        public string GenerateRefreshToken(Utilisateur utilisateur)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, utilisateur.IdUtilisateur.ToString()),
                    new Claim(ClaimTypes.Email, utilisateur.Email ?? ""),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
                    new Claim("tokenType", "refresh") // Identifier comme refresh token
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Refresh token valide 12 heures
                var refreshToken = new JwtSecurityToken(
                    issuer: _issuer,
                    audience: _audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(12),
                    signingCredentials: credentials
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(refreshToken);

                _logger.LogInformation(
                    "🔄 Refresh token généré pour l'utilisateur {UserId} - Expiration: 12 heures",
                    utilisateur.IdUtilisateur
                );

                return tokenString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la génération du refresh token pour l'utilisateur {UserId}", utilisateur.IdUtilisateur);
                throw;
            }
        }

        /// <summary>
        /// Valide un refresh token et retourne l'ID de l'utilisateur
        /// </summary>
        public int? ValidateRefreshToken(string refreshToken)
        {
            try
            {
                var principal = ValidateToken(refreshToken);
                if (principal == null)
                    return null;

                // Vérifier que c'est bien un refresh token
                var tokenType = principal.FindFirst("tokenType")?.Value;
                if (tokenType != "refresh")
                {
                    _logger.LogWarning("⚠️ Token fourni n'est pas un refresh token");
                    return null;
                }

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "⚠️ Erreur lors de la validation du refresh token");
                return null;
            }
        }
    }
}

