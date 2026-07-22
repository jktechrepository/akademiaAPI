# 🔐 PLAN D'IMPLÉMENTATION SÉCURITÉ - AUTHENTIFICATION JWT

**Date:** 11 Octobre 2025  
**Objectif:** Implémenter une authentification JWT robuste et sécurisée

---

## 📊 ÉTAT ACTUEL

### ✅ **Ce qui existe déjà:**
- ✅ Système d'authentification par email/téléphone + mot de passe
- ✅ Hachage BCrypt des mots de passe
- ✅ Système de rôles (Super-Admin, Admin, Enseignant, Etudiant, Parent)
- ✅ Vérification du statut utilisateur
- ✅ Marquage utilisateur connecté
- ✅ Endpoint `/api/Utilisateur/authentifier`

### ❌ **Ce qui manque:**
- ❌ **JWT (JSON Web Tokens)** - Pas de token d'authentification
- ❌ **Autorisation par rôle** - Pas d'attribut [Authorize]
- ❌ **Refresh Tokens** - Pas de renouvellement automatique
- ❌ **Token Expiration** - Pas de durée de vie
- ❌ **Claims** - Pas de métadonnées dans le token
- ❌ **Protection des endpoints** - Tous les endpoints sont publics
- ❌ **Rate Limiting** - Pas de protection contre brute force
- ❌ **Audit Trail** - Pas d'historique des connexions

---

## 🎯 IMPLÉMENTATION PROGRESSIVE

Je vous propose **3 phases** d'implémentation:

---

## 📦 PHASE 1: "JWT BASIQUE" (PRIORITÉ HAUTE)
**⏱️ Durée:** ~45 minutes  
**💰 Complexité:** Moyenne  
**🎯 Impact:** ⭐⭐⭐⭐⭐ (Critique)

### Ce qui sera implémenté:

```
1. Installation de JWT
   ├── Package Microsoft.AspNetCore.Authentication.JwtBearer
   └── Configuration dans Program.cs

2. Service de génération de tokens
   ├── Interface IJwtService
   ├── Service JwtService
   ├── Génération Access Token
   └── Claims: UserId, Email, Role, NomComplet

3. Modification endpoint authentification
   ├── Retour du JWT après login réussi
   ├── Informations utilisateur + token
   └── Expiration du token (configurable)

4. Configuration JWT
   ├── Clé secrète dans appsettings.json
   ├── Issuer et Audience
   ├── Durée de vie du token (24h par défaut)
   └── Algorithme de signature (HS256)

5. Protection basique des endpoints
   ├── Attribut [Authorize] sur controllers critiques
   ├── Middleware d'authentification
   └── Vérification automatique du token
```

### Structure du JWT:

```json
{
  "header": {
    "alg": "HS256",
    "typ": "JWT"
  },
  "payload": {
    "sub": "123",                              // UserId
    "email": "admin@akademia.cd",
    "role": "Admin",
    "nomComplet": "Jean Dupont",
    "idUniversite": "1",
    "iat": 1728648000,                         // Issued At
    "exp": 1728734400,                         // Expiration (24h)
    "iss": "AkademiaAPI",                      // Issuer
    "aud": "AkademiaApp"                       // Audience
  },
  "signature": "..."
}
```

### Format de réponse authentification:

```json
{
  "success": true,
  "message": "Authentification réussie",
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 86400,
  "utilisateur": {
    "idUtilisateur": 123,
    "email": "admin@akademia.cd",
    "nomComplet": "Jean Dupont",
    "role": "Admin",
    "idUniversite": 1
  }
}
```

### Utilisation du token:

```http
GET /api/Etudiant HTTP/1.1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

---

## 📦 PHASE 2: "AUTORISATION & SÉCURITÉ AVANCÉE" (PRIORITÉ MOYENNE)
**⏱️ Durée:** ~1 heure (après Phase 1)  
**💰 Complexité:** Moyenne  
**🎯 Impact:** ⭐⭐⭐⭐ (Très important)

### Ce qui sera implémenté:

```
1. Refresh Tokens
   ├── Table RefreshTokens en base de données
   ├── Génération lors du login
   ├── Endpoint /api/auth/refresh
   ├── Rotation des tokens
   └── Révocation possible

