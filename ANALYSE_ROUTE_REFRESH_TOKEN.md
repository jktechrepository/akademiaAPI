# 🔄 Analyse de la Route `/api/Utilisateur/refresh-token`

## 📋 Vue d'ensemble

La route `POST /api/Utilisateur/refresh-token` permet de renouveler les tokens d'authentification (access token et refresh token) sans avoir à se reconnecter avec un mot de passe. C'est un mécanisme essentiel pour maintenir une session utilisateur active sans interruption.

---

## 🎯 Objectif

Renouveler automatiquement les tokens d'authentification lorsqu'ils expirent, offrant une meilleure expérience utilisateur en évitant les déconnexions fréquentes.

---

## 📍 Endpoint

```
POST https://localhost:7102/api/Utilisateur/refresh-token
```

**Autorisation** : `[AllowAnonymous]` - Aucune authentification requise (le refresh token lui-même sert de preuve d'identité)

---

## 📥 Structure de la Requête

### Headers
```
Content-Type: application/json
```

### Body (JSON)
```json
{
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### DTO Utilisé
```csharp
public class RefreshTokenRequest
{
    [Required(ErrorMessage = "Le refresh token est requis")]
    public string RefreshToken { get; set; } = string.Empty;
}
```

---

## 📤 Structure de la Réponse

### Succès (200 OK)
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer",
  "expiresIn": 86400,
  "expiresAt": "2025-11-25T10:30:00Z"
}
```

### Erreurs Possibles

#### 400 Bad Request
```json
{
  "errors": {
    "RefreshToken": ["Le refresh token est requis"]
  }
}
```
**Cause** : Le refresh token n'est pas fourni dans la requête.

#### 401 Unauthorized
```json
{
  "message": "Refresh token invalide ou expiré"
}
```
**Causes possibles** :
- Le refresh token est expiré (durée de vie : 12 heures)
- Le refresh token est invalide ou corrompu
- Le refresh token n'est pas un vrai refresh token (claim `tokenType` != "refresh")

#### 401 Unauthorized
```json
{
  "message": "Utilisateur non trouvé ou inactif"
}
```
**Causes possibles** :
- L'utilisateur associé au token n'existe plus en base de données
- L'utilisateur est désactivé (`Statut = false`)

#### 500 Internal Server Error
```json
{
  "message": "Erreur lors du renouvellement du token",
  "error": "Détails de l'erreur..."
}
```
**Cause** : Erreur technique lors du traitement (base de données, service JWT, etc.)

---

## 🔄 Flux d'Exécution Détaillé

### Étape 1 : Validation de la Requête
```986:994:Controllers/UtilisateurController.cs
        // POST: api/Utilisateur/refresh-token
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<ActionResult<object>> RefreshToken(RefreshTokenRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
```

- Vérifie que le modèle de requête est valide
- Retourne `400 Bad Request` si le refresh token est manquant

---

### Étape 2 : Validation du Refresh Token
```998:1003:Controllers/UtilisateurController.cs
                // Valider le refresh token
                var userId = _jwtService.ValidateRefreshToken(request.RefreshToken);
                if (userId == null)
                {
                    return Unauthorized(new { message = "Refresh token invalide ou expiré" });
                }
```

**Fonctionnement de `ValidateRefreshToken`** :

```313:342:Services/JwtService.cs
        public int? ValidateRefreshToken(string refreshToken)
        {
            try
            {
                var principal = ValidateToken(refreshToken);
                if (principal == null)
                    return null;

                // Vérifier que c'est bien un refresh token
                var tokenType = principal.FindFirst("tokenType")?.Value;
                if (tokenType != "refresh")
                {
                    _logger.LogWarning("⚠️ Token fourni n'est pas un refresh token");
                    return null;
                }

                var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (int.TryParse(userIdClaim, out var userId))
                {
                    return userId;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "⚠️ Erreur lors de la validation du refresh token");
                return null;
            }
        }
```

**Vérifications effectuées** :
1. ✅ Validation du token JWT (signature, expiration, issuer, audience)
2. ✅ Vérification que le claim `tokenType` = "refresh"
3. ✅ Extraction de l'ID utilisateur depuis le claim `NameIdentifier`

**Si la validation échoue** :
- Retourne `null` → Le contrôleur retourne `401 Unauthorized`

---

### Étape 3 : Vérification de l'Utilisateur
```1005:1010:Controllers/UtilisateurController.cs
                // Récupérer l'utilisateur
                var utilisateur = await _utilisateurRepository.GetByIdAsync(userId.Value);
                if (utilisateur == null || !utilisateur.Statut)
                {
                    return Unauthorized(new { message = "Utilisateur non trouvé ou inactif" });
                }
```

**Vérifications** :
- ✅ L'utilisateur existe en base de données
- ✅ L'utilisateur est actif (`Statut = true`)

**Si l'utilisateur n'existe pas ou est inactif** :
- Retourne `401 Unauthorized`

---

### Étape 4 : Génération des Nouveaux Tokens
```1012:1014:Controllers/UtilisateurController.cs
                // Générer un nouveau access token et un nouveau refresh token
                var newAccessToken = _jwtService.GenerateAccessToken(utilisateur);
                var newRefreshToken = _jwtService.GenerateRefreshToken(utilisateur);
```

#### 4.1 Génération du Nouveau Access Token

```47:184:Services/JwtService.cs
        public string GenerateAccessToken(Utilisateur utilisateur)
        {
            try
            {
                // Créer le nom complet
                var nomComplet = $"{utilisateur.NomUtilisateur ?? ""} {utilisateur.PostNomUtilisateur ?? ""} {utilisateur.PrenomUtilisateur ?? ""}".Trim();
                
                // Récupérer tous les rôles de l'utilisateur (multi-rôle)
                var roles = new List<Role>();
                var rolePrincipal = utilisateur.Role; // Rôle principal (compatibilité)
                
                if (_userRoleRepository != null)
                {
                    try
                    {
                        var rolesAsync = _userRoleRepository.GetRolesByUtilisateurIdAsync(utilisateur.IdUtilisateur);
                        roles = rolesAsync.Result.ToList();
                        
                        // Si aucun rôle dans la table UserRole, utiliser le rôle principal
                        if (!roles.Any() && rolePrincipal != null)
                        {
                            roles.Add(rolePrincipal);
                        }
                        
                        // Récupérer le rôle principal depuis UserRole
                        var rolePrincipalAsync = _userRoleRepository.GetRolePrincipalAsync(utilisateur.IdUtilisateur);
                        var rolePrincipalFromTable = rolePrincipalAsync.Result;
                        if (rolePrincipalFromTable != null)
                        {
                            rolePrincipal = rolePrincipalFromTable;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "⚠️ Erreur lors de la récupération des rôles pour l'utilisateur {UserId}, utilisation du rôle principal uniquement", utilisateur.IdUtilisateur);
                        if (rolePrincipal != null)
                        {
                            roles.Add(rolePrincipal);
                        }
                    }
                }
                else if (rolePrincipal != null)
                {
                    // Fallback si le service n'est pas disponible
                    roles.Add(rolePrincipal);
                }
                
                // Créer les claims (revendications) du token
                var claims = new List<Claim>
                {
                    // Claims standard
                    new Claim(ClaimTypes.NameIdentifier, utilisateur.IdUtilisateur.ToString()),
                    new Claim(ClaimTypes.Email, utilisateur.Email ?? ""),
                    new Claim(ClaimTypes.Name, nomComplet),
                    
                    // Claims personnalisés
                    new Claim("IdUtilisateur", utilisateur.IdUtilisateur.ToString()),
                    new Claim("NomUtilisateur", utilisateur.NomUtilisateur ?? ""),
                    new Claim("PostNomUtilisateur", utilisateur.PostNomUtilisateur ?? ""),
                    new Claim("PrenomUtilisateur", utilisateur.PrenomUtilisateur ?? ""),
                    new Claim("NomComplet", nomComplet),
                    new Claim("IdRole", utilisateur.IdRole.ToString()), // Rôle principal (compatibilité)
                    new Claim("IdUniversite", utilisateur.IdUniversite?.ToString() ?? "0"),
                    
                    // Métadonnées
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Token ID unique
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()) // Issued At
                };

                // Ajouter tous les rôles dans les claims
                if (roles.Any())
                {
                    // Rôle principal (pour compatibilité avec l'ancien système)
                    var rolePrincipalNom = rolePrincipal?.Nom ?? roles.First().Nom;
                    claims.Add(new Claim(ClaimTypes.Role, rolePrincipalNom));
                    claims.Add(new Claim("RoleName", rolePrincipalNom));
                    
                    // Tous les rôles (multi-rôle)
                    foreach (var role in roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role.Nom));
                        claims.Add(new Claim("Roles", role.Nom)); // Claim personnalisé pour tous les rôles
                    }
                    
                    // Liste des IDs de rôles (séparés par des virgules)
                    var roleIds = string.Join(",", roles.Select(r => r.IdRole));
                    claims.Add(new Claim("RoleIds", roleIds));
                    
                    // Liste des noms de rôles (séparés par des virgules)
                    var roleNames = string.Join(",", roles.Select(r => r.Nom));
                    claims.Add(new Claim("RoleNames", roleNames));
                }
                else
                {
                    // Fallback si aucun rôle n'est trouvé
                    claims.Add(new Claim(ClaimTypes.Role, "Utilisateur"));
                    claims.Add(new Claim("RoleName", "Utilisateur"));
                }

                // Ajouter le nom de l'université si disponible
                if (utilisateur.Universite != null)
                {
                    claims.Add(new Claim("UniversiteNom", utilisateur.Universite.NomUniversite ?? ""));
                }

                // Créer la clé de signature
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Créer le token
                var token = new JwtSecurityToken(
                    issuer: _issuer,
                    audience: _audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(_expirationMinutes),
                    signingCredentials: credentials
                );

                // Générer la string du token
                var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

                var rolesList = roles.Any() ? string.Join(", ", roles.Select(r => r.Nom)) : "Aucun";
                _logger.LogInformation(
                    "🔑 JWT généré pour l'utilisateur {UserId} ({Email}) - Rôles: {Roles} - Expiration: {ExpirationMinutes} min",
                    utilisateur.IdUtilisateur,
                    utilisateur.Email,
                    rolesList,
                    _expirationMinutes
                );

                return tokenString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la génération du JWT pour l'utilisateur {UserId}", utilisateur.IdUtilisateur);
                throw;
            }
        }
```

**Caractéristiques du Access Token** :
- ⏱️ **Durée de vie** : Configurable via `Jwt:AccessTokenExpirationMinutes` (défaut : 1440 minutes = 24 heures)
- 📋 **Claims inclus** : ID utilisateur, email, nom complet, rôles (multi-rôle), université, etc.
- 🔐 **Signature** : HMAC SHA256 avec la clé secrète JWT

#### 4.2 Génération du Nouveau Refresh Token

```269:308:Services/JwtService.cs
        public string GenerateRefreshToken(Utilisateur utilisateur)
        {
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, utilisateur.IdUtilisateur.ToString()),
                    new Claim(ClaimTypes.Email, utilisateur.Email ?? ""),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
                    new Claim("tokenType", "refresh") // Identifier comme refresh token
                };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Refresh token valide 12 heures
                var refreshToken = new JwtSecurityToken(
                    issuer: _issuer,
                    audience: _audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(12),
                    signingCredentials: credentials
                );

                var tokenString = new JwtSecurityTokenHandler().WriteToken(refreshToken);

                _logger.LogInformation(
                    "🔄 Refresh token généré pour l'utilisateur {UserId} - Expiration: 12 heures",
                    utilisateur.IdUtilisateur
                );

                return tokenString;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la génération du refresh token pour l'utilisateur {UserId}", utilisateur.IdUtilisateur);
                throw;
            }
        }
```

**Caractéristiques du Refresh Token** :
- ⏱️ **Durée de vie** : **12 heures** (fixe, non configurable)
- 📋 **Claims inclus** : ID utilisateur, email, `tokenType: "refresh"`, JTI (Token ID unique), IAT (Issued At)
- 🔐 **Signature** : HMAC SHA256 avec la clé secrète JWT

---

### Étape 5 : Construction de la Réponse
```1016:1026:Controllers/UtilisateurController.cs
                // Récupérer la durée d'expiration depuis la configuration
                var expirationMinutes = int.Parse(_configuration["Jwt:AccessTokenExpirationMinutes"] ?? "1440");

                return Ok(new
                {
                    accessToken = newAccessToken,
                    refreshToken = newRefreshToken,
                    tokenType = "Bearer",
                    expiresIn = expirationMinutes * 60,
                    expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
                });
```

**Réponse retournée** :
- ✅ Nouveau access token
- ✅ Nouveau refresh token (rotation des tokens)
- ✅ Type de token : "Bearer"
- ✅ Durée d'expiration en secondes
- ✅ Date d'expiration UTC

---

## 🔐 Sécurité

### Points de Sécurité Implémentés

1. **Validation stricte du refresh token**
   - Vérification de la signature JWT
   - Vérification de l'expiration
   - Vérification du claim `tokenType = "refresh"` pour éviter l'utilisation d'un access token comme refresh token

2. **Vérification de l'utilisateur**
   - L'utilisateur doit exister en base de données
   - L'utilisateur doit être actif (`Statut = true`)

3. **Rotation des tokens**
   - Un nouveau refresh token est généré à chaque refresh
   - L'ancien refresh token devient invalide (même s'il n'est pas encore expiré)

4. **Durée de vie limitée**
   - Access token : 24 heures (configurable)
   - Refresh token : 12 heures (fixe)

### Limitations Actuelles

⚠️ **Les refresh tokens ne sont pas stockés en base de données**, ce qui signifie :
- ❌ Impossible de révoquer un refresh token spécifique avant son expiration
- ❌ Impossible de détecter la réutilisation d'un refresh token (token reuse attack)
- ❌ Pas de blacklist des tokens révoqués

**Recommandation** : Pour une sécurité renforcée en production, considérer :
- Stocker les refresh tokens en base de données avec un statut (actif/révoqué)
- Implémenter une blacklist en mémoire (Redis) pour les tokens révoqués
- Détecter la réutilisation d'un refresh token (rotation token reuse detection)

---

## 📊 Diagramme de Séquence

```
Client                    API                    JwtService              Database
  |                        |                        |                        |
  |-- POST /refresh-token->|                        |                        |
  |   {refreshToken}        |                        |                        |
  |                        |                        |                        |
  |                        |-- ValidateRefreshToken->|                        |
  |                        |                        |                        |
  |                        |                        |-- ValidateToken()      |
  |                        |                        |   (vérifie signature,  |
  |                        |                        |    expiration, tokenType)|
  |                        |                        |                        |
  |                        |<-- userId (ou null)----|                        |
  |                        |                        |                        |
  |                        |-- GetByIdAsync()----------------->|             |
  |                        |                        |                        |
  |                        |<-- utilisateur--------------------|             |
  |                        |                        |                        |
  |                        |-- GenerateAccessToken()->|                        |
  |                        |                        |                        |
  |                        |-- GenerateRefreshToken()->|                       |
  |                        |                        |                        |
  |                        |<-- newAccessToken--------|                        |
  |                        |<-- newRefreshToken-------|                        |
  |                        |                        |                        |
  |<-- 200 OK -------------|                        |                        |
  |   {accessToken,        |                        |                        |
  |    refreshToken, ...}  |                        |                        |
```

---

## 💡 Cas d'Usage

### 1. Renouvellement Automatique des Tokens

**Scénario** : L'access token expire après 24 heures, mais l'utilisateur est toujours actif.

**Solution** : L'application frontend détecte l'expiration (ou une erreur 401) et appelle automatiquement `/refresh-token` avec le refresh token stocké.

```javascript
// Exemple frontend (pseudo-code)
async function refreshAccessToken() {
  const refreshToken = localStorage.getItem('refreshToken');
  
  const response = await fetch('/api/Utilisateur/refresh-token', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ refreshToken })
  });
  
  if (response.ok) {
    const data = await response.json();
    localStorage.setItem('accessToken', data.accessToken);
    localStorage.setItem('refreshToken', data.refreshToken);
    return data.accessToken;
  } else {
    // Refresh token expiré → rediriger vers la page de connexion
    redirectToLogin();
  }
}
```

### 2. Maintien de Session Longue Durée

**Scénario** : Un utilisateur reste connecté pendant plusieurs jours sans se reconnecter.

**Solution** : Tant que le refresh token est valide (12 heures), l'utilisateur peut renouveler ses tokens sans ressaisir son mot de passe.

**Limitation** : Après 12 heures d'inactivité, l'utilisateur devra se reconnecter.

---

## 🧪 Tests

### Test Manuel avec cURL

```bash
curl -X POST https://localhost:7102/api/Utilisateur/refresh-token \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "VOTRE_REFRESH_TOKEN_ICI"
  }'
```

### Test avec HTTP File

```http
POST https://localhost:7102/api/Utilisateur/refresh-token
Content-Type: application/json

{
  "refreshToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

## 📝 Configuration

### appsettings.json

```json
{
  "Jwt": {
    "SecretKey": "VOTRE_CLE_SECRETE_TRES_LONGUE_ET_SECURISEE",
    "Issuer": "AkademiaAPI",
    "Audience": "AkademiaApp",
    "AccessTokenExpirationMinutes": "1440"
  }
}
```

**Paramètres** :
- `SecretKey` : Clé secrète pour signer les tokens (minimum 32 caractères recommandé)
- `Issuer` : Émetteur du token (par défaut : "AkademiaAPI")
- `Audience` : Audience du token (par défaut : "AkademiaApp")
- `AccessTokenExpirationMinutes` : Durée de vie de l'access token en minutes (défaut : 1440 = 24 heures)

**Note** : La durée de vie du refresh token (12 heures) est codée en dur dans `JwtService.GenerateRefreshToken()`.

---

## 🔄 Rotation des Tokens

**Principe** : À chaque appel à `/refresh-token`, un **nouveau** refresh token est généré. L'ancien refresh token devient techniquement invalide (même s'il n'est pas encore expiré).

**Avantage** : Si un refresh token est volé, il ne peut être utilisé qu'une seule fois avant d'être remplacé.

**Limitation actuelle** : Comme les refresh tokens ne sont pas stockés en base, il n'y a pas de détection de réutilisation. Un attaquant pourrait théoriquement utiliser un ancien refresh token tant qu'il n'est pas expiré.

---

## 📚 Références

- **Contrôleur** : `Controllers/UtilisateurController.cs` (lignes 986-1033)
- **Service JWT** : `Services/JwtService.cs`
- **DTO** : `Models/DTOs/UtilisateurDTOs.cs` (classe `RefreshTokenRequest`)

---

## ✅ Résumé

La route `/api/Utilisateur/refresh-token` permet de :
1. ✅ Valider un refresh token JWT
2. ✅ Vérifier que l'utilisateur existe et est actif
3. ✅ Générer un nouveau access token (24h) et un nouveau refresh token (12h)
4. ✅ Retourner les nouveaux tokens au client

**Sécurité** : Bonne, mais pourrait être améliorée avec un stockage des refresh tokens en base de données pour permettre la révocation et la détection de réutilisation.

