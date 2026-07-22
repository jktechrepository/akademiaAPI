# 🔐 PLAN D'EXÉCUTION - SÉCURITÉ NIVEAU BANCAIRE

## 📋 Vue d'ensemble

Plan d'exécution détaillé pour élever la sécurité d'Akademia API du **Niveau 1 (Basique)** au **Niveau 4 (Bancaire)** en **4 semaines**.

---

## 🎯 OBJECTIFS

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║              🎯 OBJECTIFS DE SÉCURITÉ 🎯                   ║
║                                                            ║
║   NIVEAU ACTUEL:      Niveau 1 (Basique)                   ║
║   NIVEAU CIBLE:       Niveau 4 (Bancaire)                  ║
║                                                            ║
║   DURÉE:              4 semaines                           ║
║   DÉVELOPPEURS:       2 personnes                          ║
║   TESTS:              +1 semaine                           ║
║                                                            ║
║   AMÉLIORATIONS:      20 fonctionnalités                   ║
║   PRIORITÉ CRITIQUE:  15 fonctionnalités                   ║
║   PRIORITÉ HAUTE:     5 fonctionnalités                    ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## 📅 SEMAINE 1 - FONDATIONS SÉCURITÉ CRITIQUE

### **🎯 Objectif:** Implémenter les bases de sécurité essentielles

---

### **JOUR 1 - LUNDI : Cryptage des Données Sensibles** 🔒

#### **Tâches:**
1. ✅ Créer le service de cryptage (`EncryptionService`)
2. ✅ Configurer la clé de cryptage sécurisée
3. ✅ Modifier le modèle `Paiement` pour cryptage
4. ✅ Mettre à jour `PaiementService` avec cryptage/décryptage
5. ✅ Créer migration pour données existantes

#### **Livrables:**
```
✅ Models/EncryptionService.cs
✅ Services/Repositories/IEncryptionService.cs
✅ Mise à jour PaiementService.cs
✅ Migration base de données
✅ Tests unitaires EncryptionService
✅ Documentation CRYPTAGE_IMPLEMENTATION.md
```

#### **Code à créer:**
```csharp
// 1. Interface
public interface IEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
    string Hash(string data);
}

// 2. Service
public class EncryptionService : IEncryptionService
{
    // Implémentation AES-256
}

// 3. Configuration
builder.Services.AddSingleton<IEncryptionService, EncryptionService>();

// 4. Utilisation
paiement.ReferenceTransaction = _encryption.Encrypt(paiement.ReferenceTransaction);
```

#### **Tests:**
```bash
# Créer tests
dotnet new xunit -n AkademiaAPI.Tests
dotnet add AkademiaAPI.Tests reference AkademiaAPI

# Tests à créer
- EncryptionServiceTests.cs
  - Test_Encrypt_ShouldReturnEncryptedString
  - Test_Decrypt_ShouldReturnOriginalString
  - Test_EncryptDecrypt_ShouldBeReversible
```

**⏱️ Temps estimé:** 6-8 heures

---

### **JOUR 2 - MARDI : Audit Trail Complet** 📝

#### **Tâches:**
1. ✅ Créer le modèle `AuditLog`
2. ✅ Créer le service `AuditService`
3. ✅ Créer la migration pour table `AuditLogs`
4. ✅ Intégrer l'audit dans tous les contrôleurs de paiement
5. ✅ Créer endpoint de consultation des audits

#### **Livrables:**
```
✅ Models/AuditLog.cs
✅ Services/AuditService.cs
✅ Services/Repositories/IAuditService.cs
✅ Controllers/AuditController.cs
✅ Migration AjoutAuditLog
✅ Tests unitaires AuditService
✅ Documentation AUDIT_TRAIL_IMPLEMENTATION.md
```

#### **Code à créer:**
```csharp
// 1. Modèle
public class AuditLog
{
    public int IdAudit { get; set; }
    public int? UtilisateurId { get; set; }
    public string Action { get; set; }
    public string TableName { get; set; }
    public int? RecordId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? AdresseIP { get; set; }
    public double? MontantTransaction { get; set; }
    public DateTime DateAction { get; set; }
}

// 2. Service
public interface IAuditService
{
    Task LogActionAsync(string action, string tableName, ...);
    Task LogTransactionAsync(Paiement paiement, string action, int userId, string ip);
    Task<IEnumerable<AuditLog>> GetLogsAsync(int? userId, DateTime? startDate, DateTime? endDate);
}

// 3. DbContext
public DbSet<AuditLog> AuditLogs { get; set; }

// 4. Migration
dotnet ef migrations add AjoutAuditLog
dotnet ef database update
```

#### **Intégration dans PaiementController:**
```csharp
[HttpPost]
public async Task<ActionResult<Paiement>> CreatePaiement(Paiement paiement)
{
    var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
    var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
    
    var created = await _paiementRepository.CreateAsync(paiement);
    
    // Audit Trail
    await _auditService.LogTransactionAsync(created, "CREATE", userId, ip);
    
    return CreatedAtAction(nameof(GetPaiement), new { id = created.IdPaiement }, created);
}
```

**⏱️ Temps estimé:** 6-8 heures

---

### **JOUR 3 - MERCREDI : Secrets Management** 🔑

#### **Tâches:**
1. ✅ Configurer User Secrets pour développement
2. ✅ Configurer Azure Key Vault pour production
3. ✅ Migrer tous les secrets vers Key Vault
4. ✅ Supprimer secrets de `appsettings.json`
5. ✅ Mettre à jour `.gitignore`

#### **Livrables:**
```
✅ Configuration User Secrets
✅ Configuration Azure Key Vault
✅ Migration des secrets
✅ appsettings.json nettoyé
✅ .gitignore mis à jour
✅ Documentation SECRETS_MANAGEMENT.md
```

#### **Exécution:**

**Étape 1: User Secrets (Développement)**
```bash
# Initialiser User Secrets
cd AkademiaAPI
dotnet user-secrets init

# Migrer secrets
dotnet user-secrets set "EmailSettings:SmtpPassword" "votre_mot_de_passe_gmail"
dotnet user-secrets set "Jwt:SecretKey" "votre_jwt_secret_key"
dotnet user-secrets set "Security:EncryptionKey" "votre_encryption_key_32_bytes_base64"

# Mobile Money (à obtenir des opérateurs)
dotnet user-secrets set "MobileMoney:Vodacom:ApiKey" "votre_vodacom_api_key"
dotnet user-secrets set "MobileMoney:Vodacom:SecretKey" "votre_vodacom_secret_key"
dotnet user-secrets set "MobileMoney:Vodacom:WebhookSecret" "votre_vodacom_webhook_secret"

dotnet user-secrets set "MobileMoney:Airtel:ApiKey" "votre_airtel_api_key"
dotnet user-secrets set "MobileMoney:Airtel:SecretKey" "votre_airtel_secret_key"
dotnet user-secrets set "MobileMoney:Airtel:WebhookSecret" "votre_airtel_webhook_secret"

dotnet user-secrets set "MobileMoney:Orange:ApiKey" "votre_orange_api_key"
dotnet user-secrets set "MobileMoney:Orange:SecretKey" "votre_orange_secret_key"
dotnet user-secrets set "MobileMoney:Orange:WebhookSecret" "votre_orange_webhook_secret"

# SMS Service
dotnet user-secrets set "SMS:ApiKey" "votre_africas_talking_api_key"
```

**Étape 2: Azure Key Vault (Production)**
```csharp
// Program.cs
if (!builder.Environment.IsDevelopment())
{
    var keyVaultName = builder.Configuration["KeyVaultName"];
    var keyVaultUri = new Uri($"https://{keyVaultName}.vault.azure.net/");
    
    builder.Configuration.AddAzureKeyVault(
        keyVaultUri,
        new DefaultAzureCredential()
    );
}
```

**Étape 3: Nettoyer appsettings.json**
```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "noreply@akademia.cd",
    "SenderName": "Akademia Platform"
    // ❌ SUPPRIMER SmtpPassword (maintenant dans secrets)
  },
  "Jwt": {
    "Issuer": "AkademiaAPI",
    "Audience": "AkademiaClient",
    "ExpirationMinutes": 60
    // ❌ SUPPRIMER SecretKey (maintenant dans secrets)
  }
}
```