2. Policies d'autorisation avancées
   ├── Politique par rôle (SuperAdmin, Admin, etc.)
   ├── Politique par ressource (propriétaire uniquement)
   ├── Politique par université (accès limité)
   └── Combinaison de politiques

3. Protection granulaire des endpoints
   ├── [Authorize(Roles = "Admin")]
   ├── [Authorize(Policy = "RequireSuperAdmin")]
   ├── [AllowAnonymous] pour endpoints publics
   └── Protection par défaut de tous les endpoints

4. Claims enrichis
   ├── Permissions spécifiques
   ├── IdUniversite pour scoping
   ├── IdSite si applicable
   └── Métadonnées supplémentaires

5. Validation renforcée
   ├── FluentValidation pour règles complexes
   ├── Validation des claims
   └── Validation des refresh tokens
```

### Exemple Refresh Token:

```json
POST /api/auth/refresh
{
  "refreshToken": "abc123..."
}

// Réponse:
{
  "accessToken": "new_token...",
  "refreshToken": "new_refresh_token...",
  "expiresIn": 86400
}
```

---

## 📦 PHASE 3: "SÉCURITÉ ENTERPRISE" (PRIORITÉ BASSE)
**⏱️ Durée:** ~2 heures (après Phase 1+2)  
**💰 Complexité:** Avancée  
**🎯 Impact:** ⭐⭐⭐ (Nice to have)

### Ce qui sera implémenté:

```
1. Rate Limiting
   ├── Limitation par IP
   ├── Limitation par utilisateur
   ├── Protection brute force
   └── Headers de rate limit

2. Audit Trail
   ├── Table AuthentificationLogs
   ├── Historique des connexions
   ├── IP, Device, Date/Heure
   ├── Succès/Échecs
   └── Détection d'anomalies

3. Two-Factor Authentication (2FA)
   ├── Support TOTP (Google Authenticator)
   ├── SMS (optionnel)
   ├── Email verification
   └── Codes de backup

4. Session Management
   ├── Liste des sessions actives
   ├── Déconnexion d'un device spécifique
   ├── Déconnexion de tous les devices
   └── Détection sessions concurrentes

5. API Key Management
   ├── Génération d'API keys
   ├── Rotation automatique
   ├── Scopes et permissions
   └── Révocation

6. IP Whitelisting/Blacklisting
   ├── Restrictions par IP
   ├── Géolocalisation
   └── Blocage automatique
```

---

## 🎯 RECOMMANDATION POUR VOUS

### **Je recommande de commencer par:**

```
┌─────────────────────────────────────────────────────────────┐
│                                                              │
│  ✅ PHASE 1: "JWT BASIQUE"                                  │
│                                                              │
│  Pourquoi?                                                   │
│  1. Votre API est actuellement sans protection              │
│  2. JWT est le standard de l'industrie                      │
│  3. Impact immédiat sur la sécurité                         │
│  4. Base pour les phases suivantes                          │
│  5. Temps raisonnable (45 min)                              │
│                                                              │
│  Ensuite:                                                    │
│  - Phase 2 dans quelques jours (quand JWT validé)          │
│  - Phase 3 seulement si besoins enterprise                  │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

---

## 📋 DÉTAILS PHASE 1: "JWT BASIQUE"

### **Étapes d'implémentation:**

#### **1. Installation (5 min)**
```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package System.IdentityModel.Tokens.Jwt
```

#### **2. Configuration appsettings.json (5 min)**
```json
{
  "Jwt": {
    "SecretKey": "VotreCleSecreteTresLongueEtSecurisee123456789!",
    "Issuer": "AkademiaAPI",
    "Audience": "AkademiaApp",
    "AccessTokenExpirationMinutes": 1440,
    "RefreshTokenExpirationDays": 7
  }
}
```

