# 🔐 AMÉLIORATIONS DE SÉCURITÉ - PAIEMENTS MOBILES

## 📋 Vue d'ensemble

Améliorations de sécurité **essentielles** pour l'intégration de solutions de paiement mobile banking (Mobile Money, Airtel Money, Orange Money, M-Pesa, etc.) dans Akademia API.

---

## 🎯 CONTEXTE SPÉCIFIQUE

### Opérateurs Mobiles en RDC
- **Vodacom M-Pesa**
- **Airtel Money**
- **Orange Money**
- **Africell Mobile Money**

### Enjeux Critiques
- 💰 **Transactions financières sensibles**
- 🔒 **Données bancaires à protéger**
- 🚨 **Risques de fraude élevés**
- 📱 **APIs externes à sécuriser**
- 🌍 **Conformité réglementaire**

---

## 🔐 AMÉLIORATIONS DE SÉCURITÉ PROPOSÉES

---

## 1️⃣ **CRYPTAGE DES DONNÉES SENSIBLES** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Problème Actuel:**
```csharp
// ❌ Données sensibles stockées en clair
public class Paiement
{
    public string ReferenceTransaction { get; set; }  // ❌ En clair
    public string ModePaiement { get; set; }          // ❌ En clair
}
```

### **Solution Proposée:**

#### **A. Cryptage des Données au Repos (Database Encryption)**

**Créer un service de cryptage:**
```csharp
// Services/EncryptionService.cs
public interface IEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
    string Hash(string data); // Pour données non réversibles
}

public class EncryptionService : IEncryptionService
{
    private readonly string _encryptionKey;
    private readonly ILogger<EncryptionService> _logger;

    public EncryptionService(IConfiguration configuration, ILogger<EncryptionService> logger)
    {
        _encryptionKey = configuration["Security:EncryptionKey"];
        _logger = logger;
    }

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return plainText;

        using (Aes aes = Aes.Create())
        {
            aes.Key = Convert.FromBase64String(_encryptionKey);
            aes.GenerateIV();

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (MemoryStream msEncrypt = new MemoryStream())
            {
                // Stocker l'IV au début
                msEncrypt.Write(aes.IV, 0, aes.IV.Length);

                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                {
                    swEncrypt.Write(plainText);
                }

                return Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    public string Decrypt(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText))
            return cipherText;

        try
        {
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = Convert.FromBase64String(_encryptionKey);

                // Extraire l'IV du début
                byte[] iv = new byte[aes.IV.Length];
                Array.Copy(buffer, 0, iv, 0, iv.Length);
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream msDecrypt = new MemoryStream(buffer, iv.Length, buffer.Length - iv.Length))
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                {
                    return srDecrypt.ReadToEnd();
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du décryptage");
            throw new Exception("Échec du décryptage des données");
        }
    }

    public string Hash(string data)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
```

**Configuration dans `appsettings.json`:**
```json
{
  "Security": {
    "EncryptionKey": "YOUR_32_BYTE_BASE64_KEY_HERE",
    "HashSalt": "YOUR_UNIQUE_SALT_HERE"
  }
}
```

**Utilisation dans PaiementService:**
```csharp
public class PaiementService
{
    private readonly IEncryptionService _encryptionService;

    public async Task<Paiement> CreateAsync(Paiement paiement)
    {
        // Crypter les données sensibles avant sauvegarde
        paiement.ReferenceTransaction = _encryptionService.Encrypt(paiement.ReferenceTransaction);
        paiement.Commentaire = _encryptionService.Encrypt(paiement.Commentaire);
        
        // Pour les cartes bancaires (si vous les stockez - NON RECOMMANDÉ)
        // NE JAMAIS stocker le CVV
        // PCI-DSS Compliance requis
        
        await _context.Paiements.AddAsync(paiement);
        await _context.SaveChangesAsync();
        
        return paiement;
    }

    public async Task<Paiement> GetByIdAsync(int id)
    {
        var paiement = await _context.Paiements.FindAsync(id);
        
        if (paiement != null)
        {
            // Décrypter lors de la lecture
            paiement.ReferenceTransaction = _encryptionService.Decrypt(paiement.ReferenceTransaction);
            paiement.Commentaire = _encryptionService.Decrypt(paiement.Commentaire);
        }
        
        return paiement;
    }
}
```

---

## 2️⃣ **AUTHENTIFICATION À DEUX FACTEURS (2FA)** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE pour transactions financières**

### **Solution Proposée:**

**Créer un service 2FA:**
```csharp
// Models/TwoFactorToken.cs
public class TwoFactorToken
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int UtilisateurId { get; set; }
    
    [Required]
    [StringLength(6)]
    public string Code { get; set; }
    
    [Required]
    public string TypeOperation { get; set; } // "Paiement", "ChangementMDP", "Login"
    
    public DateTime DateCreation { get; set; }
    public DateTime DateExpiration { get; set; }
    public bool EstUtilise { get; set; } = false;
    
    [ForeignKey("UtilisateurId")]
    public Utilisateur Utilisateur { get; set; }
}

// Services/TwoFactorAuthService.cs
public interface ITwoFactorAuthService
{
    Task<string> GenerateCodeAsync(int utilisateurId, string typeOperation);
    Task<bool> VerifyCodeAsync(int utilisateurId, string code, string typeOperation);
    Task<bool> SendCodeViaSMSAsync(string telephone, string code);
    Task<bool> SendCodeViaEmailAsync(string email, string code);
}

public class TwoFactorAuthService : ITwoFactorAuthService
{
    private readonly akademiaDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ISMSService _smsService;
    private readonly ILogger<TwoFactorAuthService> _logger;

    public async Task<string> GenerateCodeAsync(int utilisateurId, string typeOperation)
    {
        // Générer code 6 chiffres
        var code = new Random().Next(100000, 999999).ToString();
        
        var token = new TwoFactorToken
        {
            UtilisateurId = utilisateurId,
            Code = code,
            TypeOperation = typeOperation,
            DateCreation = DateTime.UtcNow,
            DateExpiration = DateTime.UtcNow.AddMinutes(5), // 5 minutes
            EstUtilise = false
        };
        
        await _context.TwoFactorTokens.AddAsync(token);
        await _context.SaveChangesAsync();
        
        return code;
    }

    public async Task<bool> VerifyCodeAsync(int utilisateurId, string code, string typeOperation)
    {
        var token = await _context.TwoFactorTokens
            .Where(t => t.UtilisateurId == utilisateurId)
            .Where(t => t.Code == code)
            .Where(t => t.TypeOperation == typeOperation)
            .Where(t => !t.EstUtilise)
            .Where(t => t.DateExpiration > DateTime.UtcNow)
            .OrderByDescending(t => t.DateCreation)
            .FirstOrDefaultAsync();

        if (token == null)
            return false;

        // Marquer comme utilisé
        token.EstUtilise = true;
        await _context.SaveChangesAsync();

        return true;
    }
}
```

**Utilisation pour Paiements:**
```csharp
// POST: api/Paiement/initier
[HttpPost("initier")]
public async Task<ActionResult<object>> InitierPaiement([FromBody] PaiementRequest request)
{
    // 1. Créer le paiement en statut "En attente"
    var paiement = new Paiement
    {
        Montant = request.Montant,
        StatutPaiement = "En attente",
        // ...
    };
    
    await _paiementRepository.CreateAsync(paiement);
    
    // 2. Générer code 2FA
    var code = await _twoFactorService.GenerateCodeAsync(request.IdUtilisateur, "Paiement");
    
    // 3. Envoyer code par SMS ET Email
    await _twoFactorService.SendCodeViaSMSAsync(utilisateur.Telephone, code);
    await _twoFactorService.SendCodeViaEmailAsync(utilisateur.Email, code);
    
    return Ok(new
    {
        message = "Code de confirmation envoyé par SMS et Email",
        idPaiement = paiement.IdPaiement,
        expirationMinutes = 5
    });
}

// POST: api/Paiement/confirmer
[HttpPost("confirmer")]
public async Task<ActionResult<object>> ConfirmerPaiement([FromBody] ConfirmerPaiementRequest request)
{
    // 1. Vérifier le code 2FA
    var isValid = await _twoFactorService.VerifyCodeAsync(
        request.IdUtilisateur, 
        request.Code, 
        "Paiement"
    );
    
    if (!isValid)
        return BadRequest("Code de confirmation invalide ou expiré");
    
    // 2. Confirmer le paiement
    var paiement = await _paiementRepository.GetByIdAsync(request.IdPaiement);
    paiement.StatutPaiement = "Confirmé";
    await _paiementRepository.UpdateAsync(paiement);
    
    // 3. Appeler l'API Mobile Money
    var resultMobileMoney = await _mobileMoneyService.ProcessPaymentAsync(paiement);
    
    return Ok(new
    {
        message = "Paiement confirmé avec succès",
        paiement = paiement,
        referenceMobileMoney = resultMobileMoney.Reference
    });
}
```