**⏱️ Temps estimé:** 4-6 heures

---

### **JOUR 4 - JEUDI : Authentification 2FA (Partie 1)** 📱

#### **Tâches:**
1. ✅ Créer le modèle `TwoFactorToken`
2. ✅ Créer le service `TwoFactorAuthService`
3. ✅ Créer la migration pour table `TwoFactorTokens`
4. ✅ Créer le service SMS (`SMSService`)
5. ✅ Configurer AfricasTalking

#### **Livrables:**
```
✅ Models/TwoFactorToken.cs
✅ Services/TwoFactorAuthService.cs
✅ Services/Repositories/ITwoFactorAuthService.cs
✅ Services/SMSService.cs
✅ Services/Repositories/ISMSService.cs
✅ Migration AjoutTwoFactorToken
✅ Configuration AfricasTalking
✅ Documentation 2FA_IMPLEMENTATION.md
```

#### **Code à créer:**
```csharp
// 1. Modèle
public class TwoFactorToken
{
    public int Id { get; set; }
    public int UtilisateurId { get; set; }
    public string Code { get; set; }
    public string TypeOperation { get; set; }
    public DateTime DateExpiration { get; set; }
    public bool EstUtilise { get; set; }
}

// 2. Service 2FA
public interface ITwoFactorAuthService
{
    Task<string> GenerateCodeAsync(int utilisateurId, string typeOperation);
    Task<bool> VerifyCodeAsync(int utilisateurId, string code, string typeOperation);
}

// 3. Service SMS
public interface ISMSService
{
    Task<bool> SendAsync(string phoneNumber, string message);
    Task<bool> SendOTPAsync(string phoneNumber, string code);
}

// 4. Configuration
builder.Services.AddHttpClient("AfricasTalkingAPI");
builder.Services.AddScoped<ITwoFactorAuthService, TwoFactorAuthService>();
builder.Services.AddScoped<ISMSService, SMSService>();
```

**⏱️ Temps estimé:** 6-8 heures

---

### **JOUR 5 - VENDREDI : Authentification 2FA (Partie 2)** 📱

#### **Tâches:**
1. ✅ Créer endpoints 2FA dans `PaiementController`
2. ✅ Modifier le flux de paiement pour intégrer 2FA
3. ✅ Créer templates email pour OTP
4. ✅ Tester le flux complet
5. ✅ Documentation utilisateur

#### **Livrables:**
```
✅ POST /api/Paiement/initier (avec génération code 2FA)
✅ POST /api/Paiement/confirmer (avec vérification code 2FA)
✅ Template email OTP
✅ Tests HTTP complets
✅ Documentation utilisateur
✅ Guide frontend pour 2FA
```

#### **Endpoints à créer:**
```csharp
// 1. Initier paiement
[HttpPost("initier")]
public async Task<ActionResult<object>> InitierPaiement([FromBody] InitierPaiementRequest request)
{
    // Créer paiement "En attente"
    // Générer code 2FA
    // Envoyer SMS + Email
    // Retourner idPaiement + expiration
}

// 2. Confirmer paiement
[HttpPost("confirmer")]
public async Task<ActionResult<object>> ConfirmerPaiement([FromBody] ConfirmerPaiementRequest request)
{
    // Vérifier code 2FA
    // Appeler API Mobile Money
    // Confirmer paiement
    // Envoyer confirmation
}
```

#### **Tests:**
```http
### Test flux 2FA complet
POST /api/Paiement/initier
POST /api/Paiement/confirmer
```

**⏱️ Temps estimé:** 6-8 heures

---

### **📊 Bilan Semaine 1:**
```
✅ Cryptage données sensibles
✅ Audit Trail complet
✅ Secrets Management
✅ Authentification 2FA (SMS + Email)

TESTS:
✅ Tests unitaires (Cryptage, Audit, 2FA)
✅ Tests d'intégration (flux 2FA)

DOCUMENTATION:
✅ 4 documents techniques créés
```

---

## 📅 SEMAINE 2 - PROTECTION WEBHOOKS & IDEMPOTENCE

### **🎯 Objectif:** Sécuriser les webhooks et garantir l'idempotence

---

### **JOUR 6 - LUNDI : Webhook Validation Service** ✅

#### **Tâches:**
1. ✅ Créer le service `WebhookValidationService`
2. ✅ Implémenter validation signature HMAC-SHA256
3. ✅ Implémenter IP Whitelisting
4. ✅ Configurer les IPs des opérateurs
5. ✅ Créer tests unitaires

#### **Livrables:**
```
✅ Services/WebhookValidationService.cs
✅ Services/Repositories/IWebhookValidationService.cs
✅ Configuration appsettings.json (IPs opérateurs)
✅ Tests unitaires
✅ Documentation WEBHOOK_VALIDATION.md
```

#### **Code:**
```csharp
public interface IWebhookValidationService
{
    bool ValidateSignature(string payload, string signature, string secret);
    bool ValidateIPWhitelist(string ipAddress, string provider);
}
```

**⏱️ Temps estimé:** 6 heures

---

### **JOUR 7 - MARDI : Webhook Security Middleware** 🛡️

#### **Tâches:**
1. ✅ Créer `WebhookSecurityMiddleware`
2. ✅ Implémenter validation timestamp
3. ✅ Intégrer validation signature et IP
4. ✅ Gérer les erreurs de sécurité
5. ✅ Créer tests

#### **Livrables:**
```
✅ Middleware/WebhookSecurityMiddleware.cs
✅ Configuration middleware dans Program.cs
✅ Gestion des erreurs webhooks
✅ Tests d'intégration
✅ Documentation WEBHOOK_SECURITY.md
```

#### **Code:**
```csharp
public class WebhookSecurityMiddleware
{
    public async Task InvokeAsync(HttpContext context, ...)
    {
        // 1. Vérifier timestamp (< 5 min)
        // 2. Vérifier signature HMAC
        // 3. Vérifier IP whitelist
        // 4. Continuer ou rejeter
    }
}

// Dans Program.cs
app.UseMiddleware<WebhookSecurityMiddleware>();
```

**⏱️ Temps estimé:** 6 heures

---

### **JOUR 8 - MERCREDI : Replay Attack Protection** 🔄

#### **Tâches:**
1. ✅ Créer le modèle `WebhookProcessedId`
2. ✅ Créer le service `WebhookReplayProtectionService`
3. ✅ Créer la migration
4. ✅ Intégrer dans le middleware webhooks
5. ✅ Créer job de nettoyage (vieux webhooks)

#### **Livrables:**
```
✅ Models/WebhookProcessedId.cs
✅ Services/WebhookReplayProtectionService.cs
✅ Services/Repositories/IWebhookReplayProtectionService.cs
✅ Migration AjoutWebhookProcessedIds
✅ Job de nettoyage (Hangfire ou Background Service)
✅ Tests
✅ Documentation REPLAY_PROTECTION.md
```

#### **Code:**
```csharp
public interface IWebhookReplayProtectionService
{
    Task<bool> IsReplayAsync(string webhookId, string provider);
    Task MarkAsProcessedAsync(string webhookId, string provider);
}

// Job de nettoyage (supprimer webhooks > 7 jours)
public class WebhookCleanupService : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await CleanupOldWebhooksAsync();
            await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
        }
    }
}
```

**⏱️ Temps estimé:** 6 heures

---

### **JOUR 9 - JEUDI : Idempotence des Transactions** 🔄

#### **Tâches:**
1. ✅ Ajouter champ `IdempotencyKey` au modèle `Paiement`
2. ✅ Créer index unique sur `IdempotencyKey`
3. ✅ Modifier `PaiementService` pour vérifier idempotence
4. ✅ Créer le service `TransactionService` (transactions atomiques)
5. ✅ Créer migration

