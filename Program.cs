using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Services;
using akademiaAPI.Services.Repositories;
using akademiaAPI.Middleware;
using akademiaAPI.HealthChecks;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using FirebaseAdmin;
using Microsoft.AspNetCore.ResponseCompression;
using System.IO.Compression;
using Serilog;
using Serilog.Events;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;

// 🎯 PACK 1: Configuration de Serilog (Logging structuré)
// Configurer Serilog AVANT de créer le builder pour capturer tous les logs de démarrage
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .Enrich.WithProperty("Application", "AkademiaAPI")
    .CreateLogger();

try
{
    Log.Information("🚀 Démarrage de l'application AkademiaAPI");

    // Si on est en design-time (outils EF), on évite d'exécuter le pipeline applicatif
    if (IsEfDesignTime())
    {
        Log.Information("🛠️ EF design-time détecté: exécution de Program.cs bypassée.");
        return; // Laisser les outils EF continuer sans démarrer l'hôte
    }

var builder = WebApplication.CreateBuilder(args);

// 🎯 PACK 1: Utiliser Serilog comme logger principal
builder.Host.UseSerilog();

// Configuration pour écouter sur toutes les interfaces réseau
builder.WebHost.UseUrls("https://0.0.0.0:7104", "http://0.0.0.0:5004");

// 🚀 OPTIMISATION 1: Compression des réponses HTTP (Gzip + Brotli)
// Réduit la taille des réponses de 60-80% → Gain énorme sur la bande passante
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true; // Activer pour HTTPS
    options.Providers.Add<BrotliCompressionProvider>(); // Brotli = meilleure compression
    options.Providers.Add<GzipCompressionProvider>(); // Gzip = fallback
    
    // Types MIME à compresser (JSON, XML, etc.)
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/json", "application/xml", "text/json", "text/xml" });
});

// Configuration de la compression Brotli (meilleure mais plus lente)
builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Fastest; // Balance entre vitesse et compression
});

// Configuration de la compression Gzip (plus rapide mais moins efficace)
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.Optimal; // Meilleure compression
});

// 🚀 OPTIMISATION 3: Memory Cache  
// Ajouter le cache en mémoire pour les données statiques
builder.Services.AddMemoryCache();

// 🔐 PHASE 1 JWT: Configuration de l'authentification JWT
// Documentation: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
            System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
        
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // Pas de tolérance d'horloge
    };

    // Événements pour logging
    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogWarning("🔐 Authentification JWT échouée: {Exception}", context.Exception.Message);
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            var userId = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            logger.LogDebug("🔑 Token JWT validé pour l'utilisateur {UserId}", userId);
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogWarning("⚠️ Accès refusé: Token manquant ou invalide - Path: {Path}", context.Request.Path);
            return Task.CompletedTask;
        },
        OnMessageReceived = context =>
        {
            // 🔔 SignalR: Permettre l'authentification via query string pour SignalR
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
            {
                context.Token = accessToken;
            }
            
            return Task.CompletedTask;
        }
    };
});

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // 🔧 Solution pour les références circulaires JSON (IgnoreCycles pour éviter les références $id/$ref)
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true; // Pour un JSON plus lisible
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull; // Ignorer les valeurs null
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "akademiaAPI",
        Version = "v1",
        Description = "Akademia - API sécurisée avec JWT"
    });

    // 🔐 PHASE 1 JWT: Configuration Swagger pour supporter JWT
    // Ajouter le bouton "Authorize" dans Swagger UI
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Entrez votre token JWT dans le format: Bearer {votre token}"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddDbContext<akademiaDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("AkademiaConnection"),
        new MySqlServerVersion(new Version(8, 0, 21)),
        mySqlOptions => mySqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null)
    ));

// 🎯 PACK 2: Health Checks (Monitoring de la santé de l'application)
builder.Services.AddHealthChecks()
    .AddMySql(
        connectionString: builder.Configuration.GetConnectionString("AkademiaConnection")!,
        name: "database",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: new[] { "db", "mysql" })
    .AddCheck<FirebaseHealthCheck>(
        name: "firebase",
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded,
        tags: new[] { "firebase", "notifications" });