---

## 3️⃣ **AUDIT TRAIL ET LOGGING SÉCURISÉ** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Solution Proposée:**

**Créer un système d'audit complet:**
```csharp
// Models/AuditLog.cs
public class AuditLog
{
    [Key]
    public int IdAudit { get; set; }
    
    [Required]
    public int? UtilisateurId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } // "CREATE", "UPDATE", "DELETE", "READ"
    
    [Required]
    [MaxLength(100)]
    public string TableName { get; set; } // "Paiement", "Frais", etc.
    
    public int? RecordId { get; set; }
    
    [Column(TypeName = "json")]
    public string? OldValues { get; set; } // JSON des anciennes valeurs
    
    [Column(TypeName = "json")]
    public string? NewValues { get; set; } // JSON des nouvelles valeurs
    
    [MaxLength(50)]
    public string? AdresseIP { get; set; }
    
    [MaxLength(500)]
    public string? UserAgent { get; set; }
    
    public DateTime DateAction { get; set; } = DateTime.UtcNow;
    
    [MaxLength(200)]
    public string? Commentaire { get; set; }
    
    // Pour les transactions financières
    public double? MontantTransaction { get; set; }
    public string? DeviseTransaction { get; set; }
    public string? TypeTransaction { get; set; }
    
    [ForeignKey("UtilisateurId")]
    public Utilisateur? Utilisateur { get; set; }
}

// Services/AuditService.cs
public interface IAuditService
{
    Task LogActionAsync(string action, string tableName, int? recordId, 
                        object? oldValues, object? newValues, 
                        int? utilisateurId, string? adresseIP);
    Task LogTransactionAsync(Paiement paiement, string action, int utilisateurId, string adresseIP);
}

public class AuditService : IAuditService
{
    private readonly akademiaDbContext _context;
    private readonly ILogger<AuditService> _logger;

    public async Task LogActionAsync(string action, string tableName, int? recordId, 
                                      object? oldValues, object? newValues, 
                                      int? utilisateurId, string? adresseIP)
    {
        var audit = new AuditLog
        {
            Action = action,
            TableName = tableName,
            RecordId = recordId,
            OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues) : null,
            NewValues = newValues != null ? JsonSerializer.Serialize(newValues) : null,
            UtilisateurId = utilisateurId,
            AdresseIP = adresseIP,
            DateAction = DateTime.UtcNow
        };

        await _context.AuditLogs.AddAsync(audit);
        await _context.SaveChangesAsync();
    }

    public async Task LogTransactionAsync(Paiement paiement, string action, int utilisateurId, string adresseIP)
    {
        var audit = new AuditLog
        {
            Action = action,
            TableName = "Paiement",
            RecordId = paiement.IdPaiement,
            NewValues = JsonSerializer.Serialize(new
            {
                paiement.Montant,
                paiement.Devise,
                paiement.ModePaiement,
                paiement.StatutPaiement,
                paiement.ReferencePaiement
            }),
            UtilisateurId = utilisateurId,
            AdresseIP = adresseIP,
            MontantTransaction = paiement.Montant,
            DeviseTransaction = paiement.Devise,
            TypeTransaction = paiement.ModePaiement,
            Commentaire = $"Transaction {action}: {paiement.Montant} {paiement.Devise}",
            DateAction = DateTime.UtcNow
        };

        await _context.AuditLogs.AddAsync(audit);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation(
            $"🔍 Audit: {action} Paiement {paiement.IdPaiement} - {paiement.Montant} {paiement.Devise} par User {utilisateurId}"
        );
    }
}
```

**Utilisation dans PaiementController:**
```csharp
[HttpPost]
public async Task<ActionResult<Paiement>> CreatePaiement(Paiement paiement)
{
    var createdPaiement = await _paiementRepository.CreateAsync(paiement);
    
    // Audit trail pour transaction financière
    var utilisateurId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
    var adresseIP = HttpContext.Connection.RemoteIpAddress?.ToString();
    
    await _auditService.LogTransactionAsync(createdPaiement, "CREATE", utilisateurId, adresseIP);
    
    return CreatedAtAction(nameof(GetPaiement), new { id = createdPaiement.IdPaiement }, createdPaiement);
}
```

---

## 4️⃣ **VALIDATION ET SIGNATURE DES WEBHOOKS** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Contexte:**
Les opérateurs Mobile Money envoient des webhooks pour notifier les paiements. Il faut **vérifier l'authenticité** de ces webhooks.

### **Solution Proposée:**

```csharp
// Services/WebhookValidationService.cs
public interface IWebhookValidationService
{
    bool ValidateSignature(string payload, string signature, string secret);
    bool ValidateIPWhitelist(string ipAddress, string provider);
}

public class WebhookValidationService : IWebhookValidationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<WebhookValidationService> _logger;

    public bool ValidateSignature(string payload, string signature, string secret)
    {
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
        {
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var computedSignature = Convert.ToBase64String(hash);
            
            // Comparaison temporellement constante (évite timing attacks)
            return CryptographicEquals(signature, computedSignature);
        }
    }

    private bool CryptographicEquals(string a, string b)
    {
        if (a.Length != b.Length)
            return false;

        uint result = 0;
        for (int i = 0; i < a.Length; i++)
        {
            result |= (uint)(a[i] ^ b[i]);
        }

        return result == 0;
    }

    public bool ValidateIPWhitelist(string ipAddress, string provider)
    {
        // IPs autorisées par opérateur
        var whitelist = _configuration.GetSection($"MobileMoney:{provider}:IPWhitelist").Get<string[]>();
        
        if (whitelist == null || !whitelist.Any())
        {
            _logger.LogWarning($"⚠️ Pas de whitelist configurée pour {provider}");
            return false;
        }

        return whitelist.Contains(ipAddress);
    }
}

// Controllers/MobileMoneyWebhookController.cs
[ApiController]
[Route("api/webhooks/[controller]")]
[AllowAnonymous] // Mais validation custom
public class MobileMoneyWebhookController : ControllerBase
{
    private readonly IWebhookValidationService _webhookValidation;
    private readonly IPaiementRepository _paiementRepository;
    private readonly IAuditService _auditService;

    [HttpPost("vodacom")]
    public async Task<IActionResult> VodacomWebhook([FromBody] VodacomWebhookPayload payload)
    {
        // 1. Valider l'IP
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (!_webhookValidation.ValidateIPWhitelist(ipAddress, "Vodacom"))
        {
            _logger.LogWarning($"🚨 Webhook rejeté - IP non autorisée: {ipAddress}");
            return Unauthorized("IP non autorisée");
        }

        // 2. Valider la signature
        var signature = Request.Headers["X-Vodacom-Signature"].ToString();
        var secret = _configuration["MobileMoney:Vodacom:WebhookSecret"];
        var payloadJson = JsonSerializer.Serialize(payload);
        
        if (!_webhookValidation.ValidateSignature(payloadJson, signature, secret))
        {
            _logger.LogWarning($"🚨 Webhook rejeté - Signature invalide");
            return Unauthorized("Signature invalide");
        }

        // 3. Traiter le webhook
        await ProcessVodacomPaymentAsync(payload);
        
        // 4. Audit
        await _auditService.LogActionAsync(
            "WEBHOOK_RECEIVED", 
            "MobileMoneyWebhook", 
            null, 
            null, 
            payload, 
            null, 
            ipAddress
        );

        return Ok();
    }
}
```