#### **Livrables:**
```
✅ Modification Models/Paiement.cs
✅ Services/TransactionService.cs
✅ Migration AjoutIdempotencyKey
✅ Tests unitaires
✅ Documentation IDEMPOTENCE_IMPLEMENTATION.md
```

#### **Code:**
```csharp
// 1. Modèle
public class Paiement
{
    // ...
    [Required]
    [MaxLength(100)]
    public string IdempotencyKey { get; set; }
}

// 2. DbContext
modelBuilder.Entity<Paiement>()
    .HasIndex(p => p.IdempotencyKey)
    .IsUnique();

// 3. Service
public async Task<Paiement> CreateAsync(Paiement paiement)
{
    // Vérifier si IdempotencyKey existe
    var existing = await _context.Paiements
        .FirstOrDefaultAsync(p => p.IdempotencyKey == paiement.IdempotencyKey);
    
    if (existing != null)
        return existing; // Retourner le paiement existant
    
    // Créer nouveau paiement
    await _context.Paiements.AddAsync(paiement);
    await _context.SaveChangesAsync();
    
    return paiement;
}
```

**⏱️ Temps estimé:** 4-6 heures

---

### **JOUR 10 - VENDREDI : HTTPS + HSTS + Headers Sécurité** 🌐

#### **Tâches:**
1. ✅ Configurer HTTPS obligatoire
2. ✅ Configurer HSTS
3. ✅ Ajouter headers de sécurité
4. ✅ Configurer CORS strict
5. ✅ Tester la configuration

#### **Livrables:**
```
✅ Configuration HTTPS dans Program.cs
✅ Configuration HSTS
✅ Headers de sécurité
✅ CORS strict pour production
✅ Tests sécurité headers
✅ Documentation HTTPS_HSTS.md
```

#### **Code:**
```csharp
// Program.cs

// 1. HTTPS obligatoire
builder.Services.AddHttpsRedirection(options =>
{
    options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
    options.HttpsPort = 443;
});

// 2. HSTS
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

// 3. Headers de sécurité
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
    context.Response.Headers.Add("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
    
    await next();
});

// 4. CORS strict
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", builder =>
    {
        builder
            .WithOrigins("https://akademia.cd", "https://www.akademia.cd")
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Authorization", "Content-Type")
            .AllowCredentials();
    });
});
```

**⏱️ Temps estimé:** 4 heures

---

### **📊 Bilan Semaine 2:**
```
✅ Webhook Validation Service
✅ Webhook Security Middleware
✅ Replay Attack Protection
✅ Idempotence des transactions
✅ HTTPS + HSTS + Headers sécurité

TESTS:
✅ Tests webhooks
✅ Tests idempotence
✅ Tests sécurité headers

DOCUMENTATION:
✅ 5 documents techniques créés
```

---

## 📅 SEMAINE 3 - DÉTECTION FRAUDE & RATE LIMITING

### **🎯 Objectif:** Implémenter la détection de fraude et les limites

---

### **JOUR 11 - LUNDI : Fraud Detection Service** 🛡️

#### **Tâches:**
1. ✅ Créer le service `FraudDetectionService`
2. ✅ Implémenter algorithmes de détection
3. ✅ Configurer les limites et seuils
4. ✅ Créer tests avec scénarios de fraude
5. ✅ Documentation

#### **Livrables:**
```
✅ Services/FraudDetectionService.cs
✅ Services/Repositories/IFraudDetectionService.cs
✅ Models/FraudCheckResult.cs
✅ Configuration limites dans appsettings.json
✅ Tests avec scénarios de fraude
✅ Documentation FRAUD_DETECTION.md
```

#### **Code:**
```csharp
public interface IFraudDetectionService
{
    Task<FraudCheckResult> CheckTransactionAsync(Paiement paiement, int utilisateurId);
    Task<bool> IsRateLimitExceededAsync(int utilisateurId, string operationType);
}

public class FraudCheckResult
{
    public bool IsValid { get; set; }
    public int RiskLevel { get; set; } // 0-100
    public List<string> Issues { get; set; }
    public bool RequiresManualReview { get; set; }
}

// Détections:
// - Montant inhabituel (> 5x moyenne)
// - Fréquence suspecte (> 10 en 1h)
// - Limite quotidienne (> 5000 USD)
// - Utilisateur blacklisté
// - Pattern géographique suspect
```

**⏱️ Temps estimé:** 8 heures

---

### **JOUR 12 - MARDI : Intégration Détection Fraude** 🔗

#### **Tâches:**
1. ✅ Intégrer détection fraude dans `PaiementController`
2. ✅ Créer workflow de révision manuelle
3. ✅ Créer dashboard admin pour transactions suspectes
4. ✅ Implémenter blocage automatique si risque > 70%
5. ✅ Tests

#### **Livrables:**
```
✅ Modification PaiementController.cs
✅ Endpoints révision manuelle
✅ Dashboard transactions suspectes
✅ Workflow d'approbation
✅ Tests scénarios fraude
✅ Documentation WORKFLOW_REVISION.md
```

#### **Code:**
```csharp
[HttpPost]
public async Task<ActionResult<Paiement>> CreatePaiement(Paiement paiement)
{
    var userId = GetCurrentUserId();
    
    // Détection fraude
    var fraudCheck = await _fraudDetection.CheckTransactionAsync(paiement, userId);
    
    if (!fraudCheck.IsValid)
    {
        _logger.LogWarning($"🚨 Transaction bloquée - Risque: {fraudCheck.RiskLevel}%");
        
        // Envoyer alerte
        await _securityAlert.SendSuspiciousActivityAlertAsync(userId, 
            string.Join(", ", fraudCheck.Issues), 
            paiement.Montant);
        
        return BadRequest(new
        {
            message = "Transaction bloquée pour suspicion de fraude",
            riskLevel = fraudCheck.RiskLevel,
            issues = fraudCheck.Issues
        });
    }

    if (fraudCheck.RequiresManualReview)
    {
        paiement.StatutPaiement = "En révision";
        _logger.LogWarning($"⚠️ Transaction en révision - Risque: {fraudCheck.RiskLevel}%");
    }

    // Continuer...
}

// Endpoint pour révision
[HttpPost("approuver/{id}")]
[Authorize(Roles = "Admin,Super-Admin")]
public async Task<ActionResult> ApprouverTransaction(int id)
{
    var paiement = await _paiementRepository.GetByIdAsync(id);
    
    if (paiement.StatutPaiement != "En révision")
        return BadRequest("Transaction non en révision");
    
    paiement.StatutPaiement = "Confirmé";
    await _paiementRepository.UpdateAsync(paiement);
    
    // Audit
    await _auditService.LogActionAsync("APPROVE", "Paiement", id, null, paiement, GetCurrentUserId(), GetIP());
    
    return Ok(new { message = "Transaction approuvée" });
}
```

**⏱️ Temps estimé:** 6-8 heures

---

### **JOUR 13 - MERCREDI : Rate Limiting Global** 🚦

#### **Tâches:**
1. ✅ Installer package `AspNetCoreRateLimit`
2. ✅ Configurer rate limiting global
3. ✅ Configurer limites spécifiques paiements
4. ✅ Créer rate limiting par utilisateur
5. ✅ Tests

#### **Livrables:**
```
✅ Package AspNetCoreRateLimit installé
✅ Configuration IpRateLimitOptions
✅ Configuration ClientRateLimitOptions
✅ Limites spécifiques par endpoint
✅ Tests rate limiting
✅ Documentation RATE_LIMITING.md
```

#### **Code:**
```bash
# Installer
dotnet add package AspNetCoreRateLimit
```

```csharp
// Program.cs
builder.Services.AddMemoryCache();

builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.GeneralRules = new List<RateLimitRule>
    {
        new RateLimitRule
        {
            Endpoint = "*",
            Period = "1m",
            Limit = 100
        },
        new RateLimitRule
        {
            Endpoint = "POST:/api/Paiement",
            Period = "1h",
            Limit = 10 // 10 paiements par heure par IP
        },
        new RateLimitRule
        {
            Endpoint = "POST:/api/Paiement/bulk",
            Period = "1h",
            Limit = 3
        },
        new RateLimitRule
        {
            Endpoint = "POST:/api/Utilisateur/authentifier",
            Period = "15m",
            Limit = 5
        }
    };
});

builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();

app.UseIpRateLimiting();
```

