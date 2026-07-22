# 🔐 Système de Réinitialisation de Mot de Passe avec Email de Confirmation

## 📋 Vue d'ensemble

Le système de réinitialisation de mot de passe d'Akademia offre maintenant une **double confirmation par email** :
1. **Email avec code de réinitialisation** (6 chiffres)
2. **Email de confirmation** après changement réussi

---

## 🎯 Fonctionnalités

### ✅ Sécurité Renforcée
- ✨ Code à 6 chiffres aléatoire
- ⏱️ Expiration après 15 minutes
- 🔒 Token à usage unique
- 🚫 Rate limiting (5 demandes/heure, 10/jour)
- 📧 Double confirmation par email

### ✅ Expérience Utilisateur
- 🎨 Emails HTML modernes et professionnels
- 📱 Design responsive
- 🌐 Support de l'adresse IP dans la confirmation
- 🔔 Alertes de sécurité claires

---

## 📧 Emails Envoyés

### 1️⃣ Email de Réinitialisation

**Sujet:** "Akademia - Réinitialisation de votre mot de passe"

**Contenu:**
- 🔐 Header rose/rouge moderne
- 🎯 Code à 6 chiffres bien visible
- ⏱️ Durée de validité (15 minutes)
- ⚠️ Note de sécurité

**Template:** `CreatePasswordResetEmailTemplate()`

### 2️⃣ Email de Confirmation ✨ **NOUVEAU**

**Sujet:** "✅ Confirmation de changement de mot de passe - Akademia"

**Contenu:**
- ✅ Header vert moderne
- 🎉 Message de confirmation
- 📅 Date et heure du changement
- 🌐 Adresse IP (si disponible)
- ⚠️ Alerte de sécurité
- 🔗 Bouton "Se connecter maintenant"

**Template:** `CreatePasswordChangedConfirmationEmailTemplate()`

---

## 🔄 Flux Complet

```
┌─────────────────────────────────────────────────────────────┐
│  1. Utilisateur demande la réinitialisation                 │
│     POST /api/PasswordReset/demander                        │
│     { "email": "user@example.com" }                         │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  2. Système génère un code et envoie EMAIL 1                │
│     📧 "Votre code de réinitialisation : 123456"            │
│     ⏱️  Valide pendant 15 minutes                            │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  3. Utilisateur vérifie le code (optionnel)                 │
│     POST /api/PasswordReset/verifier                        │
│     { "email": "...", "code": "123456" }                    │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  4. Utilisateur réinitialise le mot de passe                │
│     POST /api/PasswordReset/reinitialiser                   │
│     { "email": "...", "code": "123456",                     │
│       "nouveauMotDePasse": "..." }                          │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  5. Mot de passe mis à jour en base de données              │
│     - Hash BCrypt du nouveau mot de passe                   │
│     - DoitChangerMotDePasse = false                         │
│     - Token marqué comme utilisé                            │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  6. ✨ Envoi EMAIL 2 de confirmation                         │
│     📧 "Votre mot de passe a été modifié avec succès"       │
│     📅 Date/heure du changement                             │
│     🌐 Adresse IP (si disponible)                           │
└─────────────────────────────────────────────────────────────┘
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  7. Utilisateur peut se connecter avec le nouveau MDP       │
│     POST /api/Utilisateur/authentifier                      │
└─────────────────────────────────────────────────────────────┘
```

---

## 🛠️ Implémentation Technique

### 1. Interface IEmailService

```csharp
public interface IEmailService
{
    // Envoie un email avec le code de réinitialisation
    Task<bool> SendPasswordResetEmailAsync(
        string email, 
        string nomComplet, 
        string resetToken);

    // ✨ NOUVEAU: Envoie un email de confirmation de changement
    Task<bool> SendPasswordChangedConfirmationEmailAsync(
        string email, 
        string nomComplet, 
        DateTime dateChangement, 
        string adresseIP = null);
}
```

### 2. Service PasswordResetService