**Configuration dans `appsettings.json`:**
```json
{
  "MobileMoney": {
    "Vodacom": {
      "ApiKey": "YOUR_VODACOM_API_KEY",
      "SecretKey": "YOUR_VODACOM_SECRET_KEY",
      "WebhookSecret": "YOUR_VODACOM_WEBHOOK_SECRET",
      "IPWhitelist": [
        "41.243.7.1",
        "41.243.7.2"
      ]
    },
    "Airtel": {
      "ApiKey": "YOUR_AIRTEL_API_KEY",
      "SecretKey": "YOUR_AIRTEL_SECRET_KEY",
      "WebhookSecret": "YOUR_AIRTEL_WEBHOOK_SECRET",
      "IPWhitelist": [
        "197.157.230.1",
        "197.157.230.2"
      ]
    },
    "Orange": {
      "ApiKey": "YOUR_ORANGE_API_KEY",
      "SecretKey": "YOUR_ORANGE_SECRET_KEY",
      "WebhookSecret": "YOUR_ORANGE_WEBHOOK_SECRET",
      "IPWhitelist": [
        "196.10.235.1",
        "196.10.235.2"
      ]
    }
  }
}
```

---

## 5️⃣ **DÉTECTION DE FRAUDE ET LIMITES** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Solution Proposée:**

```csharp
// Services/FraudDetectionService.cs
public interface IFraudDetectionService
{
    Task<FraudCheckResult> CheckTransactionAsync(Paiement paiement, int utilisateurId);
    Task<bool> IsRateLimitExceededAsync(int utilisateurId, string operationType);
}

public class FraudDetectionService : IFraudDetectionService
{
    private readonly akademiaDbContext _context;
    private readonly ILogger<FraudDetectionService> _logger;

    public async Task<FraudCheckResult> CheckTransactionAsync(Paiement paiement, int utilisateurId)
    {
        var issues = new List<string>();
        var riskLevel = 0; // 0-100

        // 1. Vérifier montant inhabituel
        var avgMontant = await _context.Paiements
            .Where(p => p.IdUtilisateur == utilisateurId)
            .Where(p => p.StatutPaiement == "Confirmé")
            .AverageAsync(p => (double?)p.Montant) ?? 0;

        if (paiement.Montant > avgMontant * 5) // 5x la moyenne
        {
            issues.Add("Montant inhabituel (5x supérieur à la moyenne)");
            riskLevel += 30;
        }

        // 2. Vérifier fréquence des transactions (velocity check)
        var transactionsRecentes = await _context.Paiements
            .Where(p => p.IdUtilisateur == utilisateurId)
            .Where(p => p.DateCreation > DateTime.UtcNow.AddHours(-1))
            .CountAsync();

        if (transactionsRecentes > 10) // Plus de 10 transactions en 1h
        {
            issues.Add("Fréquence de transactions suspecte");
            riskLevel += 40;
        }

        // 3. Vérifier pattern géographique (si vous trackez les IPs)
        // ...

        // 4. Vérifier montant quotidien cumulé
        var montantAujourdhui = await _context.Paiements
            .Where(p => p.IdUtilisateur == utilisateurId)
            .Where(p => p.DateCreation.Date == DateTime.UtcNow.Date)
            .Where(p => p.StatutPaiement == "Confirmé")
            .SumAsync(p => (double?)p.Montant) ?? 0;

        var limitQuotidienne = 5000; // 5000 USD par jour
        if (montantAujourdhui + paiement.Montant > limitQuotidienne)
        {
            issues.Add($"Limite quotidienne dépassée ({limitQuotidienne} USD)");
            riskLevel += 50;
        }

        // 5. Vérifier liste noire (blacklist)
        var isBlacklisted = await _context.Utilisateurs
            .Where(u => u.IdUtilisateur == utilisateurId)
            .AnyAsync(u => u.Statut == false);

        if (isBlacklisted)
        {
            issues.Add("Utilisateur désactivé ou en liste noire");
            riskLevel = 100;
        }

        return new FraudCheckResult
        {
            IsValid = riskLevel < 70,
            RiskLevel = riskLevel,
            Issues = issues,
            RequiresManualReview = riskLevel >= 50 && riskLevel < 70
        };
    }

    public async Task<bool> IsRateLimitExceededAsync(int utilisateurId, string operationType)
    {
        var limits = new Dictionary<string, (int count, TimeSpan period)>
        {
            ["Paiement"] = (10, TimeSpan.FromHours(1)),        // 10 paiements par heure
            ["PaiementBulk"] = (3, TimeSpan.FromHours(1)),     // 3 paiements bulk par heure
            ["Login"] = (5, TimeSpan.FromMinutes(15)),          // 5 tentatives de login en 15 min
        };

        if (!limits.ContainsKey(operationType))
            return false;

        var (maxCount, period) = limits[operationType];
        var startTime = DateTime.UtcNow - period;

        var count = await _context.AuditLogs
            .Where(a => a.UtilisateurId == utilisateurId)
            .Where(a => a.TypeTransaction == operationType)
            .Where(a => a.DateAction > startTime)
            .CountAsync();

        return count >= maxCount;
    }
}

public class FraudCheckResult
{
    public bool IsValid { get; set; }
    public int RiskLevel { get; set; } // 0-100
    public List<string> Issues { get; set; } = new();
    public bool RequiresManualReview { get; set; }
}
```

**Utilisation dans PaiementController:**
```csharp
[HttpPost]
public async Task<ActionResult<Paiement>> CreatePaiement(Paiement paiement)
{
    var utilisateurId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
    
    // 1. Vérifier rate limit
    if (await _fraudDetection.IsRateLimitExceededAsync(utilisateurId, "Paiement"))
    {
        return StatusCode(429, "Trop de transactions. Veuillez réessayer plus tard.");
    }

    // 2. Détection de fraude
    var fraudCheck = await _fraudDetection.CheckTransactionAsync(paiement, utilisateurId);
    
    if (!fraudCheck.IsValid)
    {
        _logger.LogWarning($"🚨 Transaction suspecte bloquée - Risque: {fraudCheck.RiskLevel}%");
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
        _logger.LogWarning($"⚠️ Transaction mise en révision - Risque: {fraudCheck.RiskLevel}%");
    }

    var createdPaiement = await _paiementRepository.CreateAsync(paiement);
    
    // Audit
    await _auditService.LogTransactionAsync(
        createdPaiement, 
        "CREATE", 
        utilisateurId, 
        HttpContext.Connection.RemoteIpAddress?.ToString()
    );
    
    return CreatedAtAction(nameof(GetPaiement), new { id = createdPaiement.IdPaiement }, createdPaiement);
}
```

---

## 6️⃣ **SECRETS MANAGEMENT** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Problème Actuel:**
```json
// ❌ Secrets dans appsettings.json (versionnés dans Git)
{
  "EmailSettings": {
    "SmtpPassword": "votre_mot_de_passe_gmail" // ❌ DANGEREUX
  }
}
```

### **Solution Proposée:**

#### **Option 1: User Secrets (Développement)**
```bash
# Initialiser User Secrets
dotnet user-secrets init

# Ajouter secrets
dotnet user-secrets set "EmailSettings:SmtpPassword" "votre_mot_de_passe"
dotnet user-secrets set "MobileMoney:Vodacom:ApiKey" "votre_api_key"
dotnet user-secrets set "Security:EncryptionKey" "votre_encryption_key"
dotnet user-secrets set "MobileMoney:Vodacom:SecretKey" "votre_secret_key"
```

#### **Option 2: Azure Key Vault (Production - RECOMMANDÉ)**
```csharp
// Program.cs
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential()
);
```

#### **Option 3: Variables d'Environnement (Production)**
```bash
# Linux/Mac
export EmailSettings__SmtpPassword="votre_mot_de_passe"
export MobileMoney__Vodacom__ApiKey="votre_api_key"

# Windows PowerShell
$env:EmailSettings__SmtpPassword="votre_mot_de_passe"
$env:MobileMoney__Vodacom__ApiKey="votre_api_key"
```