**⏱️ Temps estimé:** 4-6 heures

---

### **JOUR 14 - JEUDI : Security Alert Service** 🚨

#### **Tâches:**
1. ✅ Créer le service `SecurityAlertService`
2. ✅ Implémenter alertes par email
3. ✅ Implémenter alertes par SMS
4. ✅ Créer templates d'alertes
5. ✅ Tester les alertes

#### **Livrables:**
```
✅ Services/SecurityAlertService.cs
✅ Services/Repositories/ISecurityAlertService.cs
✅ Templates email alertes
✅ Templates SMS alertes
✅ Tests alertes
✅ Documentation SECURITY_ALERTS.md
```

#### **Code:**
```csharp
public interface ISecurityAlertService
{
    Task SendSuspiciousActivityAlertAsync(int utilisateurId, string reason, double? montant);
    Task SendTransactionConfirmationAsync(Paiement paiement, Utilisateur utilisateur);
    Task SendLargeTransactionAlertAsync(int utilisateurId, double montant);
}

// Exemples d'alertes:
// - Montant inhabituel
// - Connexion depuis nouvelle IP
// - Changement mot de passe
// - Paiement > 1000 USD
// - Tentatives de login multiples
```

**⏱️ Temps estimé:** 6 heures

---

### **JOUR 15 - VENDREDI : Logging Sécurisé** 📋

#### **Tâches:**
1. ✅ Créer `SecureLogger` utility
2. ✅ Modifier tous les logs pour masquer données sensibles
3. ✅ Configurer Serilog avec filtres
4. ✅ Créer logs séparés pour transactions
5. ✅ Tests

#### **Livrables:**
```
✅ Utilities/SecureLogger.cs
✅ Configuration Serilog sécurisée
✅ Logs transactions séparés
✅ Révision de tous les logs existants
✅ Tests logging
✅ Documentation SECURE_LOGGING.md
```

#### **Code:**
```csharp
public static class SecureLogger
{
    public static void LogPaiement(ILogger logger, Paiement paiement, string action)
    {
        // ✅ Masquer données sensibles
        logger.LogInformation(
            "💰 {Action} Paiement ID: {Id}, Montant: {Montant} {Devise}, " +
            "Ref: {RefMasked}",
            action,
            paiement.IdPaiement,
            paiement.Montant,
            paiement.Devise,
            MaskReference(paiement.ReferenceTransaction) // abc***xyz
        );
    }

    private static string MaskReference(string reference)
    {
        if (string.IsNullOrEmpty(reference) || reference.Length < 8)
            return "***";
        return $"{reference[..4]}***{reference[^4..]}";
    }
}

// Configuration Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        path: "logs/transactions-.log",
        rollingInterval: RollingInterval.Day,
        restrictedToMinimumLevel: LogEventLevel.Information,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}"
    )
    .CreateLogger();
```

**⏱️ Temps estimé:** 4 heures

---

### **📊 Bilan Semaine 3:**
```
✅ Webhook Validation Service
✅ Webhook Security Middleware
✅ Replay Attack Protection
✅ Idempotence des transactions
✅ Fraud Detection Service
✅ Security Alert Service
✅ Logging sécurisé

TESTS:
✅ Tests fraude
✅ Tests webhooks
✅ Tests idempotence

DOCUMENTATION:
✅ 6 documents techniques créés
```

---

## 📅 SEMAINE 4 - INTÉGRATIONS & FINALISATION

### **🎯 Objectif:** Intégrer les services tiers et finaliser

---

### **JOUR 16 - LUNDI : Intégration Flutterwave** 💳

#### **Tâches:**
1. ✅ Créer compte Flutterwave
2. ✅ Créer le service `FlutterwaveService`
3. ✅ Implémenter tokenisation
4. ✅ Implémenter paiements Mobile Money
5. ✅ Tests en mode sandbox

#### **Livrables:**
```
✅ Services/FlutterwaveService.cs
✅ Services/Repositories/IFlutterwaveService.cs
✅ Configuration Flutterwave
✅ Tests en sandbox
✅ Documentation FLUTTERWAVE_INTEGRATION.md
```

#### **Code:**
```bash
# Installer SDK
dotnet add package Flutterwave.Net
```

```csharp
public interface IFlutterwaveService
{
    Task<ChargeResponse> ChargeMobileMoneyAsync(double montant, string telephone, string provider);
    Task<VerifyResponse> VerifyTransactionAsync(string transactionId);
    Task<string> TokenizeCardAsync(string cardNumber, string cvv, string expiry);
}

public class FlutterwaveService : IFlutterwaveService
{
    private readonly FlutterwaveApi _api;
    private readonly IConfiguration _configuration;

    public FlutterwaveService(IConfiguration configuration)
    {
        var secretKey = configuration["Flutterwave:SecretKey"];
        _api = new FlutterwaveApi(secretKey);
    }

    public async Task<ChargeResponse> ChargeMobileMoneyAsync(
        double montant, 
        string telephone, 
        string provider)
    {
        var request = new MobileMoneyChargeRequest
        {
            Amount = montant,
            Currency = "USD",
            PhoneNumber = telephone,
            Network = provider, // "vodacom", "airtel", "orange"
            Email = "student@akademia.cd",
            TxRef = GenerateUniqueReference()
        };

        var response = await _api.MobileMoney.ChargeAsync(request);
        return response;
    }
}
```

**⏱️ Temps estimé:** 8 heures

---

### **JOUR 17 - MARDI : Intégration AfricasTalking (SMS)** 📱

#### **Tâches:**
1. ✅ Créer compte AfricasTalking
2. ✅ Finaliser le service `SMSService`
3. ✅ Implémenter envoi OTP
4. ✅ Implémenter confirmations transactions
5. ✅ Tests en sandbox

#### **Livrables:**
```
✅ Finalisation SMSService.cs
✅ Configuration AfricasTalking
✅ Templates SMS (OTP, confirmations)
✅ Tests en sandbox
✅ Documentation SMS_INTEGRATION.md
```

#### **Code:**
```bash
# Installer SDK
dotnet add package AfricasTalkingCS
```

```csharp
public class SMSService : ISMSService
{
    private readonly Gateway _gateway;

    public SMSService(IConfiguration configuration)
    {
        var username = configuration["SMS:Username"];
        var apiKey = configuration["SMS:ApiKey"];
        
        _gateway = new Gateway(username, apiKey);
    }

    public async Task<bool> SendOTPAsync(string phoneNumber, string code)
    {
        var message = $"Votre code Akademia: {code}\n" +
                      $"Valide 5 minutes.\n" +
                      $"Ne partagez jamais ce code.";

        var response = await _gateway.SendMessageAsync(phoneNumber, message);
        return response.Status == "Success";
    }

    public async Task<bool> SendTransactionConfirmationAsync(
        string phoneNumber, 
        double montant, 
        string devise, 
        string reference)
    {
        var message = $"Akademia: Paiement confirmé\n" +
                      $"Montant: {montant} {devise}\n" +
                      $"Ref: {reference}";

        var response = await _gateway.SendMessageAsync(phoneNumber, message);
        return response.Status == "Success";
    }
}
```

**⏱️ Temps estimé:** 6 heures

---

### **JOUR 18 - MERCREDI : Circuit Breaker & Resilience** ⚡

#### **Tâches:**
1. ✅ Installer Polly
2. ✅ Configurer Circuit Breaker pour APIs externes
3. ✅ Configurer Retry avec backoff exponentiel
4. ✅ Configurer Timeout
5. ✅ Tests de résilience

#### **Livrables:**
```
✅ Package Polly installé
✅ Configuration HttpClient avec Polly
✅ Circuit Breaker pour Flutterwave
✅ Circuit Breaker pour SMS
✅ Tests de résilience
✅ Documentation RESILIENCE.md
```

#### **Code:**
```bash
# Installer
dotnet add package Polly
dotnet add package Microsoft.Extensions.Http.Polly
```