// Enregistrement des repositories (suppression des duplications)
builder.Services.AddScoped<IEtudiantRepository, EtudiantService>();
builder.Services.AddScoped<ISiteRepository, SiteService>();
builder.Services.AddScoped<IPromotionRepository, PromotionService>();
builder.Services.AddScoped<IUtilisateurRepository, UtilisateurService>();
builder.Services.AddScoped<IUsernameGeneratorService, UsernameGeneratorService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
builder.Services.AddScoped<IInscriptionRepository, InscriptionService>();
builder.Services.AddScoped<ExcelInscriptionService>();
builder.Services.AddScoped<ExcelPaiementService>();
builder.Services.AddScoped<INoteRepository, NoteService>();
builder.Services.AddScoped<ICoursRepository, CoursService>();
builder.Services.AddScoped<IAffectationCoursRepository, AffectationCoursService>();
builder.Services.AddScoped<IMessageRepository, MessageService>();
builder.Services.AddScoped<IPresenceEtudiantsRepository, PresenceService>();
builder.Services.AddScoped<IEnseignantRepository, EnseignantService>();
builder.Services.AddScoped<IAnneeAccademiqueRepository, AnneeAccademiqueService>();
builder.Services.AddScoped<IFraisRepository, FraisService>();
builder.Services.AddScoped<IPaiementRepository, PaiementService>();
builder.Services.AddScoped<IRoleRepository, RoleService>();
builder.Services.AddScoped<IDepartementRepository, DepartementService>();
builder.Services.AddScoped<IOptionRepository, OptionService>();
builder.Services.AddScoped<IFaculteRepository, FaculteService>();
builder.Services.AddScoped<IUniversiteRepository, UniversiteService>();
builder.Services.AddScoped<ISeanceRepository, SeanceService>();
builder.Services.AddScoped<IGroupeMessageRepository, GroupeMessageService>();
builder.Services.AddScoped<IDocumentRepository, DocumentService>();
builder.Services.AddScoped<IRessourcePedagogiqueRepository, RessourcePedagogiqueService>();
builder.Services.AddScoped<IEvaluationRepository, EvaluationService>();
builder.Services.AddScoped<INotificationRepository, NotificationService>();
builder.Services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceService>();
builder.Services.AddScoped<NotificationOrchestratorService>();
builder.Services.AddScoped<IV_UtilisateurRepository, V_UtilisateurService>();
builder.Services.AddScoped<IV_EtudiantRepository, V_EtudiantService>();
builder.Services.AddScoped<IEtudiantParSiteRepository, EtudiantParSiteService>();
builder.Services.AddScoped<IVuePaiementsFraisParSiteRepository, VuePaiementsFraisParSiteService>();
builder.Services.AddScoped<IVuePointagePresenceParSiteRepository, VuePointagePresenceParSiteService>();
builder.Services.AddScoped<ICoursPromotionRepository, CoursPromotionService>();
builder.Services.AddScoped<IUserDeviceRepository, UserDeviceService>();

// 🆕 Enregistrer les nouveaux services: Agents et Pointage Personnel
builder.Services.AddScoped<IAgentRepository, AgentService>();
builder.Services.AddScoped<IPresenceAgentsRepository, PresenceAgentsService>();

// Enregistrer le service Firebase Notification via l'interface (permet le mocking dans les tests)
builder.Services.AddScoped<IFirebaseNotificationService, FirebaseNotificationService>();

// 🔐 MULTI-ROLE: Enregistrer le service de gestion des rôles utilisateur
builder.Services.AddScoped<IUserRoleRepository, UserRoleService>();

// 🔐 PERMISSIONS
// TODO: Réimplémenter les services de permissions si nécessaire
// builder.Services.AddScoped<IPermissionRepository, PermissionService>();
// builder.Services.AddScoped<IRolePermissionRepository, RolePermissionService>();
// builder.Services.AddScoped<IUserPermissionRepository, UserPermissionService>();

// 🔐 PHASE 1 JWT: Enregistrer le service JWT (avec injection du service UtilisateurRoleRepository)
builder.Services.AddScoped<IJwtService>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var logger = sp.GetRequiredService<ILogger<JwtService>>();
    var userRoleRepository = sp.GetRequiredService<IUserRoleRepository>();
    return new JwtService(configuration, logger, userRoleRepository);
});