**Dans le code:**
```csharp
// Accès sécurisé aux secrets
var smtpPassword = _configuration["EmailSettings:SmtpPassword"];
var vodacomApiKey = _configuration["MobileMoney:Vodacom:ApiKey"];

// ✅ Jamais logger les secrets
_logger.LogInformation($"Connexion à Vodacom API avec clé: {vodacomApiKey[..5]}***");
```

---

## 7️⃣ **HTTPS OBLIGATOIRE ET HSTS** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE pour paiements**

### **Solution Proposée:**

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// ✅ HTTPS obligatoire
builder.Services.AddHttpsRedirection(options =>
{
    options.RedirectStatusCode = StatusCodes.Status308PermanentRedirect;
    options.HttpsPort = 443;
});

// ✅ HSTS (HTTP Strict Transport Security)
builder.Services.AddHsts(options =>
{
    options.Preload = true;
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

var app = builder.Build();

// ✅ Utiliser HTTPS et HSTS
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();

// ✅ Headers de sécurité
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'");
    
    await next();
});
```

---

## 8️⃣ **IDEMPOTENCE DES PAIEMENTS** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Problème:**
Un utilisateur peut cliquer plusieurs fois sur "Payer" → Paiements en double

### **Solution Proposée:**

```csharp
// Models/Paiement.cs - Ajouter
public class Paiement
{
    // ...
    
    [Required]
    [MaxLength(100)]
    public string IdempotencyKey { get; set; } // Clé unique pour éviter doublons
    
    // ...
}

// Services/PaiementService.cs
public async Task<Paiement> CreateAsync(Paiement paiement)
{
    // 1. Vérifier si une transaction avec cette clé existe déjà
    var existingPaiement = await _context.Paiements
        .Where(p => p.IdempotencyKey == paiement.IdempotencyKey)
        .FirstOrDefaultAsync();

    if (existingPaiement != null)
    {
        _logger.LogWarning($"⚠️ Transaction dupliquée détectée - Idempotency Key: {paiement.IdempotencyKey}");
        return existingPaiement; // Retourner le paiement existant
    }

    // 2. Créer le nouveau paiement
    await _context.Paiements.AddAsync(paiement);
    await _context.SaveChangesAsync();
    
    return paiement;
}

// Dans DbContext
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Paiement>()
        .HasIndex(p => p.IdempotencyKey)
        .IsUnique();
}
```

**Utilisation côté client:**
```javascript
// Frontend génère une clé unique
const idempotencyKey = `PAY-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;

const paiement = {
  idempotencyKey: idempotencyKey,
  montant: 500,
  devise: "USD",
  // ...
};

// Même si l'utilisateur clique 3 fois, un seul paiement sera créé
await fetch('/api/Paiement', {
  method: 'POST',
  body: JSON.stringify(paiement)
});
```

---

## 9️⃣ **RATE LIMITING RENFORCÉ** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE pour paiements**

### **Solution Proposée:**

```bash
# Installer package
dotnet add package AspNetCoreRateLimit
```

```csharp
// Program.cs
builder.Services.AddMemoryCache();

// Configuration Rate Limiting
builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.EnableEndpointRateLimiting = true;
    options.StackBlockedRequests = false;
    
    options.GeneralRules = new List<RateLimitRule>
    {
        // Règle générale: 100 requêtes par minute
        new RateLimitRule
        {
            Endpoint = "*",
            Period = "1m",
            Limit = 100
        },
        
        // Paiements: 10 par heure
        new RateLimitRule
        {
            Endpoint = "POST:/api/Paiement",
            Period = "1h",
            Limit = 10
        },
        
        // Paiements bulk: 3 par heure
        new RateLimitRule
        {
            Endpoint = "POST:/api/Paiement/bulk",
            Period = "1h",
            Limit = 3
        },
        
        // Authentification: 5 tentatives en 15 minutes
        new RateLimitRule
        {
            Endpoint = "POST:/api/Utilisateur/authentifier",
            Period = "15m",
            Limit = 5
        },
        
        // Récupération MDP: déjà implémenté mais on renforce
        new RateLimitRule
        {
            Endpoint = "POST:/api/PasswordReset/demander",
            Period = "1h",
            Limit = 3
        }
    };
});

builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

var app = builder.Build();

// Utiliser le middleware
app.UseIpRateLimiting();
```

**Configuration dans `appsettings.json`:**
```json
{
  "IpRateLimiting": {
    "EnableEndpointRateLimiting": true,
    "StackBlockedRequests": false,
    "RealIpHeader": "X-Real-IP",
    "ClientIdHeader": "X-ClientId",
    "HttpStatusCode": 429,
    "QuotaExceededResponse": {
      "Content": "Limite de requêtes atteinte. Veuillez réessayer plus tard.",
      "ContentType": "application/json"
    }
  }
}
```

---

## 🔟 **VALIDATION DES MONTANTS ET LIMITES** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Solution Proposée:**

```csharp
// Models/DTOs/PaiementValidationDto.cs
public class CreatePaiementRequest
{
    [Required]
    [Range(1, 50000, ErrorMessage = "Le montant doit être entre 1 et 50,000 USD")]
    public double Montant { get; set; }
    
    [Required]
    [RegularExpression("^(USD|CDF|EUR)$", ErrorMessage = "Devise non supportée")]
    public string Devise { get; set; }
    
    [Required]
    [RegularExpression("^(Cash|Carte|Mobile Money)$", ErrorMessage = "Mode de paiement non supporté")]
    public string ModePaiement { get; set; }
    
    // ...
}

// Services/PaiementValidationService.cs
public interface IPaiementValidationService
{
    Task<ValidationResult> ValidatePaiementAsync(Paiement paiement, int utilisateurId);
}

public class PaiementValidationService : IPaiementValidationService
{
    public async Task<ValidationResult> ValidatePaiementAsync(Paiement paiement, int utilisateurId)
    {
        var errors = new List<string>();

        // 1. Validation du montant
        if (paiement.Montant <= 0)
            errors.Add("Le montant doit être supérieur à 0");

        if (paiement.Montant > 50000)
            errors.Add("Le montant ne peut pas dépasser 50,000 USD");

        // 2. Validation de la devise
        var devisesAutorisees = new[] { "USD", "CDF", "EUR" };
        if (!devisesAutorisees.Contains(paiement.Devise))
            errors.Add($"Devise non autorisée: {paiement.Devise}");

        // 3. Validation du mode de paiement
        var modesAutorisés = new[] { "Cash", "Carte", "Mobile Money" };
        if (!modesAutorisés.Contains(paiement.ModePaiement))
            errors.Add($"Mode de paiement non autorisé: {paiement.ModePaiement}");

        // 4. Validation de la référence transaction
        if (string.IsNullOrWhiteSpace(paiement.ReferenceTransaction))
            errors.Add("Référence de transaction requise");

        // 5. Validation de l'étudiant
        var etudiant = await _context.Etudiants.FindAsync(paiement.IdEtudiant);
        if (etudiant == null)
            errors.Add("Étudiant introuvable");
        else if (!etudiant.Statut)
            errors.Add("Étudiant désactivé - paiement refusé");

        // 6. Validation du frais
        if (paiement.IdFrais.HasValue)
        {
            var frais = await _context.Frais.FindAsync(paiement.IdFrais.Value);
            if (frais == null)
                errors.Add("Frais introuvable");
            else if (!frais.Statut)
                errors.Add("Frais désactivé");
            else if (Math.Abs(paiement.Montant - frais.Montant) > 0.01)
                errors.Add($"Montant incorrect - Attendu: {frais.Montant}, Reçu: {paiement.Montant}");
        }

        return new ValidationResult
        {
            IsValid = !errors.Any(),
            Errors = errors
        };
    }
}
```

---

## 1️⃣1️⃣ **SANITIZATION DES ENTRÉES** ⭐⭐⭐⭐

### **Priorité: HAUTE**

### **Solution Proposée:**