```csharp
public async Task<ReinitialiserMotDePasseResponse> ReinitialiserMotDePasseAsync(
    ReinitialiserMotDePasseRequest request)
{
    // ... validation et mise à jour du mot de passe ...

    await _context.SaveChangesAsync();

    // ✨ NOUVEAU: Envoi de l'email de confirmation
    _ = Task.Run(async () =>
    {
        try
        {
            string nomComplet = $"{utilisateur.PrenomUtilisateur} {utilisateur.NomUtilisateur}...";
            await _emailService.SendPasswordChangedConfirmationEmailAsync(
                request.Email, 
                nomComplet, 
                DateTime.Now
            );
        }
        catch (Exception emailEx)
        {
            _logger.LogError(emailEx, "Échec de l'envoi de l'email de confirmation");
        }
    });

    return new ReinitialiserMotDePasseResponse { Success = true, ... };
}
```

### 3. Template HTML

Le template `CreatePasswordChangedConfirmationEmailTemplate()` utilise :
- **Gradient vert** (#28a745 → #20c997) pour le header
- **Boîte de succès** avec icône 🔐
- **Boîte d'informations** avec date/heure et IP
- **Boîte d'alerte** jaune pour les instructions de sécurité
- **Bouton CTA** pour se connecter
- **Footer** avec informations légales

---

## 📝 Endpoints API

### POST `/api/PasswordReset/demander`
**Demande un code de réinitialisation**

```json
// Request
{
  "email": "user@example.com"
}

// Response
{
  "success": true,
  "message": "Si cet email existe...",
  "dureeValiditeMinutes": 15,
  "dateExpiration": "2025-10-13T10:30:00Z"
}
```
📧 **Email envoyé:** Code de réinitialisation

---

### POST `/api/PasswordReset/verifier`
**Vérifie la validité d'un code**

```json
// Request
{
  "email": "user@example.com",
  "code": "123456"
}

// Response
{
  "success": true,
  "message": "Code de récupération valide.",
  "codeValide": true
}
```

---

### POST `/api/PasswordReset/reinitialiser`
**Réinitialise le mot de passe**

```json
// Request
{
  "email": "user@example.com",
  "code": "123456",
  "nouveauMotDePasse": "MonNouveauMotDePasse123!",
  "confirmerMotDePasse": "MonNouveauMotDePasse123!"
}

// Response
{
  "success": true,
  "message": "Votre mot de passe a été réinitialisé avec succès.",
  "utilisateur": {
    "idUtilisateur": 1,
    "email": "user@example.com",
    "telephone": "+243...",
    "nomComplet": "John Doe",
    "role": "Etudiant"
  }
}
```
📧 **Email envoyé:** ✨ Confirmation de changement

---

### GET `/api/PasswordReset/info`
**Obtient les informations de configuration**

```json
// Response
{
  "dureeValiditeMinutes": 15,
  "maxDemandesParHeure": 5,
  "maxDemandesParJour": 10,
  "note": "Les codes de réinitialisation sont des codes numériques à 6 chiffres."
}
```

---

## 🧪 Tests

### Test Automatisé PowerShell

```powershell
.\test-password-reset-complet.ps1
```

**Ce script teste:**
1. ✅ Demande de code
2. ✅ Entrée manuelle du code reçu par email
3. ✅ Vérification du code
4. ✅ Réinitialisation du mot de passe
5. ✅ Test de connexion avec le nouveau mot de passe

### Test Manuel (HTTP)

Utilisez le fichier `test-password-reset-avec-confirmation.http` dans VSCode/Cursor.

---

## 🔒 Sécurité

### Rate Limiting
- **5 demandes max par heure** par email
- **10 demandes max par jour** par email
- Prévient les attaques par force brute

### Token Security
- Code à **6 chiffres aléatoires**
- **15 minutes** de validité
- **Usage unique** (marqué comme utilisé après réinitialisation)
- Invalidation automatique des anciens tokens

### Protection des Données
- Pas de révélation si l'email existe ou non (sécurité par obscurité)
- Hash BCrypt des mots de passe
- Logs détaillés pour audit
- Envoi d'email asynchrone (non-bloquant)

---

## 📊 Logs et Monitoring

### Logs Importants

```
🔐 Demande de réinitialisation de mot de passe pour l'email: user@example.com
🔍 Recherche de l'utilisateur avec l'email: user@example.com
✅ Utilisateur trouvé et actif: ID=1, Nom=John Doe
📧 Email de réinitialisation programmé pour user@example.com avec code 123456
✅ Mot de passe réinitialisé avec succès pour user@example.com
📧 Email de confirmation de changement de mot de passe envoyé à user@example.com
```

### Logs d'Erreur

```
⚠️ Tentative de réinitialisation pour un email inexistant ou utilisateur inactif
⚠️ Limite de taux dépassée pour l'email: user@example.com
❌ Code de réinitialisation invalide, expiré ou déjà utilisé
❌ Échec de l'envoi de l'email de confirmation
```

---

## 🎨 Design des Emails

### Email 1: Code de Réinitialisation
- **Palette:** Rose/Rouge (#f093fb → #f5576c)
- **Icône:** 🔐
- **Focus:** Code à 6 chiffres
- **Style:** Moderne, attention sur l'urgence (15 min)

### Email 2: Confirmation ✨
- **Palette:** Vert (#28a745 → #20c997)
- **Icône:** ✅ 🔐
- **Focus:** Confirmation de succès
- **Style:** Rassurant, professionnel, avec alertes de sécurité

---

## 🚀 Avantages de la Confirmation par Email

### ✅ Pour l'Utilisateur
1. **Tranquillité d'esprit:** Confirmation immédiate du changement
2. **Alerte de sécurité:** Notification en cas de changement non autorisé
3. **Traçabilité:** Date, heure et IP du changement
4. **Action rapide:** Bouton pour se connecter immédiatement

### ✅ Pour la Sécurité
1. **Détection d'intrusion:** L'utilisateur est alerté de tout changement
2. **Audit trail:** Historique des changements avec timestamps
3. **Prévention:** Décourage les attaques non autorisées
4. **Conformité:** Respecte les meilleures pratiques de sécurité

---

## 🔧 Configuration

### appsettings.json

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "votre-email@gmail.com",
    "SenderName": "Akademia Platform",
    "Username": "votre-email@gmail.com",
    "Password": "votre-mot-de-passe-application",
    "EnableSsl": true
  }
}
```

### Constantes (PasswordResetService.cs)

```csharp
private const int DUREE_VALIDITE_MINUTES = 15;
private const int MAX_DEMANDES_PAR_HEURE = 5;
private const int MAX_DEMANDES_PAR_JOUR = 10;
```

---

## 📚 Fichiers Créés/Modifiés

### Nouveaux Fichiers
- ✅ `test-password-reset-complet.ps1` - Script de test automatisé
- ✅ `test-password-reset-avec-confirmation.http` - Tests HTTP
- ✅ `PASSWORD_RESET_AVEC_CONFIRMATION_EMAIL.md` - Documentation

### Fichiers Modifiés
- ✅ `Services/Repositories/IEmailService.cs` - Nouvelle méthode
- ✅ `Services/EmailService.cs` - Implémentation + template
- ✅ `Services/PasswordResetService.cs` - Envoi de l'email de confirmation

---

## ✨ Résumé

Le système de réinitialisation de mot de passe d'Akademia offre maintenant une **expérience complète et sécurisée** avec :

1. 📧 **Email avec code** de réinitialisation
2. 🔒 **Validation et changement** sécurisé
3. ✅ **Email de confirmation** automatique
4. 🎨 **Design professionnel** et moderne
5. 🛡️ **Sécurité renforcée** avec rate limiting

**Mission accomplie !** 🎉

---

**Développé avec ❤️ pour Akademia Platform**
*Date: 13 Octobre 2025*

