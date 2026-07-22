# 🔐 Vérification des Mots de Passe par Défaut

**Date:** 2025  
**Objectif:** Documenter tous les mots de passe par défaut utilisés dans le système

---

## 📋 Résumé des Mots de Passe par Défaut

| Type d'Utilisateur | Mot de Passe | Fichier | Ligne | Notes |
|-------------------|--------------|---------|-------|-------|
| **Admin Université** | `"Admin"` | `Services/UniversiteService.cs` | 144 | ✅ Créé automatiquement lors de la création d'une université |
| **Étudiant** | `"123456"` | `Services/InscriptionService.cs` | 350 | ✅ Créé automatiquement lors de l'inscription |
| **Enseignant** | `"123456"` | `Services/EnseignantService.cs` | 130 | ✅ Créé automatiquement lors de la création d'un enseignant |
| **Utilisateur (création manuelle)** | `"123456"` | `Services/UtilisateurService.cs` | 206 | ✅ Création manuelle via API |
| **Reset Password** | `"Password123!"` | `Services/UtilisateurService.cs` | 480 | ✅ Réinitialisation de mot de passe |
| **Agent** | `"Agent{Matricule}!"` | `Controllers/AgentController.cs` | 644 | ✅ Format dynamique basé sur le matricule |

---

## 🔍 Détails par Type

### 1. **Admin Université** (Création Automatique)

**Fichier:** `Services/UniversiteService.cs`  
**Ligne:** 144

```csharp
string motDePasseParDefaut = "Admin123";
```

**Contexte:**
- Créé automatiquement lors de la création d'une nouvelle université
- Hashé avec BCrypt avant stockage
- `DoitChangerMotDePasse = true` (changement forcé à la première connexion)

**Code complet:**
```144:156:Services/UniversiteService.cs
string motDePasseParDefaut = "Admin123";

// Créer l'utilisateur Admin par défaut
var adminUser = new Utilisateur
{
    // ... autres champs ...
    MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut),
    DoitChangerMotDePasse = true, // ✨ FORCER le changement de mot de passe
    // ...
};
```

**Réponse API:**
```json
{
  "adminUser": {
    "motDePasse": "Admin123"  // ⚠️ Retourné en clair dans la réponse
  }
}
```

**⚠️ Note:** Le mot de passe est retourné en clair dans la réponse API (ligne 113 du Controller), mais c'est intentionnel pour permettre à l'administrateur de le communiquer.

---

### 2. **Étudiant** (Création Automatique)

**Fichier:** `Services/InscriptionService.cs`  
**Ligne:** 350

```csharp
string motDePasseParDefaut = "123456";
```

**Contexte:**
- Créé automatiquement lors de l'inscription d'un nouvel étudiant
- Hashé avec BCrypt avant stockage
- Envoyé par email de bienvenue

---

### 3. **Enseignant** (Création Automatique)

**Fichier:** `Services/EnseignantService.cs`  
**Ligne:** 130

```csharp
string motDePasseParDefaut = "123456";
```

**Contexte:**
- Créé automatiquement lors de la création d'un enseignant
- Hashé avec BCrypt avant stockage
- Envoyé par email de bienvenue

---

### 4. **Utilisateur** (Création Manuelle)

**Fichier:** `Services/UtilisateurService.cs`  
**Ligne:** 206

```csharp
string motDePasseParDefaut = "123456"; // Mot de passe par défaut
```

**Contexte:**
- Utilisé lors de la création manuelle d'un utilisateur via l'API
- Peut être remplacé si fourni dans la requête

---

### 5. **Reset Password**

**Fichier:** `Services/UtilisateurService.cs`  
**Ligne:** 480

```csharp
var motDePasseParDefaut = "Password123!";
```

**Contexte:**
- Utilisé lors de la réinitialisation de mot de passe
- Plus complexe que les autres (contient majuscule, minuscule, chiffre, caractère spécial)

---

### 6. **Agent** (Création)

**Fichier:** `Controllers/AgentController.cs`  
**Ligne:** 644

```csharp
var motDePasse = defaultPassword ?? $"Agent{agent.Matricule}!";
```

