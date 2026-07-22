using akademiaAPI.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private readonly ILogger<MetricsController> _logger;

        public MetricsController(ILogger<MetricsController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Récupère toutes les métriques de performance collectées
        /// GET /api/metrics
        /// </summary>
        [HttpGet]
        public ActionResult<Dictionary<string, object>> GetMetrics()
        {
            var metrics = PerformanceMetricsMiddleware.GetAllMetrics();

            var summary = new
            {
                totalEndpoints = metrics.Count,
                totalRequests = metrics.Values.Sum(m => m.TotalRequests),
                totalSuccessfulRequests = metrics.Values.Sum(m => m.SuccessfulRequests),
                totalFailedRequests = metrics.Values.Sum(m => m.FailedRequests),
                overallSuccessRate = metrics.Values.Sum(m => m.TotalRequests) > 0
                    ? Math.Round((double)metrics.Values.Sum(m => m.SuccessfulRequests) / metrics.Values.Sum(m => m.TotalRequests) * 100, 2)
                    : 0,
                overallErrorRate = metrics.Values.Sum(m => m.TotalRequests) > 0
                    ? Math.Round((double)metrics.Values.Sum(m => m.FailedRequests) / metrics.Values.Sum(m => m.TotalRequests) * 100, 2)
                    : 0,
                averageResponseTime = metrics.Values.Any()
                    ? Math.Round(metrics.Values.Average(m => m.AverageDurationMs), 2)
                    : 0
            };

            var endpointDetails = metrics
                .OrderByDescending(m => m.Value.TotalRequests)
                .Select(m => new
                {
                    endpoint = m.Key,
                    totalRequests = m.Value.TotalRequests,
                    successfulRequests = m.Value.SuccessfulRequests,
                    failedRequests = m.Value.FailedRequests,
                    successRate = Math.Round(m.Value.SuccessRate, 2),
                    errorRate = Math.Round(m.Value.ErrorRate, 2),
                    averageDurationMs = Math.Round(m.Value.AverageDurationMs, 2),
                    minDurationMs = m.Value.MinDurationMs,
                    maxDurationMs = m.Value.MaxDurationMs,
                    lastRequestTime = m.Value.LastRequestTime,
                    statusCodes = m.Value.StatusCodes.OrderBy(sc => sc.Key).ToDictionary(sc => $"http_{sc.Key}", sc => sc.Value)
                })
                .ToList();

            var result = new Dictionary<string, object>
            {
                ["summary"] = summary,
                ["endpoints"] = endpointDetails,
                ["timestamp"] = DateTime.UtcNow,
                ["uptime"] = GetUptime()
            };

            return Ok(result);
        }

        /// <summary>
        /// Récupère les métriques pour un endpoint spécifique
        /// GET /api/metrics/endpoint?method=GET&path=/api/Etudiant
        /// </summary>
        [HttpGet("endpoint")]
        public ActionResult<EndpointMetrics> GetEndpointMetrics([FromQuery] string method, [FromQuery] string path)
        {
            var endpoint = $"{method.ToUpper()} {path}";
            var metrics = PerformanceMetricsMiddleware.GetAllMetrics();

            if (metrics.TryGetValue(endpoint, out var endpointMetrics))
            {
                return Ok(endpointMetrics);
            }

            return NotFound(new { message = $"Aucune métrique trouvée pour l'endpoint: {endpoint}" });
        }

        /// <summary>
        /// Réinitialise toutes les métriques
        /// POST /api/metrics/reset
        /// </summary>
        [HttpPost("reset")]
        public ActionResult ResetMetrics()
        {
            PerformanceMetricsMiddleware.ResetMetrics();
            _logger.LogInformation("📊 Métriques réinitialisées");
            return Ok(new { message = "Toutes les métriques ont été réinitialisées", timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Récupère le temps de fonctionnement du serveur
        /// </summary>
        private static string GetUptime()
        {
            var uptime = DateTime.UtcNow - System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime();
            return $"{uptime.Days}d {uptime.Hours}h {uptime.Minutes}m {uptime.Seconds}s";
        }

        /// <summary>
        /// Récupère un résumé rapide des métriques
        /// GET /api/metrics/summary
        /// </summary>
        [HttpGet("summary")]
        public ActionResult<object> GetSummary()
        {
            var metrics = PerformanceMetricsMiddleware.GetAllMetrics();

            // Top 10 endpoints les plus utilisés
            var topEndpoints = metrics
                .OrderByDescending(m => m.Value.TotalRequests)
                .Take(10)
                .Select(m => new
                {
                    endpoint = m.Key,
                    requests = m.Value.TotalRequests,
                    avgDuration = Math.Round(m.Value.AverageDurationMs, 2)
                })
                .ToList();

            // Top 10 endpoints les plus lents
            var slowestEndpoints = metrics
                .Where(m => m.Value.TotalRequests > 0)
                .OrderByDescending(m => m.Value.AverageDurationMs)
                .Take(10)
                .Select(m => new
                {
                    endpoint = m.Key,
                    avgDuration = Math.Round(m.Value.AverageDurationMs, 2),
                    maxDuration = m.Value.MaxDurationMs,
                    requests = m.Value.TotalRequests
                })
                .ToList();

            // Endpoints avec le plus d'erreurs
            var errorProneEndpoints = metrics
                .Where(m => m.Value.FailedRequests > 0)
                .OrderByDescending(m => m.Value.ErrorRate)
                .Take(10)
                .Select(m => new
                {
                    endpoint = m.Key,
                    errorRate = Math.Round(m.Value.ErrorRate, 2),
                    failedRequests = m.Value.FailedRequests,
                    totalRequests = m.Value.TotalRequests
                })
                .ToList();

            return Ok(new
            {
                topEndpoints,
                slowestEndpoints,
                errorProneEndpoints,
                overallStats = new
                {
                    totalRequests = metrics.Values.Sum(m => m.TotalRequests),
                    successRate = metrics.Values.Sum(m => m.TotalRequests) > 0
                        ? Math.Round((double)metrics.Values.Sum(m => m.SuccessfulRequests) / metrics.Values.Sum(m => m.TotalRequests) * 100, 2)
                        : 0,
                    averageResponseTime = metrics.Values.Any()
                        ? Math.Round(metrics.Values.Average(m => m.AverageDurationMs), 2)
                        : 0
                },
                timestamp = DateTime.UtcNow
            });
        }
    }
}

