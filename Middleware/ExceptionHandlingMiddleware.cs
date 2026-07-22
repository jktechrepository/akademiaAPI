using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace akademiaAPI.Middleware
{
    /// <summary>
    /// Middleware pour gérer globalement toutes les exceptions
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IWebHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Logger l'exception avec tous les détails
            _logger.LogError(
                exception,
                "🔥 Exception non gérée: {ExceptionType} - {Message} | Path: {Path} | Method: {Method}",
                exception.GetType().Name,
                exception.Message,
                context.Request.Path,
                context.Request.Method
            );

            // Déterminer le status code et le message selon le type d'exception
            var (statusCode, title, message) = exception switch
            {
                ArgumentNullException => (HttpStatusCode.BadRequest, "Argument manquant", "Un paramètre requis est manquant."),
                ArgumentException => (HttpStatusCode.BadRequest, "Argument invalide", exception.Message),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Non autorisé", "Vous n'êtes pas autorisé à effectuer cette action."),
                KeyNotFoundException => (HttpStatusCode.NotFound, "Ressource introuvable", "La ressource demandée n'existe pas."),
                InvalidOperationException => (HttpStatusCode.BadRequest, "Opération invalide", exception.Message),
                _ => (HttpStatusCode.InternalServerError, "Erreur serveur", "Une erreur interne s'est produite.")
            };

            // Créer la réponse d'erreur
            var problemDetails = new ProblemDetails
            {
                Status = (int)statusCode,
                Title = title,
                Detail = message,
                Instance = context.Request.Path
            };

            // En développement, ajouter la stack trace
            if (_environment.IsDevelopment())
            {
                problemDetails.Extensions["exceptionType"] = exception.GetType().Name;
                problemDetails.Extensions["stackTrace"] = exception.StackTrace;
                problemDetails.Extensions["innerException"] = exception.InnerException?.Message;
            }

            // Ajouter le Correlation ID si disponible
            if (context.Response.Headers.ContainsKey("X-Correlation-ID"))
            {
                problemDetails.Extensions["correlationId"] = context.Response.Headers["X-Correlation-ID"].ToString();
            }

            // Configurer la réponse
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            // Sérialiser et envoyer la réponse
            var json = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await context.Response.WriteAsync(json);
        }
    }
}