```csharp
// Program.cs
builder.Services.AddHttpClient("FlutterwaveAPI", client =>
{
    client.BaseAddress = new Uri("https://api.flutterwave.com/v3/");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddTransientHttpErrorPolicy(policy =>
    policy.WaitAndRetryAsync(
        3, 
        retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
        onRetry: (outcome, timespan, retryCount, context) =>
        {
            _logger.LogWarning($"⚠️ Retry {retryCount} pour Flutterwave API");
        }
    ))
.AddTransientHttpErrorPolicy(policy =>
    policy.CircuitBreakerAsync(
        handledEventsAllowedBeforeBreaking: 5,
        durationOfBreak: TimeSpan.FromMinutes(1),
        onBreak: (outcome, timespan) =>
        {
            _logger.LogError($"🚨 Circuit Breaker OUVERT pour Flutterwave API");
        },
        onReset: () =>
        {
            _logger.LogInformation($"✅ Circuit Breaker FERMÉ pour Flutterwave API");
        }
    ));
```

**⏱️ Temps estimé:** 4-6 heures

---

### **JOUR 19 - JEUDI : Transaction Service (Atomicité)** ⚛️

#### **Tâches:**
1. ✅ Créer le service `TransactionService`
2. ✅ Implémenter transactions atomiques
3. ✅ Gérer rollback en cas d'échec
4. ✅ Intégrer dans le flux de paiement
5. ✅ Tests

#### **Livrables:**
```
✅ Services/TransactionService.cs
✅ Services/Repositories/ITransactionService.cs
✅ Intégration PaiementController
✅ Tests transactions atomiques
✅ Documentation TRANSACTIONS_ATOMIQUES.md
```

#### **Code:**
```csharp
public interface ITransactionService
{
    Task<TransactionResult> ExecutePaymentTransactionAsync(
        int etudiantId, 
        int fraisId, 
        double montant,
        string modePaiement,
        string idempotencyKey);
}

public class TransactionService : ITransactionService
{
    public async Task<TransactionResult> ExecutePaymentTransactionAsync(...)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable
        );
        
        try
        {
            // 1. Vérifier idempotence
            // 2. Vérifier frais
            // 3. Vérifier si déjà payé
            // 4. Créer paiement
            // 5. Appeler API Mobile Money
            // 6. Commit si succès
            
            await transaction.CommitAsync();
            return new TransactionResult { Success = true };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new TransactionResult { Success = false, Error = ex.Message };
        }
    }
}
```

**⏱️ Temps estimé:** 6-8 heures

---

### **JOUR 20 - VENDREDI : Validation & Tests Finaux** ✅

#### **Tâches:**
1. ✅ Révision complète du code
2. ✅ Tests d'intégration complets
3. ✅ Tests de sécurité
4. ✅ Documentation finale
5. ✅ Checklist de déploiement

#### **Livrables:**
```
✅ Tests d'intégration complets
✅ Tests de sécurité
✅ Checklist déploiement
✅ Documentation mise à jour
✅ Guide de migration
✅ CHANGELOG.md
```

#### **Tests à réaliser:**
```bash
# 1. Tests unitaires
dotnet test

# 2. Tests d'intégration
# - Flux 2FA complet
# - Webhooks avec signatures
# - Détection fraude
# - Idempotence
# - Rate limiting

# 3. Tests de sécurité
# - Replay attack (doit échouer)
# - Webhook sans signature (doit échouer)
# - Paiement sans 2FA (doit échouer)
# - Transaction suspecte (doit bloquer)
# - Rate limit dépassé (doit bloquer)
```

**⏱️ Temps estimé:** 8 heures

---

### **📊 Bilan Semaine 4:**
```
✅ Intégration Flutterwave
✅ Intégration AfricasTalking (SMS)
✅ Circuit Breaker & Resilience
✅ Transaction Service (atomicité)
✅ Validation & Tests finaux

TESTS:
✅ Tests intégration complets
✅ Tests sécurité
✅ Tests de charge

DOCUMENTATION:
✅ 5 documents techniques créés
✅ Guide de déploiement
✅ CHANGELOG
```

---

## 📅 SEMAINE 5 - TESTS & DÉPLOIEMENT

### **🎯 Objectif:** Tests complets et déploiement sécurisé

---

### **JOUR 21 - LUNDI : Tests de Pénétration** 🔍

#### **Tâches:**
1. ✅ Tests d'injection SQL
2. ✅ Tests XSS
3. ✅ Tests CSRF
4. ✅ Tests Brute Force
5. ✅ Tests Replay Attack

#### **Outils:**
- OWASP ZAP
- Burp Suite
- Postman Security Tests

**⏱️ Temps estimé:** 8 heures

---

### **JOUR 22 - MARDI : Tests de Charge** ⚡

#### **Tâches:**
1. ✅ Tests de charge (1000+ utilisateurs simultanés)
2. ✅ Tests de stress
3. ✅ Tests de spike
4. ✅ Analyser les résultats
5. ✅ Optimiser si nécessaire

#### **Outils:**
- Apache JMeter
- k6
- Artillery

**⏱️ Temps estimé:** 8 heures

---

### **JOUR 23 - MERCREDI : Documentation Finale** 📚

#### **Tâches:**
1. ✅ Créer guide de déploiement
2. ✅ Créer guide d'utilisation 2FA
3. ✅ Créer guide webhooks pour opérateurs
4. ✅ Mettre à jour API documentation
5. ✅ Créer guide de sécurité

**⏱️ Temps estimé:** 6 heures

---

### **JOUR 24-25 - JEUDI-VENDREDI : Déploiement Progressif** 🚀

#### **Tâches:**
1. ✅ Backup complet base de données
2. ✅ Déploiement en environnement staging
3. ✅ Tests en staging
4. ✅ Formation équipe
5. ✅ Déploiement en production

#### **Étapes de déploiement:**
```bash
# 1. Backup
mysqldump -u user -p akademia > backup_pre_security_$(date +%Y%m%d).sql

# 2. Déploiement staging
git checkout -b release/security-banking
dotnet publish -c Release
# Déployer sur staging

# 3. Tests staging
# Exécuter tous les tests

# 4. Déploiement production (si tests OK)
# Déploiement progressif (10% → 50% → 100%)
```

**⏱️ Temps estimé:** 2 jours

---

## 📋 CHECKLIST COMPLÈTE D'EXÉCUTION

### **SEMAINE 1: Fondations** ✅

```
□ Jour 1: Cryptage données sensibles
  □ Créer EncryptionService
  □ Tests unitaires
  □ Documentation
  
□ Jour 2: Audit Trail
  □ Créer AuditLog model
  □ Créer AuditService
  □ Migration
  □ Tests
  
□ Jour 3: Secrets Management
  □ User Secrets (dev)
  □ Azure Key Vault (prod)
  □ Migrer secrets
  □ Tests
  
□ Jour 4: 2FA (Partie 1)
  □ Créer TwoFactorToken model
  □ Créer TwoFactorAuthService
  □ Créer SMSService
  □ Tests
  
□ Jour 5: 2FA (Partie 2)
  □ Endpoints initier/confirmer
  □ Intégration flux paiement
  □ Tests complets
```

### **SEMAINE 2: Webhooks** ✅

```
□ Jour 6: Webhook Validation
  □ Créer WebhookValidationService
  □ Signature HMAC
  □ IP Whitelisting
  □ Tests
  
□ Jour 7: Webhook Middleware
  □ Créer WebhookSecurityMiddleware
  □ Validation timestamp
  □ Intégration
  □ Tests
  
□ Jour 8: Replay Protection
  □ Créer WebhookProcessedId model
  □ Créer WebhookReplayProtectionService
  □ Job nettoyage
  □ Tests
  
□ Jour 9: Idempotence
  □ Ajouter IdempotencyKey
  □ Créer TransactionService
  □ Migration
  □ Tests
  
□ Jour 10: HTTPS + HSTS
  □ Configurer HTTPS
  □ Configurer HSTS
  □ Headers sécurité
  □ CORS strict
```