```csharp
// Utilities/InputSanitizer.cs
public static class InputSanitizer
{
    public static string SanitizeString(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        // 1. Trim
        input = input.Trim();

        // 2. Supprimer caractères dangereux
        input = Regex.Replace(input, @"[<>""']", "");

        // 3. Limiter longueur
        if (input.Length > 500)
            input = input.Substring(0, 500);

        return input;
    }

    public static string SanitizePhoneNumber(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return phone;

        // Garder seulement chiffres et +
        return Regex.Replace(phone, @"[^\d\+]", "");
    }

    public static string SanitizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return email;

        return email.Trim().ToLowerInvariant();
    }
}

// Utilisation dans contrôleurs
[HttpPost]
public async Task<ActionResult> CreatePaiement([FromBody] CreatePaiementRequest request)
{
    // Sanitize inputs
    request.Commentaire = InputSanitizer.SanitizeString(request.Commentaire);
    request.ReferenceTransaction = InputSanitizer.SanitizeString(request.ReferenceTransaction);
    
    // ...
}
```

---

## 1️⃣2️⃣ **WEBHOOK REPLAY ATTACK PROTECTION** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Solution Proposée:**

```csharp
// Services/WebhookReplayProtectionService.cs
public interface IWebhookReplayProtectionService
{
    Task<bool> IsReplayAsync(string webhookId, string provider);
    Task MarkAsProcessedAsync(string webhookId, string provider);
}

public class WebhookReplayProtectionService : IWebhookReplayProtectionService
{
    private readonly akademiaDbContext _context;
    private readonly ILogger<WebhookReplayProtectionService> _logger;

    public async Task<bool> IsReplayAsync(string webhookId, string provider)
    {
        // Vérifier si ce webhook a déjà été traité
        var processed = await _context.WebhookProcessedIds
            .AnyAsync(w => w.WebhookId == webhookId && w.Provider == provider);

        if (processed)
        {
            _logger.LogWarning($"🚨 Replay attack détecté - Webhook: {webhookId}, Provider: {provider}");
            return true;
        }

        return false;
    }

    public async Task MarkAsProcessedAsync(string webhookId, string provider)
    {
        var record = new WebhookProcessedId
        {
            WebhookId = webhookId,
            Provider = provider,
            DateProcessed = DateTime.UtcNow
        };

        await _context.WebhookProcessedIds.AddAsync(record);
        await _context.SaveChangesAsync();
    }
}

// Models/WebhookProcessedId.cs
public class WebhookProcessedId
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string WebhookId { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Provider { get; set; } // "Vodacom", "Airtel", "Orange"
    
    public DateTime DateProcessed { get; set; }
}

// Dans le contrôleur webhook
[HttpPost("vodacom")]
public async Task<IActionResult> VodacomWebhook([FromBody] VodacomWebhookPayload payload)
{
    // 1. Vérifier replay attack
    if (await _replayProtection.IsReplayAsync(payload.TransactionId, "Vodacom"))
    {
        _logger.LogWarning($"🚨 Webhook en double ignoré: {payload.TransactionId}");
        return Ok(); // Retourner OK pour ne pas déclencher retry
    }

    // 2. Valider signature et IP (comme avant)
    // ...

    // 3. Traiter le webhook
    await ProcessVodacomPaymentAsync(payload);
    
    // 4. Marquer comme traité
    await _replayProtection.MarkAsProcessedAsync(payload.TransactionId, "Vodacom");

    return Ok();
}
```

---

## 1️⃣3️⃣ **TIMEOUT ET CIRCUIT BREAKER** ⭐⭐⭐⭐

### **Priorité: HAUTE**

### **Solution Proposée:**

```bash
# Installer Polly
dotnet add package Polly
dotnet add package Microsoft.Extensions.Http.Polly
```

```csharp
// Program.cs
builder.Services.AddHttpClient("VodacomAPI", client =>
{
    client.BaseAddress = new Uri("https://api.vodacom.cd/");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddTransientHttpErrorPolicy(policy =>
    // Retry avec backoff exponentiel
    policy.WaitAndRetryAsync(3, retryAttempt =>
        TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
    ))
.AddTransientHttpErrorPolicy(policy =>
    // Circuit Breaker: ouvre après 5 échecs consécutifs
    policy.CircuitBreakerAsync(5, TimeSpan.FromMinutes(1))
);

// Services/MobileMoneyService.cs
public class MobileMoneyService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public async Task<MobileMoneyResult> ProcessPaymentAsync(Paiement paiement)
    {
        var client = _httpClientFactory.CreateClient("VodacomAPI");
        
        try
        {
            var response = await client.PostAsJsonAsync("/payments", new
            {
                amount = paiement.Montant,
                currency = paiement.Devise,
                reference = paiement.ReferencePaiement
            });

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<MobileMoneyResult>();
                return result;
            }
            else
            {
                _logger.LogError($"❌ Erreur API Mobile Money: {response.StatusCode}");
                throw new Exception("Échec de la transaction Mobile Money");
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "❌ Erreur de connexion à l'API Mobile Money");
            throw;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "❌ Timeout de l'API Mobile Money");
            throw new Exception("La transaction a pris trop de temps");
        }
    }
}
```

---

## 1️⃣4️⃣ **WEBHOOKS SÉCURISÉS (Signature + Timestamp)** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Solution Complète:**

```csharp
// Middleware/WebhookSecurityMiddleware.cs
public class WebhookSecurityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<WebhookSecurityMiddleware> _logger;

    public async Task InvokeAsync(HttpContext context, 
                                   IWebhookValidationService webhookValidation,
                                   IConfiguration configuration)
    {
        // Vérifier si c'est un webhook
        if (!context.Request.Path.StartsWithSegments("/api/webhooks"))
        {
            await _next(context);
            return;
        }

        // 1. Vérifier timestamp (protection replay attack)
        var timestamp = context.Request.Headers["X-Webhook-Timestamp"].ToString();
        if (!long.TryParse(timestamp, out var webhookTime))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Timestamp manquant ou invalide" });
            return;
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var maxAge = 300; // 5 minutes

        if (Math.Abs(now - webhookTime) > maxAge)
        {
            _logger.LogWarning($"🚨 Webhook rejeté - Timestamp trop ancien: {timestamp}");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Webhook expiré" });
            return;
        }

        // 2. Lire le body
        context.Request.EnableBuffering();
        using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0;

        // 3. Vérifier la signature
        var signature = context.Request.Headers["X-Webhook-Signature"].ToString();
        var provider = context.Request.Path.Value.Split('/').LastOrDefault();
        var secret = configuration[$"MobileMoney:{provider}:WebhookSecret"];

        if (!webhookValidation.ValidateSignature(body, signature, secret))
        {
            _logger.LogWarning($"🚨 Webhook rejeté - Signature invalide: {provider}");
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Signature invalide" });
            return;
        }

        // 4. Continuer
        await _next(context);
    }
}

// Dans Program.cs
app.UseMiddleware<WebhookSecurityMiddleware>();
```

---

## 1️⃣5️⃣ **TOKENISATION DES DONNÉES BANCAIRES** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE (si cartes bancaires)**

### **⚠️ IMPORTANT:**
**NE JAMAIS stocker les numéros de carte, CVV ou dates d'expiration dans votre base de données !**

### **Solution Proposée:**