#### **3. Création JwtService (15 min)**
```csharp
public interface IJwtService
{
    string GenerateAccessToken(Utilisateur utilisateur);
    ClaimsPrincipal? ValidateToken(string token);
    int? GetUserIdFromToken(string token);
}

public class JwtService : IJwtService
{
    public string GenerateAccessToken(Utilisateur utilisateur)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, utilisateur.IdUtilisateur.ToString()),
            new Claim(ClaimTypes.Email, utilisateur.Email),
            new Claim(ClaimTypes.Role, utilisateur.Role.Nom),
            new Claim(ClaimTypes.Name, utilisateur.NomComplet),
            new Claim("IdUniversite", utilisateur.IdUniversite.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
```

#### **4. Configuration Program.cs (10 min)**
```csharp
// Ajouter l'authentification JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!))
        };
    });

// Dans le pipeline
app.UseAuthentication();  // AVANT UseAuthorization()
app.UseAuthorization();
```

#### **5. Modification UtilisateurController (10 min)**
```csharp
// Retourner le JWT après authentification
return Ok(new
{
    success = true,
    accessToken = _jwtService.GenerateAccessToken(utilisateur),
    tokenType = "Bearer",
    expiresIn = 86400,
    utilisateur = new { ... }
});
```

#### **6. Protection des endpoints (5 min)**
```csharp
// Sur les controllers ou actions
[Authorize]  // Nécessite un token valide
public class EtudiantController : ControllerBase { }

[Authorize(Roles = "Admin,Super-Admin")]  // Seulement Admin/Super-Admin
public async Task<IActionResult> DeleteEtudiant(int id) { }

[AllowAnonymous]  // Public (pas de token requis)
public async Task<IActionResult> GetPublicInfo() { }
```

---

## 🎨 COMPARAISON AVANT/APRÈS

### **AVANT (Actuel):**
```http
POST /api/Utilisateur/authentifier
{
  "emailOuTelephone": "admin@akademia.cd",
  "motDePasse": "password123"
}

// Réponse:
{
  "idUtilisateur": 123,
  "email": "admin@akademia.cd",
  "nomUtilisateur": "Admin",
  "role": { "nom": "Admin" },
  // ... tout l'objet utilisateur
}

// Problème: Aucun token, API non protégée
```

### **APRÈS (Avec JWT):**
```http
POST /api/Utilisateur/authentifier
{
  "emailOuTelephone": "admin@akademia.cd",
  "motDePasse": "password123"
}

// Réponse:
{
  "success": true,
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 86400,
  "utilisateur": {
    "idUtilisateur": 123,
    "email": "admin@akademia.cd",
    "nomComplet": "Admin User",
    "role": "Admin"
  }
}

// Utilisation:
GET /api/Etudiant
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

// ✅ API protégée, token validé automatiquement
```

---

## 🔒 NIVEAUX DE PROTECTION

### **Niveau 1: Authentification requise**
```csharp
[Authorize]  // N'importe quel utilisateur authentifié
public class EtudiantController : ControllerBase { }
```

### **Niveau 2: Rôle spécifique requis**
```csharp
[Authorize(Roles = "Admin")]  // Seulement Admin
public async Task<IActionResult> DeleteEtudiant(int id) { }

[Authorize(Roles = "Admin,Super-Admin")]  // Admin OU Super-Admin
public async Task<IActionResult> ManageUtilisateurs() { }
```

### **Niveau 3: Politique personnalisée**
```csharp
[Authorize(Policy = "RequireSuperAdmin")]
public async Task<IActionResult> CriticalOperation() { }

[Authorize(Policy = "SameUniversity")]  // Même université que la ressource
public async Task<IActionResult> GetEtudiantsUniversite(int idUniversite) { }
```