### **SEMAINE 3: Fraude & Alertes** ✅

```
□ Jour 11: Fraud Detection
  □ Créer FraudDetectionService
  □ Algorithmes détection
  □ Configuration limites
  □ Tests
  
□ Jour 12: Intégration Fraude
  □ Intégrer dans PaiementController
  □ Workflow révision
  □ Dashboard admin
  □ Tests
  
□ Jour 13: Rate Limiting
  □ Installer AspNetCoreRateLimit
  □ Configurer limites
  □ Tests
  
□ Jour 14: Security Alerts
  □ Créer SecurityAlertService
  □ Alertes email + SMS
  □ Templates
  □ Tests
  
□ Jour 15: Logging Sécurisé
  □ Créer SecureLogger
  □ Réviser tous les logs
  □ Configuration Serilog
  □ Tests
```

### **SEMAINE 4: Intégrations** ✅

```
□ Jour 16: Flutterwave
  □ Créer FlutterwaveService
  □ Mobile Money
  □ Tokenisation
  □ Tests sandbox
  
□ Jour 17: AfricasTalking
  □ Finaliser SMSService
  □ OTP
  □ Confirmations
  □ Tests sandbox
  
□ Jour 18: Circuit Breaker
  □ Installer Polly
  □ Configurer retry + circuit breaker
  □ Tests résilience
  
□ Jour 19: Transaction Service
  □ Créer TransactionService
  □ Transactions atomiques
  □ Tests
  
□ Jour 20: Validation finale
  □ Révision code
  □ Tests complets
  □ Documentation
```

### **SEMAINE 5: Tests & Déploiement** ✅

```
□ Jour 21: Tests de pénétration
  □ OWASP ZAP
  □ Tests injection SQL
  □ Tests XSS, CSRF
  
□ Jour 22: Tests de charge
  □ JMeter
  □ 1000+ users simultanés
  □ Analyse résultats
  
□ Jour 23: Documentation
  □ Guide déploiement
  □ Guide utilisation
  □ Guide sécurité
  
□ Jour 24-25: Déploiement
  □ Backup
  □ Staging
  □ Tests staging
  □ Production
```

---

## 🛠️ OUTILS ET PACKAGES REQUIS

### **Packages NuGet à Installer:**

```bash
# Sécurité
dotnet add package AspNetCoreRateLimit                    # Rate limiting
dotnet add package Polly                                   # Circuit breaker
dotnet add package Microsoft.Extensions.Http.Polly         # Polly HTTP

# Intégrations
dotnet add package Flutterwave.Net                         # Payment gateway
dotnet add package AfricasTalkingCS                        # SMS

# Azure (Production)
dotnet add package Azure.Security.KeyVault.Secrets         # Key Vault
dotnet add package Azure.Identity                          # Azure Identity

# Tests
dotnet add package xUnit                                   # Tests unitaires
dotnet add package Moq                                     # Mocking
dotnet add package FluentAssertions                        # Assertions
dotnet add package Microsoft.AspNetCore.Mvc.Testing        # Tests intégration

# Monitoring (optionnel)
dotnet add package Serilog.Sinks.ApplicationInsights       # Azure monitoring
```

---

## 💰 COÛTS ESTIMÉS

### **Services Tiers:**

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║              💰 COÛTS MENSUELS ESTIMÉS 💰                  ║
║                                                            ║
║   Flutterwave:                                             ║
║   - Frais transaction: 2.5% par transaction                ║
║   - Exemple: 100 paiements × 500 USD = 50,000 USD          ║
║   - Coût: 1,250 USD/mois                                   ║
║                                                            ║
║   AfricasTalking (SMS):                                    ║
║   - ~$0.01 par SMS                                         ║
║   - Exemple: 1000 SMS/mois (2FA + confirmations)           ║
║   - Coût: 10 USD/mois                                      ║
║                                                            ║
║   Azure Key Vault:                                         ║
║   - $0.03/10,000 opérations                                ║
║   - Coût: ~5 USD/mois                                      ║
║                                                            ║
║   Azure Application Insights (optionnel):                  ║
║   - Premier GB gratuit                                     ║
║   - Coût: ~20 USD/mois                                     ║
║                                                            ║
║   TOTAL ESTIMÉ: ~35 USD/mois + 2.5% transactions           ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## 👥 ÉQUIPE RECOMMANDÉE

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║              👥 ÉQUIPE RECOMMANDÉE 👥                      ║
║                                                            ║
║   Développeur Backend Senior:       1 personne             ║
║   - Implémentation services                                ║
║   - Cryptage & sécurité                                    ║
║   - Intégrations APIs                                      ║
║                                                            ║
║   Développeur Backend Junior:       1 personne             ║
║   - Tests unitaires                                        ║
║   - Documentation                                          ║
║   - Support intégration                                    ║
║                                                            ║
║   QA/Testeur:                       0.5 personne           ║
║   - Tests de pénétration                                   ║
║   - Tests de charge                                        ║
║   - Validation sécurité                                    ║
║                                                            ║
║   DevOps (optionnel):               0.5 personne           ║
║   - Configuration Azure                                    ║
║   - Déploiement                                            ║
║   - Monitoring                                             ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## 📊 PLANNING GANTT

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║                   📅 PLANNING GANTT 📅                     ║
║                                                            ║
║  Semaine │ Lun    │ Mar    │ Mer    │ Jeu    │ Ven        ║
║  ────────┼────────┼────────┼────────┼────────┼────────    ║
║     1    │ Crypt  │ Audit  │ Secret │ 2FA-1  │ 2FA-2      ║
║     2    │ Webhk1 │ Webhk2 │ Replay │ Idemp  │ HTTPS      ║
║     3    │ Fraud1 │ Fraud2 │ RateL  │ Alert  │ Logs       ║
║     4    │ Flutter│ SMS    │ Polly  │ Trans  │ Valid      ║
║     5    │ PenTest│ Load   │ Docs   │ Deploy │ Deploy     ║
║                                                            ║
║  Légende:                                                  ║
║  Crypt  = Cryptage                                         ║
║  Webhk  = Webhooks                                         ║
║  Idemp  = Idempotence                                      ║
║  RateL  = Rate Limiting                                    ║
║  Flutter= Flutterwave                                      ║
║  Trans  = Transactions                                     ║
║  Valid  = Validation                                       ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## 🎯 JALONS (MILESTONES)

### **Milestone 1: Semaine 1 Terminée**
```
✅ Cryptage opérationnel
✅ Audit Trail en place
✅ Secrets sécurisés
✅ 2FA fonctionnel
📊 Tests: 80% couverture fondations
```

### **Milestone 2: Semaine 2 Terminée**
```
✅ Webhooks sécurisés
✅ Replay protection active
✅ Idempotence garantie
✅ HTTPS + HSTS obligatoire
📊 Tests: 85% couverture webhooks
```

### **Milestone 3: Semaine 3 Terminée**
```
✅ Détection fraude active
✅ Rate limiting global
✅ Alertes sécurité opérationnelles
✅ Logging sécurisé
📊 Tests: 90% couverture fraude
```

### **Milestone 4: Semaine 4 Terminée**
```
✅ Flutterwave intégré
✅ SMS opérationnel
✅ Circuit breaker actif
✅ Transactions atomiques
📊 Tests: 95% couverture complète
```

### **Milestone 5: Semaine 5 Terminée**
```
✅ Tests pénétration passés
✅ Tests charge OK
✅ Documentation complète
✅ Déployé en production
📊 Sécurité niveau bancaire atteinte
```

---

## 📝 ORDRE D'EXÉCUTION DÉTAILLÉ

### **Phase 1: Préparation (Jour -1)**

```bash
# 1. Créer branche de développement
git checkout -b feature/security-banking
git push -u origin feature/security-banking

# 2. Backup base de données
mysqldump -u user -p akademia > backup_pre_security_$(date +%Y%m%d).sql

# 3. Créer projet de tests
dotnet new xunit -n AkademiaAPI.Tests
dotnet sln add AkademiaAPI.Tests/AkademiaAPI.Tests.csproj
dotnet add AkademiaAPI.Tests reference AkademiaAPI

# 4. Installer packages de base
cd AkademiaAPI
dotnet add package AspNetCoreRateLimit
dotnet add package Polly
dotnet add package Microsoft.Extensions.Http.Polly

# 5. Créer structure de dossiers
mkdir Services/Security
mkdir Middleware
mkdir Utilities
```