```csharp
// Services/PaymentTokenizationService.cs
public interface IPaymentTokenizationService
{
    Task<string> TokenizeCardAsync(string cardNumber, int utilisateurId);
    Task<CardInfo> GetCardInfoAsync(string token, int utilisateurId);
}

public class PaymentTokenizationService : IPaymentTokenizationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public async Task<string> TokenizeCardAsync(string cardNumber, int utilisateurId)
    {
        // Utiliser un service tiers (Stripe, Flutterwave, Paystack)
        var client = _httpClientFactory.CreateClient("FlutterwaveAPI");
        
        var response = await client.PostAsJsonAsync("/tokenize", new
        {
            card_number = cardNumber,
            customer_id = utilisateurId.ToString()
        });

        var result = await response.Content.ReadFromJsonAsync<TokenizeResult>();
        
        // Retourner le token (pas le numéro de carte)
        return result.Token; // Ex: "tok_xyz123abc"
    }

    public async Task<CardInfo> GetCardInfoAsync(string token, int utilisateurId)
    {
        // Récupérer les infos de carte via le token
        var client = _httpClientFactory.CreateClient("FlutterwaveAPI");
        
        var response = await client.GetAsync($"/cards/{token}");
        var result = await response.Content.ReadFromJsonAsync<CardInfo>();
        
        return result; // Contient: last4Digits, brand, expiryMonth, expiryYear
    }
}

// Models/PaymentMethod.cs (si vous stockez des méthodes de paiement)
public class PaymentMethod
{
    [Key]
    public int Id { get; set; }
    
    public int UtilisateurId { get; set; }
    
    [MaxLength(100)]
    public string Token { get; set; } // Token de Stripe/Flutterwave, PAS le numéro de carte
    
    [MaxLength(4)]
    public string Last4Digits { get; set; } // 4 derniers chiffres seulement
    
    [MaxLength(20)]
    public string Brand { get; set; } // "Visa", "Mastercard"
    
    public int ExpiryMonth { get; set; }
    public int ExpiryYear { get; set; }
    
    public bool IsDefault { get; set; }
    public bool Statut { get; set; } = true;
    
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
```

**⚠️ Règles d'Or:**
- ❌ **NE JAMAIS** stocker le numéro de carte complet
- ❌ **NE JAMAIS** stocker le CVV
- ❌ **NE JAMAIS** logger les données de carte
- ✅ **TOUJOURS** utiliser la tokenisation
- ✅ **TOUJOURS** utiliser HTTPS
- ✅ **TOUJOURS** être conforme PCI-DSS

---

## 1️⃣6️⃣ **TRANSACTION IDEMPOTENTE ET ATOMIQUE** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Solution Proposée:**

```csharp
// Services/TransactionService.cs
public class TransactionService
{
    private readonly akademiaDbContext _context;
    private readonly ILogger<TransactionService> _logger;

    public async Task<TransactionResult> ExecutePaymentTransactionAsync(
        int etudiantId, 
        int fraisId, 
        double montant,
        string modePaiement,
        string idempotencyKey)
    {
        // Utiliser une transaction base de données
        using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        
        try
        {
            // 1. Vérifier idempotence
            var existing = await _context.Paiements
                .Where(p => p.IdempotencyKey == idempotencyKey)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                await transaction.RollbackAsync();
                return new TransactionResult
                {
                    Success = true,
                    Paiement = existing,
                    Message = "Transaction déjà traitée (idempotence)"
                };
            }

            // 2. Vérifier le frais
            var frais = await _context.Frais
                .Where(f => f.IdFrais == fraisId)
                .Where(f => f.Statut == true)
                .FirstOrDefaultAsync();

            if (frais == null)
            {
                await transaction.RollbackAsync();
                return new TransactionResult
                {
                    Success = false,
                    Message = "Frais introuvable ou désactivé"
                };
            }

            // 3. Vérifier si déjà payé
            var dejaPaye = await _context.Paiements
                .Where(p => p.IdEtudiant == etudiantId)
                .Where(p => p.IdFrais == fraisId)
                .Where(p => p.StatutPaiement == "Confirmé")
                .AnyAsync();

            if (dejaPaye)
            {
                await transaction.RollbackAsync();
                return new TransactionResult
                {
                    Success = false,
                    Message = "Frais déjà payé"
                };
            }

            // 4. Créer le paiement
            var paiement = new Paiement
            {
                IdEtudiant = etudiantId,
                IdFrais = fraisId,
                Montant = montant,
                Devise = frais.Devise,
                ModePaiement = modePaiement,
                StatutPaiement = "Confirmé",
                IdempotencyKey = idempotencyKey,
                DatePaiement = DateTime.UtcNow,
                ReferenceTransaction = GenerateUniqueReference()
            };

            await _context.Paiements.AddAsync(paiement);
            await _context.SaveChangesAsync();

            // 5. Commit transaction
            await transaction.CommitAsync();

            _logger.LogInformation($"✅ Transaction réussie: {paiement.ReferencePaiement}");

            return new TransactionResult
            {
                Success = true,
                Paiement = paiement,
                Message = "Paiement confirmé avec succès"
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "❌ Erreur lors de la transaction");
            
            return new TransactionResult
            {
                Success = false,
                Message = "Erreur lors du traitement du paiement"
            };
        }
    }

    private string GenerateUniqueReference()
    {
        return $"AKD-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
    }
}
```

---

## 1️⃣7️⃣ **IP WHITELISTING POUR WEBHOOKS** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **Déjà montré dans #4, mais configuration complète:**

```json
{
  "MobileMoney": {
    "Vodacom": {
      "IPWhitelist": [
        "41.243.7.0/24",
        "197.157.230.0/24"
      ],
      "WebhookSecret": "..."
    },
    "Airtel": {
      "IPWhitelist": [
        "197.157.240.0/24"
      ],
      "WebhookSecret": "..."
    },
    "Orange": {
      "IPWhitelist": [
        "196.10.235.0/24"
      ],
      "WebhookSecret": "..."
    }
  }
}
```

---

## 1️⃣8️⃣ **LOGGING SÉCURISÉ (Pas de Données Sensibles)** ⭐⭐⭐⭐

### **Priorité: HAUTE**

### **Solution Proposée:**

```csharp
// Utilities/SecureLogger.cs
public static class SecureLogger
{
    public static void LogPaiement(ILogger logger, Paiement paiement, string action)
    {
        // ✅ Logger SANS données sensibles
        logger.LogInformation(
            "💰 {Action} Paiement ID: {IdPaiement}, Montant: {Montant} {Devise}, " +
            "Mode: {ModePaiement}, Statut: {StatutPaiement}, " +
            "Ref: {RefMasked}",
            action,
            paiement.IdPaiement,
            paiement.Montant,
            paiement.Devise,
            paiement.ModePaiement,
            paiement.StatutPaiement,
            MaskReference(paiement.ReferenceTransaction) // Masquer partiellement
        );
    }

    private static string MaskReference(string reference)
    {
        if (string.IsNullOrEmpty(reference) || reference.Length < 8)
            return "***";

        // Afficher 4 premiers et 4 derniers caractères
        return $"{reference.Substring(0, 4)}***{reference.Substring(reference.Length - 4)}";
    }

    public static void LogTransaction(ILogger logger, string action, double montant, string devise)
    {
        logger.LogInformation(
            "💳 Transaction {Action}: {Montant} {Devise}",
            action,
            montant,
            devise
        );
    }
}

// Utilisation
SecureLogger.LogPaiement(_logger, paiement, "CREATE");
// Au lieu de: _logger.LogInformation($"Paiement créé: {JsonSerializer.Serialize(paiement)}"); // ❌ DANGEREUX
```

---

## 1️⃣9️⃣ **NOTIFICATIONS POUR TRANSACTIONS SUSPECTES** ⭐⭐⭐⭐

### **Priorité: HAUTE**

### **Solution Proposée:**