// 🔐 PHASE 2 AUTORISATIONS: Enregistrer le service d'autorisation
builder.Services.AddScoped<IUserAuthorizationService>(sp =>
{
    var context = sp.GetRequiredService<akademiaDbContext>();
    var logger = sp.GetRequiredService<ILogger<AuthorizationService>>();
    return new AuthorizationService(context, logger);
});

// 🔔 SignalR: Enregistrer le service de notifications en temps réel
builder.Services.AddScoped<ISignalRNotificationService, SignalRNotificationService>();

// 🔔 SignalR: Ajouter SignalR avec configuration
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
    options.KeepAliveInterval = TimeSpan.FromSeconds(15); // Ping toutes les 15 secondes
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30); // Timeout après 30 secondes
    options.HandshakeTimeout = TimeSpan.FromSeconds(15); // Timeout de handshake
});

// Configuration CORS améliorée
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            if (builder.Environment.IsDevelopment())
            {
                // En développement, permettre toutes les origines
                policy.SetIsOriginAllowed(origin => true)
                      .AllowAnyHeader()
                      .AllowAnyMethod()
                      .AllowCredentials();
            }
            else
            {
                // ✅ PRODUCTION : Configuration CORS complète et sécurisée
                var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
                
                if (allowedOrigins != null && allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                          .WithHeaders(
                              "Content-Type",
                              "Authorization",
                              "Accept",
                              "Origin",
                              "X-Requested-With",
                              "Cache-Control",  // ✅ AJOUTÉ pour le web
                              "Pragma",         // ✅ AJOUTÉ pour le web
                              "Expires"         // ✅ AJOUTÉ pour le web
                          )
                          .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS")
                          .AllowCredentials()
                          .SetPreflightMaxAge(TimeSpan.FromMinutes(10)); // Cache des réponses preflight
                }
                else
                {
                    // Fallback : Autoriser toutes les origines (moins sécurisé)
                    Log.Warning("⚠️ Aucune origine CORS configurée ! Utilisation du mode permissif.");
                    policy.SetIsOriginAllowed(origin => true)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                }
            }
        });
});

// ✨ Initialiser Firebase Admin SDK au démarrage (pas en design-time)
if (!IsEfDesignTime())
{
    var firebaseCredentialsPath = builder.Configuration["Firebase:CredentialsPath"] ?? "firebase-credentials.json";
    FirebaseNotificationService.InitializeFirebase(firebaseCredentialsPath);
}

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Swagger disponible dans tous les environnements
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "akademiaAPI v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "akademiaAPI - Documentation";
});

// Redirection HTTPS seulement en production
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// 🎯 PACK 1: Middlewares personnalisés (doivent être AVANT UseRouting)
// L'ordre est important!
app.UseMiddleware<ExceptionHandlingMiddleware>();     // 1. Capture les exceptions
app.UseMiddleware<PerformanceMetricsMiddleware>();    // 2. Mesure les performances  
app.UseMiddleware<RequestLoggingMiddleware>();        // 3. Log les requêtes (avec Correlation ID)

// 🚀 OPTIMISATION 1: Activer la compression (doit être avant UseRouting)
// Toutes les réponses seront automatiquement compressées (Brotli si supporté, sinon Gzip)
app.UseResponseCompression();

app.UseCors("AllowFrontend");

app.UseRouting();

// 🔐 PHASE 1 JWT: Activer l'authentification (DOIT être avant UseAuthorization)
app.UseAuthentication();

// 🔐 PHASE 2 AUTORISATIONS: Middleware d'autorisation personnalisé (APRÈS authentication)
// app.UseCustomAuthorization();                         // 4. Vérification des permissions - TEMPORAIREMENT DÉSACTIVÉ

app.UseAuthorization();

// 🎯 PACK 2: Endpoints Health Checks
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
    ResultStatusCodes =
    {
        [Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Healthy] = StatusCodes.Status200OK,
        [Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded] = StatusCodes.Status200OK,
        [Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

// Health check simple (texte brut) pour les load balancers
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false // Pas de checks, retourne juste 200 OK si l'app répond
});

// Health check détaillé (JSON) uniquement pour la base de données
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("db"),
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.MapControllers();

// 🔔 SignalR: Mapper le hub de notifications
app.MapHub<akademiaAPI.Hubs.NotificationHub>("/hubs/notifications");