---

### **Phase 2: Développement (Semaines 1-4)**

**Suivre le planning jour par jour ci-dessus**

Chaque jour:
1. ✅ **Matin:** Implémentation (4h)
2. ✅ **Après-midi:** Tests + Documentation (4h)
3. ✅ **Fin de journée:** Commit + Push
4. ✅ **Code review:** Pair programming

---

### **Phase 3: Tests (Semaine 5)**

```
Jour 21: Tests pénétration
├── OWASP ZAP scan
├── Burp Suite tests
├── Tests manuels injection
└── Rapport vulnérabilités

Jour 22: Tests charge
├── 100 users simultanés
├── 1000 users simultanés
├── 5000 users simultanés
└── Analyse performances

Jour 23: Documentation
├── Guide déploiement
├── Guide utilisateur 2FA
├── Guide webhooks
└── Guide sécurité

Jours 24-25: Déploiement
├── Staging (24)
├── Tests staging (24)
├── Production 10% (25 matin)
├── Production 100% (25 après-midi)
```

---

### **Phase 4: Post-Déploiement (Semaine 6)**

```
Jour 26-27: Monitoring
├── Surveiller métriques
├── Vérifier logs
├── Analyser alertes
└── Ajustements

Jour 28-30: Optimisation
├── Analyser performances
├── Optimiser si nécessaire
├── Formation équipe
└── Retour utilisateurs
```

---

## 📊 MÉTRIQUES DE SUCCÈS

### **Critères d'Acceptance:**

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║           ✅ CRITÈRES D'ACCEPTANCE ✅                       ║
║                                                            ║
║  SÉCURITÉ:                                                 ║
║  □ 100% transactions cryptées                              ║
║  □ 100% transactions avec audit trail                      ║
║  □ 100% paiements avec 2FA                                 ║
║  □ 0 secrets dans appsettings.json                         ║
║  □ 100% webhooks validés (signature + IP)                  ║
║                                                            ║
║  PERFORMANCE:                                              ║
║  □ Temps réponse < 500ms (95e percentile)                  ║
║  □ Rate limiting opérationnel                              ║
║  □ Circuit breaker testé                                   ║
║                                                            ║
║  QUALITÉ:                                                  ║
║  □ Couverture tests > 80%                                  ║
║  □ 0 vulnérabilités critiques                              ║
║  □ Documentation complète                                  ║
║                                                            ║
║  CONFORMITÉ:                                               ║
║  □ PCI-DSS compliance (via Flutterwave)                    ║
║  □ GDPR compliance                                         ║
║  □ Tests pénétration passés                                ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## 🚨 RISQUES ET MITIGATION

### **Risques Identifiés:**

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║              🚨 RISQUES ET MITIGATION 🚨                   ║
║                                                            ║
║  RISQUE                      │ PROBABILITÉ │ MITIGATION    ║
║  ────────────────────────────┼─────────────┼────────────   ║
║  Délais dépassés             │   Moyenne   │ Buffer +20%   ║
║  Bugs en production          │   Faible    │ Tests ++      ║
║  Secrets exposés             │   Faible    │ Key Vault     ║
║  Performance dégradée        │   Faible    │ Tests charge  ║
║  Intégration Flutterwave     │   Moyenne   │ Sandbox first ║
║  Coûts SMS élevés            │   Moyenne   │ Monitoring    ║
║  Résistance utilisateurs 2FA │   Moyenne   │ UX + Docs     ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

### **Plans de Mitigation:**

1. **Délais dépassés:**
   - Buffer de 20% sur chaque tâche
   - Daily standup meetings
   - Ajustement priorités si nécessaire

2. **Bugs en production:**
   - Tests exhaustifs en staging
   - Déploiement progressif (10% → 100%)
   - Rollback plan prêt

3. **Performance dégradée:**
   - Tests de charge avant déploiement
   - Monitoring en temps réel
   - Optimisations si nécessaire

4. **Intégration Flutterwave:**
   - Utiliser sandbox d'abord
   - Documentation complète
   - Support Flutterwave disponible

---

## 📚 DOCUMENTATION À CRÉER

### **Documents Techniques:**

```
1. CRYPTAGE_IMPLEMENTATION.md
   - Guide cryptage AES-256
   - Gestion des clés
   - Exemples code

2. AUDIT_TRAIL_IMPLEMENTATION.md
   - Structure AuditLog
   - Consultation des audits
   - Rétention des données

3. 2FA_IMPLEMENTATION.md
   - Flux 2FA complet
   - Intégration SMS
   - Guide frontend

4. WEBHOOK_SECURITY.md
   - Validation signatures
   - IP Whitelisting
   - Configuration opérateurs

5. FRAUD_DETECTION.md
   - Algorithmes détection
   - Seuils et limites
   - Workflow révision

6. SECRETS_MANAGEMENT.md
   - User Secrets (dev)
   - Azure Key Vault (prod)
   - Bonnes pratiques

7. FLUTTERWAVE_INTEGRATION.md
   - Configuration
   - Mobile Money
   - Webhooks

8. SMS_INTEGRATION.md
   - AfricasTalking
   - Templates
   - Coûts

9. RESILIENCE.md
   - Circuit Breaker
   - Retry policies
   - Timeout

10. SECURITY_DEPLOYMENT_GUIDE.md
    - Checklist déploiement
    - Configuration production
    - Monitoring
```

### **Guides Utilisateurs:**

```
1. GUIDE_2FA_UTILISATEUR.md
   - Comment fonctionne 2FA
   - Recevoir code SMS
   - Confirmer paiement

2. GUIDE_ADMIN_REVISION.md
   - Dashboard transactions suspectes
   - Approuver/Rejeter transactions
   - Gérer blacklist

3. FAQ_SECURITE.md
   - Questions fréquentes
   - Résolution problèmes
   - Support
```

---

## 🧪 STRATÉGIE DE TESTS

### **Tests Unitaires (80% couverture minimum):**

```csharp
// EncryptionServiceTests.cs
public class EncryptionServiceTests
{
    [Fact]
    public void Encrypt_ShouldReturnDifferentString()
    
    [Fact]
    public void Decrypt_ShouldReturnOriginalString()
    
    [Fact]
    public void EncryptDecrypt_ShouldBeReversible()
}

// FraudDetectionServiceTests.cs
public class FraudDetectionServiceTests
{
    [Fact]
    public async Task CheckTransaction_LargAmount_ShouldFlagAsRisky()
    
    [Fact]
    public async Task CheckTransaction_HighFrequency_ShouldFlagAsRisky()
    
    [Fact]
    public async Task CheckTransaction_Normal_ShouldBeValid()
}

// TwoFactorAuthServiceTests.cs
public class TwoFactorAuthServiceTests
{
    [Fact]
    public async Task GenerateCode_ShouldReturn6Digits()
    
    [Fact]
    public async Task VerifyCode_ValidCode_ShouldReturnTrue()
    
    [Fact]
    public async Task VerifyCode_ExpiredCode_ShouldReturnFalse()
}

// WebhookValidationServiceTests.cs
public class WebhookValidationServiceTests
{
    [Fact]
    public void ValidateSignature_ValidSignature_ShouldReturnTrue()
    
    [Fact]
    public void ValidateSignature_InvalidSignature_ShouldReturnFalse()
    
    [Fact]
    public void ValidateIPWhitelist_AllowedIP_ShouldReturnTrue()
}
```

### **Tests d'Intégration:**