```csharp
// Services/SecurityAlertService.cs
public interface ISecurityAlertService
{
    Task SendSuspiciousActivityAlertAsync(int utilisateurId, string reason, double? montant = null);
    Task SendTransactionConfirmationAsync(Paiement paiement, Utilisateur utilisateur);
}

public class SecurityAlertService : ISecurityAlertService
{
    private readonly IEmailService _emailService;
    private readonly ISMSService _smsService;
    private readonly ILogger<SecurityAlertService> _logger;

    public async Task SendSuspiciousActivityAlertAsync(int utilisateurId, string reason, double? montant = null)
    {
        var utilisateur = await _context.Utilisateurs.FindAsync(utilisateurId);
        
        // Email d'alerte
        var subject = "🚨 Activité suspecte détectée sur votre compte";
        var message = $@"
            <h2>Alerte de Sécurité</h2>
            <p>Une activité suspecte a été détectée sur votre compte:</p>
            <p><strong>Raison:</strong> {reason}</p>
            {(montant.HasValue ? $"<p><strong>Montant concerné:</strong> {montant} USD</p>" : "")}
            <p><strong>Date:</strong> {DateTime.Now:dd/MM/yyyy HH:mm}</p>
            <p>Si ce n'est pas vous, contactez immédiatement le support.</p>
        ";

        await _emailService.SendEmailAsync(utilisateur.Email, utilisateur.NomComplet, subject, message, message);
        
        // SMS d'alerte
        await _smsService.SendAsync(utilisateur.Telephone, 
            $"ALERTE Akademia: Activité suspecte détectée. Raison: {reason}. Contactez le support si ce n'est pas vous.");
        
        _logger.LogWarning($"🚨 Alerte sécurité envoyée à User {utilisateurId}: {reason}");
    }

    public async Task SendTransactionConfirmationAsync(Paiement paiement, Utilisateur utilisateur)
    {
        // Email de confirmation de transaction
        var subject = "✅ Confirmation de paiement - Akademia";
        var message = $@"
            <h2>Paiement Confirmé</h2>
            <p>Votre paiement a été confirmé avec succès:</p>
            <p><strong>Montant:</strong> {paiement.Montant} {paiement.Devise}</p>
            <p><strong>Mode:</strong> {paiement.ModePaiement}</p>
            <p><strong>Référence:</strong> {paiement.ReferencePaiement}</p>
            <p><strong>Date:</strong> {paiement.DatePaiement:dd/MM/yyyy HH:mm}</p>
        ";

        await _emailService.SendEmailAsync(utilisateur.Email, utilisateur.NomComplet, subject, message, message);
        
        // SMS de confirmation
        await _smsService.SendAsync(utilisateur.Telephone,
            $"Akademia: Paiement de {paiement.Montant} {paiement.Devise} confirmé. Ref: {paiement.ReferencePaiement}");
    }
}
```

---

## 2️⃣0️⃣ **SMS SERVICE POUR OTP** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE pour 2FA**

### **Solution Proposée:**

```csharp
// Services/SMSService.cs
public interface ISMSService
{
    Task<bool> SendAsync(string phoneNumber, string message);
    Task<bool> SendOTPAsync(string phoneNumber, string code);
}

public class SMSService : ISMSService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<SMSService> _logger;

    public async Task<bool> SendAsync(string phoneNumber, string message)
    {
        try
        {
            // Option 1: Utiliser AfricasTalking (populaire en Afrique)
            var client = _httpClientFactory.CreateClient("AfricasTalkingAPI");
            
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("username", _configuration["SMS:Username"]),
                new KeyValuePair<string, string>("to", phoneNumber),
                new KeyValuePair<string, string>("message", message),
                new KeyValuePair<string, string>("from", _configuration["SMS:SenderId"])
            });

            var response = await client.PostAsync("/messaging", content);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"📱 SMS envoyé à {MaskPhoneNumber(phoneNumber)}");
                return true;
            }
            else
            {
                _logger.LogError($"❌ Échec envoi SMS: {response.StatusCode}");
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"❌ Erreur envoi SMS à {MaskPhoneNumber(phoneNumber)}");
            return false;
        }
    }

    public async Task<bool> SendOTPAsync(string phoneNumber, string code)
    {
        var message = $"Votre code de vérification Akademia: {code}\n" +
                      $"Valide pendant 5 minutes.\n" +
                      $"Ne partagez ce code avec personne.";

        return await SendAsync(phoneNumber, message);
    }

    private string MaskPhoneNumber(string phone)
    {
        if (string.IsNullOrEmpty(phone) || phone.Length < 8)
            return "***";

        return $"{phone.Substring(0, 4)}***{phone.Substring(phone.Length - 2)}";
    }
}
```

**Configuration:**
```json
{
  "SMS": {
    "Provider": "AfricasTalking",
    "Username": "YOUR_AFRICAS_TALKING_USERNAME",
    "ApiKey": "YOUR_AFRICAS_TALKING_API_KEY",
    "SenderId": "AKADEMIA"
  }
}
```

**Enregistrement dans Program.cs:**
```csharp
builder.Services.AddHttpClient("AfricasTalkingAPI", client =>
{
    client.BaseAddress = new Uri("https://api.africastalking.com/version1/");
    client.DefaultRequestHeaders.Add("apiKey", builder.Configuration["SMS:ApiKey"]);
});

builder.Services.AddScoped<ISMSService, SMSService>();
```

---

## 2️⃣1️⃣ **CONFORMITÉ PCI-DSS** ⭐⭐⭐⭐⭐

### **Priorité: OBLIGATOIRE si cartes bancaires**

### **Recommandations:**

**⚠️ Si vous acceptez des cartes bancaires, vous DEVEZ être conforme PCI-DSS.**

**Solutions:**

#### **Option 1: Utiliser un Payment Gateway (RECOMMANDÉ)**
```
✅ Stripe
✅ Flutterwave (Africain)
✅ Paystack (Africain)
✅ Campay (Cameroun - support Mobile Money)
```

**Avantages:**
- ✅ Conformité PCI-DSS gérée par eux
- ✅ Tokenisation automatique
- ✅ Moins de responsabilités
- ✅ Support Mobile Money intégré

#### **Option 2: SAQ (Self-Assessment Questionnaire) - PCI-DSS**
Si vous gérez vous-même:
- ✅ Ne jamais stocker CVV
- ✅ Cryptage des données en transit (HTTPS)
- ✅ Cryptage des données au repos (AES-256)
- ✅ Tokenisation des numéros de carte
- ✅ Logs d'audit complets
- ✅ Tests de pénétration réguliers
- ✅ Firewall et protection réseau

---

## 2️⃣2️⃣ **API RATE LIMITING PAR UTILISATEUR** ⭐⭐⭐⭐

### **Priorité: HAUTE**

### **Solution Proposée:**

```csharp
// Middleware/UserRateLimitMiddleware.cs
public class UserRateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly ConcurrentDictionary<string, UserRateLimitInfo> _userLimits = new();

    public async Task InvokeAsync(HttpContext context)
    {
        var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (!string.IsNullOrEmpty(userId) && context.Request.Path.StartsWithSegments("/api/Paiement"))
        {
            var key = $"{userId}-Paiement";
            var info = _userLimits.GetOrAdd(key, _ => new UserRateLimitInfo());

            lock (info)
            {
                // Nettoyer les anciennes requêtes (plus de 1h)
                info.Requests.RemoveAll(r => r < DateTime.UtcNow.AddHours(-1));

                // Vérifier limite
                if (info.Requests.Count >= 10) // 10 paiements par heure
                {
                    context.Response.StatusCode = 429;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "Limite de paiements atteinte",
                        message = "Vous avez atteint la limite de 10 paiements par heure",
                        retryAfter = info.Requests.Min().AddHours(1)
                    });
                    return;
                }

                // Ajouter la requête
                info.Requests.Add(DateTime.UtcNow);
            }
        }

        await _next(context);
    }
}

public class UserRateLimitInfo
{
    public List<DateTime> Requests { get; set; } = new();
}
```

---

## 2️⃣3️⃣ **PROTECTION CONTRE LES INJECTIONS SQL** ⭐⭐⭐⭐⭐

### **Priorité: CRITIQUE**

### **État Actuel:**
✅ **Vous êtes déjà protégé** grâce à Entity Framework Core qui utilise des requêtes paramétrées.

### **⚠️ Attention:**
Si vous utilisez du SQL brut (`.FromSqlRaw()`), utilisez TOUJOURS des paramètres:

```csharp
// ❌ DANGEREUX
var sql = $"SELECT * FROM Paiements WHERE ReferencePaiement = '{reference}'";
var paiements = await _context.Paiements.FromSqlRaw(sql).ToListAsync();

// ✅ SÉCURISÉ
var sql = "SELECT * FROM Paiements WHERE ReferencePaiement = {0}";
var paiements = await _context.Paiements.FromSqlRaw(sql, reference).ToListAsync();

// ✅ ENCORE MIEUX
var paiements = await _context.Paiements
    .Where(p => p.ReferencePaiement == reference)
    .ToListAsync();
```

