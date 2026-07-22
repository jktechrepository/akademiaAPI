using System.Diagnostics;
using System.Collections.Concurrent;

namespace akademiaAPI.Middleware
{
    /// <summary>
    /// Middleware pour collecter les métriques de performance
    /// </summary>
    public class PerformanceMetricsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PerformanceMetricsMiddleware> _logger;
        
        // Stockage en mémoire des métriques
        private static readonly ConcurrentDictionary<string, EndpointMetrics> _metrics = new();

        public PerformanceMetricsMiddleware(RequestDelegate next, ILogger<PerformanceMetricsMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var endpoint = $"{context.Request.Method} {context.Request.Path}";

            try
            {
                await _next(context);
                stopwatch.Stop();

                // Enregistrer les métriques
                RecordMetric(endpoint, stopwatch.ElapsedMilliseconds, context.Response.StatusCode, success: true);
            }
            catch
            {
                stopwatch.Stop();
                RecordMetric(endpoint, stopwatch.ElapsedMilliseconds, 500, success: false);
                throw;
            }
        }

        private void RecordMetric(string endpoint, long durationMs, int statusCode, bool success)
        {
            _metrics.AddOrUpdate(
                endpoint,
                new EndpointMetrics
                {
                    Endpoint = endpoint,
                    TotalRequests = 1,
                    SuccessfulRequests = success ? 1 : 0,
                    FailedRequests = success ? 0 : 1,
                    TotalDurationMs = durationMs,
                    MinDurationMs = durationMs,
                    MaxDurationMs = durationMs,
                    LastRequestTime = DateTime.UtcNow,
                    StatusCodes = new ConcurrentDictionary<int, int> { [statusCode] = 1 }
                },
                (key, existing) =>
                {
                    existing.TotalRequests++;
                    if (success)
                        existing.SuccessfulRequests++;
                    else
                        existing.FailedRequests++;

                    existing.TotalDurationMs += durationMs;
                    existing.MinDurationMs = Math.Min(existing.MinDurationMs, durationMs);
                    existing.MaxDurationMs = Math.Max(existing.MaxDurationMs, durationMs);
                    existing.LastRequestTime = DateTime.UtcNow;

                    existing.StatusCodes.AddOrUpdate(statusCode, 1, (_, count) => count + 1);

                    return existing;
                }
            );

            // Logger les requêtes lentes (> 1000ms)
            if (durationMs > 1000)
            {
                _logger.LogWarning(
                    "🐌 Requête lente détectée: {Endpoint} a pris {Duration}ms",
                    endpoint,
                    durationMs
                );
            }
        }

        /// <summary>
        /// Récupérer toutes les métriques collectées
        /// </summary>
        public static Dictionary<string, EndpointMetrics> GetAllMetrics()
        {
            return new Dictionary<string, EndpointMetrics>(_metrics);
        }

        /// <summary>
        /// Réinitialiser toutes les métriques
        /// </summary>
        public static void ResetMetrics()
        {
            _metrics.Clear();
        }
    }

    /// <summary>
    /// Classe pour stocker les métriques d'un endpoint
    /// </summary>
    public class EndpointMetrics
    {
        public string Endpoint { get; set; } = string.Empty;
        public long TotalRequests { get; set; }
        public long SuccessfulRequests { get; set; }
        public long FailedRequests { get; set; }
        public long TotalDurationMs { get; set; }
        public long MinDurationMs { get; set; }
        public long MaxDurationMs { get; set; }
        public DateTime LastRequestTime { get; set; }
        public ConcurrentDictionary<int, int> StatusCodes { get; set; } = new();

        public double AverageDurationMs => TotalRequests > 0 ? (double)TotalDurationMs / TotalRequests : 0;
        public double SuccessRate => TotalRequests > 0 ? (double)SuccessfulRequests / TotalRequests * 100 : 0;
        public double ErrorRate => TotalRequests > 0 ? (double)FailedRequests / TotalRequests * 100 : 0;
    }
}

