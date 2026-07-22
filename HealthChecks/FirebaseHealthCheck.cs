using Microsoft.Extensions.Diagnostics.HealthChecks;
using FirebaseAdmin;

namespace akademiaAPI.HealthChecks
{
    /// <summary>
    /// Health Check personnalisé pour Firebase
    /// </summary>
    public class FirebaseHealthCheck : IHealthCheck
    {
        private readonly ILogger<FirebaseHealthCheck> _logger;

        public FirebaseHealthCheck(ILogger<FirebaseHealthCheck> logger)
        {
            _logger = logger;
        }

        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                // Vérifier si Firebase est initialisé
                var app = FirebaseApp.DefaultInstance;

                if (app == null)
                {
                    _logger.LogWarning("❌ Firebase n'est pas initialisé");
                    return Task.FromResult(HealthCheckResult.Unhealthy(
                        "Firebase n'est pas initialisé",
                        null,
                        new Dictionary<string, object>
                        {
                            ["initialized"] = false
                        }
                    ));
                }

                // Firebase est initialisé et accessible
                _logger.LogDebug("✅ Firebase est opérationnel");
                return Task.FromResult(HealthCheckResult.Healthy(
                    "Firebase est initialisé et opérationnel",
                    new Dictionary<string, object>
                    {
                        ["initialized"] = true,
                        ["projectId"] = app.Options.ProjectId ?? "unknown"
                    }
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la vérification de Firebase");
                return Task.FromResult(HealthCheckResult.Unhealthy(
                    "Erreur lors de la vérification de Firebase",
                    ex,
                    new Dictionary<string, object>
                    {
                        ["error"] = ex.Message
                    }
                ));
            }
        }
    }
}