**Contexte:**
- Format dynamique basé sur le matricule de l'agent
- Exemple: Si matricule = "AG001", mot de passe = `"AgentAG001!"`
- Peut être personnalisé via le paramètre `defaultPassword`

---

## 🔒 Sécurité

### ✅ Points Positifs

1. **Hashage:** Tous les mots de passe sont hashés avec BCrypt avant stockage
2. **Changement forcé:** Pour les admins université, `DoitChangerMotDePasse = true`
3. **Email:** Les mots de passe sont envoyés par email (sauf si email non fourni)

### ⚠️ Points d'Attention

1. **Mots de passe faibles:** 
   - `"Admin123"` - Prévisible
   - `"123456"` - Très faible (top 10 des pires mots de passe)
   - `"Password123!"` - Mieux mais encore prévisible

2. **Retour en clair:** Le mot de passe admin est retourné en clair dans la réponse API

3. **Pas de changement forcé:** Pour étudiants/enseignants, le changement n'est pas forcé (mais recommandé)

---

## 📧 Configuration Email (appsettings.json)

**Fichier:** `appsettings.json`  
**Ligne:** 83

```json
"EmailSettings": {
  "SmtpServer": "smtp.gmail.com",
  "Port": 587,
  "SenderEmail": "kansaakademia@gmail.com",
  "Password": "yiguqkqkgovpxuvr",  // ⚠️ Mot de passe SMTP (pas pour les utilisateurs)
  "SenderName": "Akademia Platform"
}
```

**⚠️ Important:** Ce mot de passe est pour l'authentification SMTP (envoi d'emails), **PAS** pour les utilisateurs de l'application.

---

## 🔄 Flux de Création Admin Université

```
1. POST /api/Universite
   ↓
2. UniversiteService.CreateAsync()
   ↓
3. CreateDefaultAdminUserAsync()
   ↓
4. motDePasseParDefaut = "Admin123"  ← ICI
   ↓
5. BCrypt.HashPassword("Admin123")
   ↓
6. Stockage dans BDD (hashé)
   ↓
7. Envoi email avec "Admin123" (en clair)
   ↓
8. Retour API avec "Admin123" (en clair)
```

---

## 💡 Recommandations

### 1. **Centraliser la Configuration**

Créer une configuration dans `appsettings.json`:

```json
"DefaultPasswords": {
  "AdminUniversite": "Admin123",
  "Etudiant": "123456",
  "Enseignant": "123456",
  "Utilisateur": "123456"
}
```

### 2. **Générer des Mots de Passe Aléatoires**

```csharp
private string GenerateSecurePassword(int length = 12)
{
    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
    var random = new Random();
    return new string(Enumerable.Repeat(chars, length)
        .Select(s => s[random.Next(s.Length)]).ToArray());
}
```

### 3. **Forcer le Changement pour Tous**

```csharp
DoitChangerMotDePasse = true  // Pour tous les types d'utilisateurs
```

### 4. **Ne Pas Retourner le Mot de Passe en Clair**

```csharp
// ❌ Actuel
"motDePasse": "Admin123"

// ✅ Recommandé
"motDePasse": null  // Ou ne pas inclure dans la réponse
// Envoyer uniquement par email
```

---

## 🧪 Tests

Pour vérifier le mot de passe utilisé:

1. **Créer une université:**
```bash
POST /api/Universite
{
  "nomUniversite": "Test University",
  "emailContact": "admin@test.cd"
}
```

2. **Vérifier la réponse:**
```json
{
  "adminUser": {
    "motDePasse": "Admin123"  // ← Vérifier ici
  }
}
```

3. **Tester la connexion:**
```bash
POST /api/Utilisateur/Authentifier
{
  "email": "admin@test.cd",
  "motDePasse": "Admin123"
}
```

---

## 📝 Conclusion

**Mot de passe utilisé pour Admin Université:** `"Admin"`

- ✅ Hashé avec BCrypt avant stockage
- ✅ Changement forcé à la première connexion
- ✅ Envoyé par email de bienvenue
- ⚠️ Retourné en clair dans la réponse API
- ⚠️ Mot de passe relativement faible (mais changement forcé)

---

**Fin du document**