// Apply migrations and initialize default data (pas en design-time)
if (!IsEfDesignTime())
{
    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        try
        {
            var context = services.GetRequiredService<akademiaDbContext>();
            var logger = services.GetRequiredService<ILogger<Program>>();
            
            // 1. Appliquer les migrations d'abord
            logger.LogInformation("Application des migrations à la base de données...");
           /* try
            {
                context.Database.Migrate();
                logger.LogInformation("Migrations appliquées avec succès.");
            }
            catch (MySqlConnector.MySqlException ex) when (ex.Message.Contains("already exists"))
            {
                logger.LogWarning("Certaines tables existent déjà. Synchronisation de l'historique des migrations...");
                
                // Marquer manuellement la migration comme appliquée
                var migrationId = "20251017105830_InitialCreate";
                var productVersion = "6.0.25";
                
                try
                {
                    await context.Database.ExecuteSqlRawAsync(
                        "INSERT INTO __EFMigrationsHistory (MigrationId, ProductVersion) VALUES ({0}, {1}) ON DUPLICATE KEY UPDATE ProductVersion = {1}",
                        migrationId, productVersion);
                    logger.LogInformation("Historique des migrations synchronisé avec succès.");
                }
                catch (Exception syncEx)
                {
                    logger.LogWarning(syncEx, "Impossible de synchroniser l'historique des migrations, mais l'application continue.");
                }
            } */
            
            // 2. Créer les vues SQL
            logger.LogInformation("Création des vues SQL...");
            context.CreateViewEtudiantParSite();
            context.CreateViewVuePaiementsFraisParSite();
            context.CreateViewVuePointagePresenceParSite();
            context.CreateViewV_Utilisateurs();
            logger.LogInformation("Vues SQL créées avec succès.");
            
            // 2.5. 🚀 Créer les index de performance
            logger.LogInformation("Création des index de performance...");
            context.CreatePerformanceIndexes();
            logger.LogInformation("Index de performance créés avec succès.");
            
            // 3. Corriger la colonne IsPrimary si nécessaire
            logger.LogInformation("Vérification de la colonne IsPrimary...");
            await EnsureIsPrimaryColumnExistsAsync(context, (Microsoft.Extensions.Logging.ILogger)logger);
            logger.LogInformation("Colonne IsPrimary vérifiée.");

            // 4. Ajouter la colonne DefaultUsername si elle n'existe pas
            logger.LogInformation("Vérification de la colonne DefaultUsername...");
            await EnsureDefaultUsernameColumnExistsAsync(context, (Microsoft.Extensions.Logging.ILogger)logger);
            logger.LogInformation("Colonne DefaultUsername vérifiée.");

            // 4. Initialiser les données par défaut (Super-Admin + Université)
            logger.LogInformation("Initialisation des données par défaut...");
            await InitializeDefaultDataAsync(context, (Microsoft.Extensions.Logging.ILogger)logger);
            logger.LogInformation("Données par défaut initialisées avec succès.");
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "Une erreur s'est produite lors de l'initialisation de la base de données.");
            // Ne pas faire échouer l'application pour les erreurs d'initialisation
            logger.LogWarning("L'application continue malgré l'erreur d'initialisation.");
        }
    }
}

Log.Information("✅ Application démarrée et prête à recevoir des requêtes");
Log.Information("📊 Endpoints disponibles:");
Log.Information("   - Health Check: /health");
Log.Information("   - Métriques: /api/metrics");
Log.Information("   - Swagger: /swagger");

app.Run();