---

## 2️⃣4️⃣ **CORS STRICT POUR PRODUCTION** ⭐⭐⭐⭐

### **Priorité: HAUTE**

### **Configuration Actuelle:**
```csharp
// ⚠️ CORS trop permissif en production
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin() // ❌ Trop permissif
            .AllowAnyMethod()
            .AllowAnyHeader());
});
```

### **Solution Proposée:**

```csharp
// Program.cs
builder.Services.AddCors(options =>
{
    // Politique stricte pour production
    options.AddPolicy("Production", builder =>
    {
        builder
            .WithOrigins(
                "https://akademia.cd",
                "https://www.akademia.cd",
                "https://admin.akademia.cd",
                "https://api.akademia.cd"
            )
            .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
            .WithHeaders("Authorization", "Content-Type", "X-Requested-With")
            .AllowCredentials()
            .SetIsOriginAllowedToAllowWildcardSubdomains();
    });

    // Politique pour développement
    options.AddPolicy("Development", builder =>
    {
        builder
            .WithOrigins(
                "http://localhost:3000",
                "http://localhost:8080",
                "http://localhost:5173",
                "http://192.168.1.*" // Réseau local
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Utiliser la politique appropriée
if (app.Environment.IsDevelopment())
{
    app.UseCors("Development");
}
else
{
    app.UseCors("Production");
}
```

---

## 📊 RÉCAPITULATIF DES AMÉLIORATIONS

```
╔════════════════════════════════════════════════════════════════════════╗
║                                                                        ║
║           🔐 AMÉLIORATIONS DE SÉCURITÉ POUR PAIEMENTS 🔐               ║
║                                                                        ║
║  #  │ Amélioration                          │ Priorité  │ Impact      ║
║ ────┼───────────────────────────────────────┼───────────┼──────────── ║
║  1  │ Cryptage données sensibles             │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  2  │ Authentification 2FA (SMS/Email)       │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  3  │ Audit Trail complet                    │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  4  │ Validation webhooks (signature + IP)   │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  5  │ Détection de fraude                    │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  6  │ Secrets Management (Key Vault)         │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  7  │ HTTPS + HSTS obligatoire               │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  8  │ Idempotence transactions               │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║  9  │ IP Whitelisting webhooks               │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║ 10  │ Logging sécurisé (pas de secrets)      │ HAUTE     │ 🔒🔒🔒🔒   ║
║ 11  │ Notifications activités suspectes      │ HAUTE     │ 🔒🔒🔒🔒   ║
║ 12  │ SMS Service pour OTP                   │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║ 13  │ Timeout + Circuit Breaker              │ HAUTE     │ 🔒🔒🔒🔒   ║
║ 14  │ Webhooks sécurisés (timestamp)         │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║ 15  │ Tokenisation données bancaires         │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║ 16  │ Transactions atomiques                 │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║ 17  │ Protection injections SQL              │ ✅ FAIT   │ 🔒🔒🔒🔒🔒  ║
║ 18  │ CORS strict production                 │ HAUTE     │ 🔒🔒🔒🔒   ║
║ 19  │ Rate Limiting par utilisateur          │ HAUTE     │ 🔒🔒🔒🔒   ║
║ 20  │ Replay Attack Protection               │ CRITIQUE  │ 🔒🔒🔒🔒🔒  ║
║                                                                        ║
╚════════════════════════════════════════════════════════════════════════╝
```

---

## 🎯 PLAN D'IMPLÉMENTATION RECOMMANDÉ

### **Phase 1: Sécurité Critique (Semaine 1)** ⭐⭐⭐⭐⭐

```
1. Cryptage des données sensibles
2. Authentification 2FA (SMS + Email)
3. Audit Trail complet
4. HTTPS + HSTS obligatoire
5. Secrets Management (User Secrets/Key Vault)
6. Idempotence des transactions
```

### **Phase 2: Protection Webhooks (Semaine 2)** ⭐⭐⭐⭐⭐

```
7. Validation signatures webhooks
8. IP Whitelisting
9. Replay Attack Protection
10. Webhook Security Middleware
```

### **Phase 3: Détection Fraude (Semaine 3)** ⭐⭐⭐⭐

```
11. Service de détection de fraude
12. Rate Limiting par utilisateur
13. Notifications activités suspectes
14. Limites de transaction
```

### **Phase 4: Intégrations (Semaine 4)** ⭐⭐⭐⭐

```
15. Tokenisation (Stripe/Flutterwave/Paystack)
16. SMS Service (AfricasTalking)
17. Timeout + Circuit Breaker (Polly)
18. CORS strict
```

---

## 💰 PROVIDERS RECOMMANDÉS

### **Pour Mobile Money en RDC:**

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║              💰 PROVIDERS RECOMMANDÉS                      ║
║                                                            ║
║   MOBILE MONEY:                                            ║
║   1. ✅ Flutterwave (recommandé)                           ║
║      - Support Vodacom M-Pesa, Airtel, Orange              ║
║      - API unifiée                                         ║
║      - Conforme PCI-DSS                                    ║
║      - Documentation excellente                            ║
║                                                            ║
║   2. ✅ Paystack                                           ║
║      - Support Mobile Money                                ║
║      - Bonne réputation en Afrique                         ║
║                                                            ║
║   3. ✅ Campay                                             ║
║      - Spécialisé Afrique Centrale                         ║
║      - Support Mobile Money DRC                            ║
║                                                            ║
║   SMS (pour OTP):                                          ║
║   1. ✅ AfricasTalking                                     ║
║      - Très populaire en Afrique                           ║
║      - Prix abordables                                     ║
║      - API simple                                          ║
║                                                            ║
║   2. ✅ Twilio                                             ║
║      - Global, fiable                                      ║
║      - Support RDC                                         ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

---

## ✅ CHECKLIST DE SÉCURITÉ

### **Avant de Mettre en Production:**

- [ ] ✅ Cryptage données sensibles (AES-256)
- [ ] ✅ Authentification 2FA implémentée
- [ ] ✅ Audit Trail pour toutes les transactions
- [ ] ✅ Validation webhooks (signature + IP)
- [ ] ✅ Détection de fraude active
- [ ] ✅ Secrets dans Key Vault/User Secrets
- [ ] ✅ HTTPS obligatoire + HSTS
- [ ] ✅ Idempotence des transactions
- [ ] ✅ IP Whitelisting pour webhooks
- [ ] ✅ Logging sécurisé (pas de secrets)
- [ ] ✅ Notifications pour transactions suspectes
- [ ] ✅ SMS Service configuré
- [ ] ✅ Timeout + Circuit Breaker
- [ ] ✅ Tokenisation si cartes bancaires
- [ ] ✅ Transactions atomiques
- [ ] ✅ CORS strict en production
- [ ] ✅ Rate Limiting par utilisateur
- [ ] ✅ Tests de pénétration réalisés
- [ ] ✅ Documentation sécurité à jour
- [ ] ✅ Formation équipe sur sécurité
- [ ] ✅ Plan de réponse aux incidents

---

## 🎉 CONCLUSION

```
╔════════════════════════════════════════════════════════════╗
║                                                            ║
║         🔐 SÉCURITÉ NIVEAU BANCAIRE RECOMMANDÉE 🔐         ║
║                                                            ║
║   AMÉLIORATIONS PROPOSÉES: 20                              ║
║   PRIORITÉ CRITIQUE:       15                              ║
║   PRIORITÉ HAUTE:          5                               ║
║                                                            ║
║   CONFORMITÉ:                                              ║
║   ✅ PCI-DSS (avec Payment Gateway)                        ║
║   ✅ GDPR (protection données)                             ║
║   ✅ Best Practices industrie                              ║
║                                                            ║
║   TEMPS D'IMPLÉMENTATION ESTIMÉ: 3-4 semaines              ║
║                                                            ║
╚════════════════════════════════════════════════════════════╝
```

**Avec ces améliorations, votre API sera prête pour gérer des transactions financières de manière sécurisée et conforme aux standards bancaires !** 🚀

---

*13 Octobre 2025 - Akademia Platform - Sécurité Renforcée*
