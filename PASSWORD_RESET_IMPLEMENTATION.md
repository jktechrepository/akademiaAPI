# 🔐 Système de Réinitialisation de Mot de Passe - Documentation

## 📋 **Vue d'ensemble**

Le système de réinitialisation de mot de passe permet aux utilisateurs de récupérer l'accès à leur compte en cas d'oubli de mot de passe. Il utilise un système de codes de récupération temporaires envoyés par email.

## 🏗️ **Architecture**

### **Composants principaux :**

1. **`PasswordResetToken`** - Modèle pour stocker les codes de récupération
2. **`PasswordResetService`** - Logique métier de réinitialisation
3. **`PasswordResetController`** - Endpoints API
4. **`EmailService`** - Envoi des emails de réinitialisation
5. **DTOs** - Objets de transfert pour les requêtes/réponses

## 📊 **Base de données**

### **Table `PasswordResetTokens` :**

```sql
CREATE TABLE PasswordResetTokens (
    IdToken INT PRIMARY KEY AUTO_INCREMENT,
    Code VARCHAR(6) NOT NULL,
    Email VARCHAR(255) NOT NULL,
    IdUtilisateur INT NOT NULL,
    DateCreation DATETIME NOT NULL,
    DateExpiration DATETIME NOT NULL,
    EstUtilise BOOLEAN DEFAULT FALSE,
    DateUtilisation DATETIME NULL,
    AdresseIP VARCHAR(45) NULL,
    UserAgent VARCHAR(500) NULL,
    FOREIGN KEY (IdUtilisateur) REFERENCES Utilisateurs(IdUtilisateur)
);
```

## 🔌 **Endpoints API**

### **1. Demander une réinitialisation**

```http
POST /api/PasswordReset/demander
Content-Type: application/json

{
  "email": "utilisateur@example.com"
}
```

**Réponse :**
```json
{
  "success": true,
  "message": "Si cet email existe dans notre système, vous recevrez un code de récupération.",
  "dureeValiditeMinutes": 15,
  "dateExpiration": "2025-01-12T19:45:00Z"
}
```

### **2. Vérifier un code de récupération**

```http
POST /api/PasswordReset/verifier-code
Content-Type: application/json

{
  "email": "utilisateur@example.com",
  "codeRecuperation": "123456"
}
```

**Réponse :**
```json
{
  "estValide": true,
  "message": "Code de récupération valide.",
  "dureeVieRestanteMinutes": 12,
  "dateExpiration": "2025-01-12T19:45:00Z"
}
```

### **3. Réinitialiser le mot de passe**

```http
POST /api/PasswordReset/reinitialiser
Content-Type: application/json

{
  "email": "utilisateur@example.com",
  "codeRecuperation": "123456",
  "nouveauMotDePasse": "NouveauMotDePasse123!",
  "confirmationMotDePasse": "NouveauMotDePasse123!"
}
```

**Réponse :**
```json
{
  "success": true,
  "message": "Votre mot de passe a été réinitialisé avec succès. Vous pouvez maintenant vous connecter.",
  "utilisateur": {
    "idUtilisateur": 1,
    "email": "utilisateur@example.com",
    "telephone": "+243...",
    "nomComplet": "John Doe",
    "role": "Etudiant"
  }
}
```

### **4. Informations système**

```http
GET /api/PasswordReset/info
```

**Réponse :**
```json
{
  "message": "Système de réinitialisation de mot de passe",
  "configuration": {
    "dureeValiditeCode": "15 minutes",
    "maxDemandesParHeure": 5,
    "maxDemandesParJour": 10,
    "formatCode": "6 chiffres"
  },
  "endpoints": {
    "demanderReset": "POST /api/PasswordReset/demander",
    "verifierCode": "POST /api/PasswordReset/verifier-code",
    "reinitialiser": "POST /api/PasswordReset/reinitialiser",
    "nettoyerTokens": "POST /api/PasswordReset/nettoyer-tokens (Admin)",
    "info": "GET /api/PasswordReset/info"
  },
  "securite": {
    "rateLimiting": "Activé (5/h, 10/j)",
    "expirationAutomatique": "15 minutes",
    "invalidationTokens": "Automatique à chaque nouvelle demande",
    "logsSecurite": "Toutes les tentatives sont loggées"
  }
}
```

## 🔒 **Sécurité**

### **Mesures de sécurité implémentées :**

