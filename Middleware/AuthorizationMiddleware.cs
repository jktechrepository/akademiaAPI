using akademiaAPI.Services.Repositories;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace akademiaAPI.Middleware
{
    /// <summary>
    /// Middleware d'autorisation pour vérifier automatiquement les permissions
    /// </summary>
    public class AuthorizationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthorizationMiddleware> _logger;

        public AuthorizationMiddleware(RequestDelegate next, ILogger<AuthorizationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IUserAuthorizationService authService)
        {
            // 1. Vérifier si l'endpoint a l'attribut [AllowAnonymous]
            var endpoint = context.GetEndpoint();
            var allowAnonymous = endpoint?.Metadata.GetMetadata<AllowAnonymousAttribute>();
            
            if (allowAnonymous != null)
            {
                _logger.LogDebug("🔓 Endpoint autorisé sans authentification: {Path}", context.Request.Path);
                await _next(context);
                return;
            }

            // 2. Skip authorization pour les endpoints publics
            if (IsPublicEndpoint(context.Request.Path))
            {
                await _next(context);
                return;
            }

            // Récupérer l'utilisateur depuis le token JWT
            var user = context.User;
            if (!user.Identity?.IsAuthenticated ?? true)
            {
                _logger.LogWarning("Tentative d'accès non authentifié à {Path}", context.Request.Path);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Non authentifié");
                return;
            }

            // Extraire l'ID utilisateur du token
            var userIdClaim = user.FindFirst("IdUtilisateur") ?? user.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                _logger.LogWarning("Token JWT invalide - ID utilisateur manquant pour {Path}", context.Request.Path);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Token invalide");
                return;
            }

            // Déterminer la ressource et l'action depuis la requête
            var resource = GetResourceFromPath(context.Request.Path);
            var action = GetActionFromMethod(context.Request.Method);

            if (!string.IsNullOrEmpty(resource) && !string.IsNullOrEmpty(action))
            {
                // Vérifier les permissions via le service d'autorisation
                var hasPermission = await authService.CanAccessAsync(userId, resource, action);
                
                if (!hasPermission)
                {
                    var roleClaim = user.FindFirst(ClaimTypes.Role)?.Value ?? "Unknown";
                    _logger.LogWarning("Accès refusé: User {UserId} ({Role}) -> {Method} {Path} ({Resource}.{Action})",
                        userId, roleClaim, context.Request.Method, context.Request.Path, resource, action);
                    
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsync($"Accès refusé: {resource}.{action}");
                    return;
                }

                var roleClaim2 = user.FindFirst(ClaimTypes.Role)?.Value ?? "Unknown";
                _logger.LogDebug("Accès autorisé: User {UserId} ({Role}) -> {Method} {Path} ({Resource}.{Action})",
                    userId, roleClaim2, context.Request.Method, context.Request.Path, resource, action);
            }

            // Ajouter l'ID utilisateur au contexte pour utilisation dans les contrôleurs
            context.Items["UserId"] = userId;

            await _next(context);
        }

        /// <summary>
        /// Vérifie si l'endpoint est public (ne nécessite pas d'autorisation)
        /// </summary>
        private static bool IsPublicEndpoint(PathString path)
        {
            var publicPaths = new[]
            {
                "/swagger",
                "/health",
                "/api/Utilisateur/authentifier",
                "/api/Utilisateur/inscrire",
                "/api/Utilisateur/changer_mot_de_passe",  // ✅ Ajouter l'endpoint de changement de mot de passe
                "/api/PasswordReset",  // ✅ Ajouter les endpoints de réinitialisation
                "/api/Metrics",
                "/favicon.ico"
            };

            return publicPaths.Any(publicPath => path.StartsWithSegments(publicPath, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Extrait le nom de la ressource depuis le chemin de la requête
        /// </summary>
        private static string GetResourceFromPath(PathString path)
        {
            var segments = path.Value.Split('/', StringSplitOptions.RemoveEmptyEntries);
            
            if (segments.Length >= 2 && segments[0] == "api")
            {
                var controllerName = segments[1];
                
                // Mapping des contrôleurs vers les ressources
                return controllerName switch
                {
                    "Universite" => "Universite",
                    "Site" => "Site",
                    "Faculte" => "Faculte",
                    "Departement" => "Departement",
                    "Option" => "Option",
                    "Promotion" => "Promotion",
                    "Etudiant" => "Etudiant",
                    "Enseignant" => "Enseignant",
                    "Utilisateur" => "Utilisateur",
                    "Role" => "Role",
                    "Note" => "Note",
                    "Cours" => "Cours",
                    "Presence" => "Presence",
                    "Frais" => "Frais",
                    "Inscription" => "Inscription",
                    "Paiement" => "Paiement",
                    "Message" => "Message",
                    "Document" => "Document",
                    "Notification" => "Notification",
                    _ => string.Empty
                };
            }

            return string.Empty;
        }

        /// <summary>
        /// Détermine l'action depuis la méthode HTTP
        /// </summary>
        private static string GetActionFromMethod(string method)
        {
            return method.ToUpperInvariant() switch
            {
                "GET" => "Read",
                "POST" => "Create",
                "PUT" => "Update",
                "PATCH" => "Update",
                "DELETE" => "Delete",
                _ => string.Empty
            };
        }
    }

    /// <summary>
    /// Extensions pour enregistrer le middleware d'autorisation
    /// </summary>
    public static class AuthorizationMiddlewareExtensions
    {
        public static IApplicationBuilder UseCustomAuthorization(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<AuthorizationMiddleware>();
        }
    }
}