```csharp
// PaiementIntegrationTests.cs
public class PaiementIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task CreatePaiement_With2FA_ShouldSucceed()
    {
        // 1. Initier paiement
        var initResponse = await _client.PostAsJsonAsync("/api/Paiement/initier", request);
        var initResult = await initResponse.Content.ReadFromJsonAsync<InitierPaiementResponse>();
        
        // 2. Récupérer code (depuis email de test)
        var code = await GetTestOTPCode(initResult.IdPaiement);
        
        // 3. Confirmer paiement
        var confirmResponse = await _client.PostAsJsonAsync("/api/Paiement/confirmer", new
        {
            idPaiement = initResult.IdPaiement,
            code = code
        });
        
        Assert.True(confirmResponse.IsSuccessStatusCode);
    }
    
    [Fact]
    public async Task CreatePaiement_InvalidCode_ShouldFail()
    
    [Fact]
    public async Task CreatePaiement_ExpiredCode_ShouldFail()
}
```

### **Tests de Sécurité:**

```bash
# Tests de pénétration avec OWASP ZAP
docker run -t owasp/zap2docker-stable zap-baseline.py -t https://api.akademia.cd

# Tests injection SQL
# Tests XSS
# Tests CSRF
# Tests Brute Force
# Tests Replay Attack
```

---

## 🚀 DÉPLOIEMENT PROGRESSIF

### **Stratégie Blue-Green Deployment:**

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║            🚀 DÉPLOIEMENT PROGRESSIF 🚀                    ║
║                                                            ║
║  Phase 1: Staging (24h)                                    ║
║  ═══════════════════════════════════════════════════       ║
║  - Déployer sur environnement staging                      ║
║  - Tests complets équipe                                   ║
║  - Validation fonctionnelle                                ║
║                                                            ║
║  Phase 2: Production 10% (24h)                             ║
║  ═══════════════════════════════════════════════════       ║
║  - Déployer pour 10% des utilisateurs                      ║
║  - Monitoring intensif                                     ║
║  - Correction bugs si nécessaire                           ║
║                                                            ║
║  Phase 3: Production 50% (24h)                             ║
║  ═══════════════════════════════════════════════════       ║
║  - Étendre à 50% des utilisateurs                          ║
║  - Monitoring performances                                 ║
║  - Validation stabilité                                    ║
║                                                            ║
║  Phase 4: Production 100% (24h)                            ║
║  ═══════════════════════════════════════════════════       ║
║  - Déploiement complet                                     ║
║  - Monitoring 24/7 première semaine                        ║
║  - Support renforcé                                        ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

### **Rollback Plan:**

```bash
# Si problème en production, rollback immédiat

# 1. Restaurer version précédente
git revert HEAD
dotnet publish -c Release
# Redéployer

# 2. Restaurer base de données (si nécessaire)
mysql -u user -p akademia < backup_pre_security_20251013.sql

# 3. Communication
# - Informer équipe
# - Informer utilisateurs si nécessaire
# - Analyser cause

# 4. Correction
# - Identifier problème
# - Corriger en staging
# - Re-tester
# - Re-déployer
```

---

## 📊 DASHBOARD DE SUIVI

### **Métriques à Suivre:**

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║              📊 MÉTRIQUES DE SUIVI 📊                      ║
║                                                            ║
║  DÉVELOPPEMENT:                                            ║
║  - Tâches complétées / Tâches totales                      ║
║  - Couverture tests (target: > 80%)                        ║
║  - Bugs ouverts / Bugs fermés                              ║
║  - Code review status                                      ║
║                                                            ║
║  SÉCURITÉ:                                                 ║
║  - Vulnérabilités critiques: 0                             ║
║  - Vulnérabilités hautes: 0                                ║
║  - Secrets exposés: 0                                      ║
║  - Tests pénétration passés: 100%                          ║
║                                                            ║
║  PERFORMANCE:                                              ║
║  - Temps réponse moyen: < 300ms                            ║
║  - Temps réponse p95: < 500ms                              ║
║  - Transactions/seconde: > 100                             ║
║  - Taux d'erreur: < 0.1%                                   ║
║                                                            ║
║  PRODUCTION:                                               ║
║  - Uptime: > 99.9%                                         ║
║  - Transactions bloquées (fraude): tracking                ║
║  - Alertes sécurité: tracking                              ║
║  - SMS OTP envoyés: tracking                               ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## ✅ CHECKLIST FINALE AVANT PRODUCTION

```
SÉCURITÉ:
□ Cryptage AES-256 actif
□ Audit Trail opérationnel
□ 2FA obligatoire pour paiements
□ Secrets dans Key Vault
□ Webhooks validés (signature + IP)
□ Replay protection active
□ Idempotence garantie
□ Détection fraude active
□ Rate limiting configuré
□ HTTPS + HSTS obligatoire
□ Headers sécurité configurés
□ CORS strict production
□ Logging sécurisé (pas de secrets)

INTÉGRATIONS:
□ Flutterwave configuré
□ AfricasTalking configuré
□ Circuit breaker actif
□ Transactions atomiques

TESTS:
□ Tests unitaires > 80%
□ Tests intégration passés
□ Tests pénétration OK
□ Tests charge OK

DOCUMENTATION:
□ Guide déploiement
□ Guide utilisateur 2FA
□ Guide webhooks
□ API documentation
□ CHANGELOG.md

DÉPLOIEMENT:
□ Backup base de données
□ Tests staging OK
□ Monitoring configuré
□ Support prêt
□ Rollback plan prêt
```

---

## 🎉 RÉSULTAT ATTENDU

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║           🎉 RÉSULTAT ATTENDU APRÈS 5 SEMAINES 🎉          ║
║                                                            ║
║  NIVEAU DE SÉCURITÉ:                                       ║
║  Avant:  Niveau 1 (Basique)       █░░░░                    ║
║  Après:  Niveau 4 (Bancaire)      █████  ✅                ║
║                                                            ║
║  FONCTIONNALITÉS AJOUTÉES:                                 ║
║  ✅ Cryptage AES-256                                       ║
║  ✅ Authentification 2FA (SMS + Email)                     ║
║  ✅ Audit Trail complet                                    ║
║  ✅ Détection fraude intelligente                          ║
║  ✅ Webhooks ultra-sécurisés                               ║
║  ✅ Idempotence garantie                                   ║
║  ✅ Rate limiting global                                   ║
║  ✅ Alertes sécurité temps réel                            ║
║  ✅ Intégration Flutterwave                                ║
║  ✅ SMS OTP via AfricasTalking                             ║
║  ✅ Circuit Breaker & Resilience                           ║
║  ✅ Transactions atomiques                                 ║
║                                                            ║
║  CONFORMITÉ:                                               ║
║  ✅ PCI-DSS (via Flutterwave)                              ║
║  ✅ GDPR                                                   ║
║  ✅ Best Practices industrie                               ║
║                                                            ║
║  STATUT:                                                   ║
║  ✅ PRÊT POUR TRANSACTIONS BANCAIRES                       ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## 🎯 PROCHAINES ÉTAPES IMMÉDIATES

### **Aujourd'hui (Jour 0):**

```bash
# 1. Créer branche
git checkout -b feature/security-banking

# 2. Backup
mysqldump -u user -p akademia > backup_pre_security.sql

# 3. Créer projet tests
dotnet new xunit -n AkademiaAPI.Tests
dotnet sln add AkademiaAPI.Tests/AkademiaAPI.Tests.csproj

# 4. Installer packages
dotnet add package AspNetCoreRateLimit
dotnet add package Polly
dotnet add package Microsoft.Extensions.Http.Polly

# 5. Lire la documentation
# - AMELIORATIONS_SECURITE_PAIEMENTS_MOBILES.md
# - PLAN_EXECUTION_SECURITE_BANCAIRE.md
```

### **Demain (Jour 1):**

```
Commencer Semaine 1, Jour 1:
✅ Créer EncryptionService
✅ Tests unitaires
✅ Documentation
```

---

**VOUS ÊTES PRÊT À COMMENCER ! 🚀**

Voulez-vous que je commence l'implémentation maintenant ? Je peux commencer par le **Jour 1 - Cryptage des Données Sensibles** ! 🔒

---

*Plan d'exécution créé le 13 Octobre 2025*  
*Durée totale: 5 semaines*  
*Équipe: 2 développeurs*  
*Status: ✅ PRÊT À EXÉCUTER*