Log.Information("🛑 Application arrêtée");

}
catch (Exception ex)
{
    // Pendant le design-time EF, une StopTheHostException est volontairement lancée
    // pour arrêter l'hôte. On l'ignore pour éviter de faire échouer Add-Migration.
    if (ex.GetType().FullName?.Contains("StopTheHostException") == true)
    {
        Log.Information("🛠️ EF design-time: StopTheHostException interceptée et ignorée.");
        return;
    }

    Log.Fatal(ex, "❌ L'application a échoué au démarrage");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

// Fonction d'initialisation des données par défaut
static async Task InitializeDefaultDataAsync(akademiaDbContext context, Microsoft.Extensions.Logging.ILogger logger)
{
    try
    {
        // 1. Créer le rôle Super-Admin s'il n'existe pas
        var superAdminRole = await context.Roles.FirstOrDefaultAsync(r => r.Nom == "Super-Admin");
        if (superAdminRole == null)
        {
            superAdminRole = new Role
            {
                Nom = "Super-Admin",
                DateCreation = DateTime.Now
            };
            context.Roles.Add(superAdminRole);
            await context.SaveChangesAsync();
            logger.LogInformation("Rôle 'Super-Admin' créé avec succès.");
        }

        // 1.1. 🆕 Créer le rôle Agent s'il n'existe pas
        var agentRole = await context.Roles.FirstOrDefaultAsync(r => r.Nom == "Agent");
        if (agentRole == null)
        {
            agentRole = new Role
            {
                Nom = "Agent",
                Statut = true,
                DateCreation = DateTime.Now
            };
            context.Roles.Add(agentRole);
            await context.SaveChangesAsync();
            logger.LogInformation("✅ Rôle 'Agent' créé avec succès.");
        }

        // 2. Créer l'université par défaut si elle n'existe pas
        var defaultUniversite = await context.Universites.FirstOrDefaultAsync();
        if (defaultUniversite == null)
        {
            defaultUniversite = new Universite
            {
                NomUniversite = "Kansa Akademique",
                Description = "Université par défaut du système akademia",
                Logo = "https://example.com/logo.png",
                Telephone = "+243000000000",
                EmailContact = "contact@akademia.cd",
                SiteWeb = "https://kansaakademia.cd",
                DateCreation = DateTime.Now
            };
            context.Universites.Add(defaultUniversite);
            await context.SaveChangesAsync();
            logger.LogInformation($"Université '{defaultUniversite.NomUniversite}' créée avec succès.");
        }

        // 3. Créer le site par défaut associé à l'université s'il n'existe pas
        var defaultSite = await context.Sites.FirstOrDefaultAsync(s => s.IdUniversite == defaultUniversite.IdUniversite);
        if (defaultSite == null)
        {
            defaultSite = new Site
            {
                Nom = defaultUniversite.NomUniversite, // Nom identique à l'université
                Slogan = "Excellence et Innovation",
                Longitute = "15.3229", // Coordonnées de Kinshasa
                Latitude = "-4.3250",
                Type = "Université",
                Logo = defaultUniversite.Logo,
                Telephone = defaultUniversite.Telephone,

                EmailContact = defaultUniversite.EmailContact,
                SiteWeb = defaultUniversite.SiteWeb,
                Description = $"Site principal de {defaultUniversite.NomUniversite}",
                Province = "Kinshasa",
                Ville = "Kinshasa",
                Commune = "Gombe",
                Quartier = "Centre",
                Avenue = "Avenue de la Liberté",
                Numero = "1",
                DateCreation = DateTime.Now,
                IdUniversite = defaultUniversite.IdUniversite
            };
            context.Sites.Add(defaultSite);
            await context.SaveChangesAsync();
            logger.LogInformation($"Site par défaut '{defaultSite.Nom}' créé avec succès pour l'université '{defaultUniversite.NomUniversite}'.");
        }

        // 4. Créer l'utilisateur Super-Admin s'il n'existe pas
        var superAdminUser = await context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == "superadmin@akademia.cd");
        if (superAdminUser == null)
        {
            superAdminUser = new Utilisateur
            {
                ReferenceUtilisateur = Guid.NewGuid(),
                NomUtilisateur = "Super",
                PostNomUtilisateur = "Admin",
                PrenomUtilisateur = "Admin",
                Email = "superadmin@akademia.cd",
                Telephone = "+243000000001",
                PhotoUrl = null,
                LieuNaissance = "Kinshasa",
                DateNaissance = new DateTime(1960, 1, 1),
                Genre = "M",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Super-Admin"),
                Statut = true,
                DateCreation = DateTime.Now,
                IsConnecte = false,
                IdRole = superAdminRole.IdRole,
                IdUniversite = defaultUniversite.IdUniversite,
                Province = "Kinshasa",
                Ville = "Kinshasa",
                Commune = "Gombe",
                Quartier = "Centre",
                Avenue = "Avenue de la Liberté",
                Numero = "1"
            };
            context.Utilisateurs.Add(superAdminUser);
            await context.SaveChangesAsync();
            logger.LogInformation($"Utilisateur Super-Admin créé - Email: {superAdminUser.Email}, Mot de passe: Super-Admin");
        }

        // 5. Créer l'utilisateur Admin s'il n'existe pas
        var adminUser = await context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == "admin@akademia.cd");
        if (adminUser == null)
        {
            // Récupérer le rôle Admin
            var adminRole = await context.Roles.FirstOrDefaultAsync(r => r.Nom == "Admin");
            if (adminRole != null)
            {
                adminUser = new Utilisateur
                {
                    ReferenceUtilisateur = Guid.NewGuid(),
                    NomUtilisateur = "Admin",
                    PostNomUtilisateur = "Université",
                    PrenomUtilisateur = "Gestionnaire",
                    Email = "admin@akademia.cd",
                    Telephone = "+2430000002",
                    PhotoUrl = null,
                    LieuNaissance = "Kinshasa",
                    DateNaissance = new DateTime(1960, 1, 1),
                    Genre = "M",
                    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("Admin"),
                    Statut = true,
                    DateCreation = DateTime.Now,
                    IsConnecte = false,
                    IdRole = adminRole.IdRole,
                    IdUniversite = defaultUniversite.IdUniversite,
                    Province = "Kinshasa",
                    Ville = "Kinshasa",
                    Commune = "Gombe",
                    Quartier = "Centre",
                    Avenue = "Avenue de la Liberté",
                    Numero = "2"
                };
                context.Utilisateurs.Add(adminUser);
                await context.SaveChangesAsync();
                logger.LogInformation($"Utilisateur Admin créé - Email: {adminUser.Email}, Mot de passe: Admin");
            }
            else
            {
                logger.LogWarning("Rôle 'Admin' non trouvé. Impossible de créer l'utilisateur Admin.");
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erreur lors de l'initialisation des données par défaut");
        throw;
    }
}

// Détection robuste du mode design-time EF
static bool IsEfDesignTime()
{
    try
    {
        // Présence de l'assembly de design EF dans l'AppDomain
        var isDesignAssemblyLoaded = AppDomain.CurrentDomain
            .GetAssemblies()
            .Any(a => a.FullName.StartsWith("Microsoft.EntityFrameworkCore.Design"));

        // Arguments contenant "ef" (dotnet-ef / PMC)
        var args = Environment.GetCommandLineArgs();
        var hasEfArg = args.Any(a => a.Contains("ef", StringComparison.OrdinalIgnoreCase));

        return isDesignAssemblyLoaded || hasEfArg;
    }
    catch
    {
        return false;
    }
}

// Méthode pour s'assurer que la colonne IsPrimary existe (renommage depuis EstRolePrincipal)
async Task EnsureIsPrimaryColumnExistsAsync(akademiaDbContext context, Microsoft.Extensions.Logging.ILogger logger)
{
    try
    {
        // Exécuter le script SQL pour renommer la colonne si nécessaire
        var sql = @"
            -- Vérifier si la colonne EstRolePrincipal existe encore
            SET @column_estroleprincipal_exists = (
                SELECT COUNT(*) 
                FROM information_schema.columns 
                WHERE table_schema = DATABASE() 
                AND table_name = 'UserRoles'
                AND column_name = 'EstRolePrincipal'
            );

            -- Vérifier si la colonne IsPrimary existe
            SET @column_isprimary_exists = (
                SELECT COUNT(*) 
                FROM information_schema.columns 
                WHERE table_schema = DATABASE() 
                AND table_name = 'UserRoles'
                AND column_name = 'IsPrimary'
            );

            -- Si EstRolePrincipal existe et IsPrimary n'existe pas, renommer
            SET @sql_rename = IF(@column_estroleprincipal_exists > 0 AND @column_isprimary_exists = 0,
                'ALTER TABLE `UserRoles` CHANGE COLUMN `EstRolePrincipal` `IsPrimary` TINYINT(1) NOT NULL DEFAULT 0',
                IF(@column_isprimary_exists > 0,
                    'SELECT ''Column IsPrimary already exists'' AS Message',
                    'SELECT ''Neither column exists'' AS Message'
                )
            );

            PREPARE stmt FROM @sql_rename;
            EXECUTE stmt;
            DEALLOCATE PREPARE stmt;

            -- Renommer l'index si nécessaire
            SET @index_old_exists = (
                SELECT COUNT(*) 
                FROM information_schema.statistics 
                WHERE table_schema = DATABASE() 
                AND table_name = 'UserRoles'
                AND index_name = 'IX_UserRoles_IdUtilisateur_EstRolePrincipal'
            );

            SET @index_new_exists = (
                SELECT COUNT(*) 
                FROM information_schema.statistics 
                WHERE table_schema = DATABASE() 
                AND table_name = 'UserRoles'
                AND index_name = 'IX_UserRoles_IdUtilisateur_IsPrimary'
            );

            SET @sql_rename_index = IF(@index_old_exists > 0 AND @index_new_exists = 0,
                'ALTER TABLE `UserRoles` RENAME INDEX `IX_UserRoles_IdUtilisateur_EstRolePrincipal` TO `IX_UserRoles_IdUtilisateur_IsPrimary`',
                IF(@index_new_exists > 0,
                    'SELECT ''Index IsPrimary already exists'' AS Message',
                    'SELECT ''Index does not exist'' AS Message'
                )
            );

            PREPARE stmt FROM @sql_rename_index;
            EXECUTE stmt;
            DEALLOCATE PREPARE stmt;
        ";

        await context.Database.ExecuteSqlRawAsync(sql);
        logger.LogInformation("Colonne IsPrimary vérifiée/corrigée avec succès");
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Erreur lors de la vérification de la colonne IsPrimary, mais l'application continue");
    }
}

// Méthode pour s'assurer que la colonne DefaultUsername existe
async Task EnsureDefaultUsernameColumnExistsAsync(akademiaDbContext context, Microsoft.Extensions.Logging.ILogger logger)
{
    try
    {
        // Exécuter le script SQL pour ajouter la colonne et corriger les données
        var sql = @"
            -- Ajouter la colonne DefaultUsername si elle n'existe pas
            SET @column_exists = (SELECT COUNT(*) 
                                 FROM INFORMATION_SCHEMA.COLUMNS 
                                 WHERE TABLE_SCHEMA = DATABASE() 
                                 AND TABLE_NAME = 'Utilisateurs' 
                                 AND COLUMN_NAME = 'DefaultUsername');

            SET @sql_add_column = IF(@column_exists = 0,
                'ALTER TABLE Utilisateurs ADD COLUMN DefaultUsername VARCHAR(50) NOT NULL DEFAULT ''''',
                'SELECT ''Column DefaultUsername already exists'' AS Message');

            PREPARE stmt FROM @sql_add_column;
            EXECUTE stmt;
            DEALLOCATE PREPARE stmt;

            -- Corriger les valeurs vides en générant des usernames uniques
            UPDATE Utilisateurs 
            SET DefaultUsername = CONCAT('user', IdUtilisateur, '_', UNIX_TIMESTAMP())
            WHERE DefaultUsername = '' OR DefaultUsername IS NULL;

            -- Supprimer l'index s'il existe (pour le recréer)
            SET @index_exists = (SELECT COUNT(*) 
                                FROM INFORMATION_SCHEMA.STATISTICS 
                                WHERE TABLE_SCHEMA = DATABASE() 
                                AND TABLE_NAME = 'Utilisateurs' 
                                AND INDEX_NAME = 'IX_Utilisateurs_DefaultUsername');

            SET @sql_drop_index = IF(@index_exists > 0,
                'DROP INDEX IX_Utilisateurs_DefaultUsername ON Utilisateurs',
                'SELECT ''Index IX_Utilisateurs_DefaultUsername does not exist'' AS Message');

            PREPARE stmt FROM @sql_drop_index;
            EXECUTE stmt;
            DEALLOCATE PREPARE stmt;

            -- Créer l'index unique
            SET @sql_add_index = IF(@index_exists = 0 OR @index_exists > 0,
                'CREATE UNIQUE INDEX IX_Utilisateurs_DefaultUsername ON Utilisateurs(DefaultUsername(50))',
                'SELECT ''Index creation skipped'' AS Message');

            PREPARE stmt FROM @sql_add_index;
            EXECUTE stmt;
            DEALLOCATE PREPARE stmt;
        ";

        await context.Database.ExecuteSqlRawAsync(sql);
        logger.LogInformation("Colonne DefaultUsername et index créés/vérifiés avec succès");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erreur lors de la vérification/création de la colonne DefaultUsername");
        // Ne pas throw pour éviter de bloquer le démarrage de l'application
    }
}