1. **Rate Limiting :**
   - Maximum 5 demandes par heure par email
   - Maximum 10 demandes par jour par email

2. **Expiration des codes :**
   - Codes valides pendant 15 minutes uniquement
   - Invalidation automatique après utilisation

3. **Gestion des tokens :**
   - Invalidation de tous les tokens actifs à chaque nouvelle demande
   - Nettoyage automatique des tokens expirés

4. **Logs de sécurité :**
   - Toutes les tentatives sont loggées
   - Suivi des adresses IP et User-Agent
   - Messages d'erreur génériques pour éviter l'énumération

5. **Validation des données :**
   - Validation stricte des formats d'email et codes
   - Confirmation obligatoire du nouveau mot de passe

## 📧 **Template d'email**

L'email de réinitialisation contient :

- **Sujet :** "🔐 Réinitialisation de votre mot de passe - Akademia"
- **Code de récupération** mis en évidence (6 chiffres)
- **Durée de validité** (15 minutes)
- **Design responsive** avec template HTML professionnel
- **Instructions de sécurité**

## 🧪 **Tests**

### **Fichiers de test disponibles :**

1. **`test-password-reset.http`** - Tests HTTP avec VS Code REST Client
2. **`test-password-reset.ps1`** - Script PowerShell interactif

### **Scénarios de test :**

1. ✅ Demande avec email existant
2. ✅ Demande avec email inexistant (sécurité)
3. ✅ Vérification de code valide
4. ✅ Vérification de code expiré
5. ✅ Vérification de code déjà utilisé
6. ✅ Réinitialisation réussie
7. ✅ Test des limites de taux
8. ✅ Test des validations

## 🚀 **Utilisation**

### **Pour tester avec PowerShell :**

```powershell
# 1. Lancer l'application
dotnet run

# 2. Dans un autre terminal, exécuter le test
.\test-password-reset.ps1
```

### **Pour tester avec VS Code :**

1. Ouvrir `test-password-reset.http`
2. Modifier la variable `@email` avec votre email
3. Exécuter les tests un par un avec le REST Client

## 🔧 **Configuration**

### **Paramètres configurables dans `PasswordResetService` :**

```csharp
private const int DUREE_VALIDITE_MINUTES = 15; // Durée de validité
private const int MAX_TENTATIVES_PAR_HEURE = 5; // Limite horaire
private const int MAX_TENTATIVES_PAR_JOUR = 10; // Limite journalière
```

### **Configuration email dans `appsettings.json` :**

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "votre.email@gmail.com",
    "Password": "votre_mot_de_passe_app",
    "SenderName": "Akademia Platform"
  }
}
```

## 📝 **Logs et monitoring**

### **Messages de log importants :**

- `🔐 Demande de réinitialisation reçue pour: {email}`
- `✅ Code de réinitialisation généré pour {email}: {code}`
- `📧 Email de réinitialisation envoyé à {email}`
- `⚠️ Limite de taux dépassée pour l'email: {email}`
- `✅ Mot de passe réinitialisé avec succès pour {email}`

### **Monitoring recommandé :**

1. Surveiller les tentatives de réinitialisation
2. Alerter en cas de dépassement des limites
3. Monitorer les échecs d'envoi d'email
4. Analyser les patterns d'utilisation

## 🛠️ **Maintenance**

### **Nettoyage des tokens expirés :**

```http
POST /api/PasswordReset/nettoyer-tokens
Authorization: Bearer {token_admin}
```

### **Surveillance de la base :**

```sql
-- Tokens actifs
SELECT COUNT(*) FROM PasswordResetTokens 
WHERE DateExpiration > NOW() AND EstUtilise = FALSE;

-- Demandes récentes
SELECT Email, COUNT(*) as NbDemandes 
FROM PasswordResetTokens 
WHERE DateCreation > DATE_SUB(NOW(), INTERVAL 1 HOUR)
GROUP BY Email 
ORDER BY NbDemandes DESC;
```

## 🎯 **Prochaines améliorations**

1. **Intégration SMS** pour le fallback
2. **Captcha** pour les demandes multiples
3. **Notifications push** pour les réinitialisations
4. **Audit trail** complet des actions
5. **API de statistiques** pour les administrateurs

---

## ✅ **Status : Implémentation Complète**

Le système de réinitialisation de mot de passe est **entièrement fonctionnel** et prêt pour la production avec toutes les mesures de sécurité nécessaires.
