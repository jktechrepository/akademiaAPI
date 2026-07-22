using System.Diagnostics;
using Serilog;
using Serilog.Context;

namespace akademiaAPI.Middleware
{
    /// <summary>
    /// Middleware pour logger automatiquement toutes les requêtes HTTP
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Générer un Correlation ID unique pour cette requête
            var correlationId = context.Request.Headers["X-Correlation-ID"].FirstOrDefault() 
                ?? Guid.NewGuid().ToString("N")[..13].ToUpper();
            
            // Ajouter le Correlation ID aux headers de réponse
            context.Response.Headers.Add("X-Correlation-ID", correlationId);

            // Enrichir tous les logs de cette requête avec le Correlation ID
            using (LogContext.PushProperty("CorrelationId", correlationId))
            using (LogContext.PushProperty("RequestPath", context.Request.Path))
            using (LogContext.PushProperty("RequestMethod", context.Request.Method))
            using (LogContext.PushProperty("ClientIP", context.Connection.RemoteIpAddress?.ToString()))
            {
                var stopwatch = Stopwatch.StartNew();
                
                try
                {
                    // Logger la requête entrante
                    _logger.LogInformation(
                        "📥 {RequestMethod} {RequestPath} démarrée - IP: {ClientIP}",
                        context.Request.Method,
                        context.Request.Path,
                        context.Connection.RemoteIpAddress?.ToString()
                    );

                    // Exécuter la requête
                    await _next(context);

                    stopwatch.Stop();

                    // Logger la réponse
                    var statusCode = context.Response.StatusCode;
                    var logLevel = statusCode >= 500 ? LogLevel.Error :
                                   statusCode >= 400 ? LogLevel.Warning :
                                   LogLevel.Information;

                    var emoji = statusCode >= 500 ? "❌" :
                                statusCode >= 400 ? "⚠️" :
                                statusCode >= 300 ? "↪️" :
                                "✅";

                    _logger.Log(
                        logLevel,
                        "{Emoji} {RequestMethod} {RequestPath} complétée avec {StatusCode} en {Duration}ms",
                        emoji,
                        context.Request.Method,
                        context.Request.Path,
                        statusCode,
                        stopwatch.ElapsedMilliseconds
                    );
                }
                catch (Exception ex)
                {
                    stopwatch.Stop();
                    
                    _logger.LogError(
                        ex,
                        "❌ {RequestMethod} {RequestPath} a échoué après {Duration}ms",
                        context.Request.Method,
                        context.Request.Path,
                        stopwatch.ElapsedMilliseconds
                    );
                    
                    throw; // Re-throw pour que l'ExceptionHandlingMiddleware le gère
                }
            }
        }
    }
}