### **Niveau 4: Public (pas de protection)**
```csharp
[AllowAnonymous]  // Accessible sans token
public async Task<IActionResult> GetPublicInfo() { }
```

---

## 📊 AVANTAGES DE JWT

### **Sécurité:**
- ✅ Token signé cryptographiquement (impossible à falsifier)
- ✅ Expiration automatique
- ✅ Stateless (pas de stockage serveur)
- ✅ Claims vérifiables

### **Performance:**
- ✅ Pas de requête DB pour valider (token auto-contenu)
- ✅ Cache du côté client
- ✅ Minimal overhead

### **Scalabilité:**
- ✅ Fonctionne avec load balancing
- ✅ Pas de session serveur
- ✅ Microservices ready

### **Expérience développeur:**
- ✅ Standard de l'industrie
- ✅ Support natif dans .NET
- ✅ Librairies client disponibles partout

---

## 🎯 PLAN DE PROTECTION DES ENDPOINTS

### **Endpoints à protéger (exemples):**

```csharp
// ❌ ACTUELLEMENT: Tout est public
// ✅ APRÈS JWT: Protection par rôle

// PUBLIC (pas de token requis)
[AllowAnonymous]
POST /api/Utilisateur/authentifier        // Login
GET  /health                               // Health checks
GET  /swagger                              // Documentation

// AUTHENTIFIÉ (n'importe quel utilisateur)
[Authorize]
GET  /api/Utilisateur/profile             // Mon profil
POST /api/Utilisateur/changer_mot_de_passe // Mon mot de passe

// ETUDIANT
[Authorize(Roles = "Etudiant")]
GET  /api/Etudiant/mes-notes              // Mes notes
GET  /api/Etudiant/mes-presences          // Mes présences

// ENSEIGNANT
[Authorize(Roles = "Enseignant")]
POST /api/Presence                         // Marquer présence
POST /api/Note                             // Saisir note

// ADMIN
[Authorize(Roles = "Admin,Super-Admin")]
POST /api/Etudiant                         // Créer étudiant
PUT  /api/Etudiant/{id}                   // Modifier étudiant
DELETE /api/Etudiant/{id}                 // Supprimer étudiant

// SUPER-ADMIN UNIQUEMENT
[Authorize(Roles = "Super-Admin")]
POST /api/Universite                       // Créer université
DELETE /api/Utilisateur/{id}              // Supprimer utilisateur
```

---

## 📋 DÉTAILS PHASE 2: "AUTORISATION AVANCÉE"

### Ce qui sera implémenté:

```
1. Refresh Tokens
   ├── Modèle RefreshToken
   ├── Repository RefreshTokenRepository
   ├── Migration database
   ├── Endpoint POST /api/auth/refresh
   └── Endpoint POST /api/auth/logout

2. Policies personnalisées
   ├── RequireSuperAdmin
   ├── RequireAdmin
   ├── SameUniversity (accès limité à sa propre université)
   ├── ResourceOwner (accès à ses propres ressources)
   └── Configuration dans Program.cs

3. Authorization Handlers
   ├── SameUniversityHandler
   ├── ResourceOwnerHandler
   └── Logique de vérification

4. Enrichissement des claims
   ├── Permissions granulaires
   ├── Métadonnées utilisateur
   └── Contexte d'exécution

5. Endpoints de gestion des tokens
   ├── Liste de mes sessions actives
   ├── Révocation d'un token
   └── Révocation de tous les tokens
```

---

## 📋 DÉTAILS PHASE 3: "SÉCURITÉ ENTERPRISE"

### Ce qui sera implémenté:

```
1. Rate Limiting
   ├── AspNetCoreRateLimit package
   ├── Limite par IP (ex: 100 req/min)
   ├── Limite par user (ex: 1000 req/min)
   ├── Limite par endpoint (ex: 10 login/min)
   └── Configuration dans appsettings.json

2. Audit Trail complet
   ├── Table AuthentificationLogs
   ├── Table ActivityLogs
   ├── Logging de toutes les actions sensibles
   ├── Rétention configurable
   └── Rapports de sécurité

3. Two-Factor Authentication
   ├── Table UserSecuritySettings
   ├── TOTP avec QR code
   ├── Codes de backup
   ├── Endpoints d'activation/désactivation
   └── Vérification lors du login

4. Session Management avancé
   ├── Table UserSessions
   ├── Device fingerprinting
   ├── Géolocalisation
   ├── Détection de connexions suspectes
   └── Dashboard de sécurité

5. Password Policies
   ├── Longueur minimale configurable
   ├── Complexité (majuscule, chiffre, symbole)
   ├── Historique (pas de réutilisation)
   ├── Expiration périodique
   └── Dictionnaire de mots de passe interdits

6. Encryption at rest
   ├── Données sensibles chiffrées en DB
   ├── Clés de chiffrement dans Azure Key Vault
   └── Rotation des clés
```

---

## ❓ QUESTION POUR VOUS

**Par quelle phase voulez-vous commencer ?**

### **Option A: PHASE 1 uniquement** ⭐ RECOMMANDÉ
- ⏱️ 45 minutes
- ✅ JWT implémenté
- ✅ Protection basique des endpoints
- ✅ Production ready
- 💡 **Dites: "Phase 1"**

### **Option B: PHASE 1 + 2**
- ⏱️ 1h45 au total
- ✅ Tout de la Phase 1
- ✅ + Refresh Tokens
- ✅ + Autorisation avancée
- ✅ + Policies personnalisées
- 💡 **Dites: "Phase 1 et 2"**

### **Option C: Les 3 phases**
- ⏱️ 3h45+ au total
- ✅ Solution enterprise complète
- ✅ 2FA, Rate limiting, Audit complet
- 💡 **Dites: "Toutes les phases"**

---

## 🎨 EXEMPLE D'UTILISATION JWT

### **Backend (après implémentation):**
```csharp
[Authorize(Roles = "Admin")]
[HttpGet]
public async Task<ActionResult<IEnumerable<Etudiant>>> GetEtudiants()
{
    // Récupérer l'utilisateur courant depuis le token
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
    
    // Logique métier...
}
```

### **Frontend (JavaScript):**
```javascript
// 1. Login
const response = await fetch('https://api.akademia.cd/api/Utilisateur/authentifier', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    emailOuTelephone: 'admin@akademia.cd',
    motDePasse: 'password123'
  })
});

const data = await response.json();
const token = data.accessToken;

// Stocker le token
localStorage.setItem('accessToken', token);

// 2. Utiliser le token pour les requêtes
const etudiants = await fetch('https://api.akademia.cd/api/Etudiant', {
  headers: {
    'Authorization': `Bearer ${token}`
  }
});
```

---

## 🔐 SÉCURITÉ DE LA CLÉ SECRÈTE

### **⚠️ IMPORTANT:**

La clé secrète JWT est **CRITIQUE**. Elle ne doit JAMAIS être:
- ❌ Commitée dans Git
- ❌ Partagée publiquement
- ❌ Stockée en clair en production

### **✅ Bonnes pratiques:**

1. **Développement:** Clé dans `appsettings.Development.json`
2. **Production:** Variables d'environnement ou Azure Key Vault
3. **Longueur:** Minimum 256 bits (32 caractères)
4. **Complexité:** Lettres, chiffres, symboles
5. **Rotation:** Changer régulièrement (tous les 3-6 mois)

---

## 📞 PROCHAINES ÉTAPES

**Dites-moi quelle phase vous voulez implémenter:**

```
"Phase 1"           ← JWT basique (45 min) ⭐ RECOMMANDÉ
"Phase 1 et 2"      ← JWT + Refresh + Policies (1h45)
"Toutes les phases" ← Solution complète (3h45+)
```

**Et je démarre l'implémentation immédiatement ! 🚀**

---

_Document créé le 11 Octobre 2025_

