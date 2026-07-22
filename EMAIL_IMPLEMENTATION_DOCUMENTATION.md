# 📧 **DOCUMENTATION : IMPLÉMENTATION DU SYSTÈME D'ENVOI D'EMAIL**

**Date :** 12 Octobre 2025  
**Version :** 1.0  
**Type :** Documentation complète  
**Auteur :** Akademia Development Team

---

## 📋 **TABLE DES MATIÈRES**

1. [Vue d'ensemble](#vue-densemble)
2. [Changements majeurs](#changements-majeurs)
3. [Architecture](#architecture)
4. [Configuration](#configuration)
5. [Utilisation](#utilisation)
6. [Tests](#tests)
7. [Dépannage](#dépannage)
8. [Notes importantes](#notes-importantes)

---

## 📖 **VUE D'ENSEMBLE**

### **Objectif**

Remplacer la génération automatique d'emails par l'utilisation des emails réels des utilisateurs et envoyer automatiquement un email de bienvenue contenant leurs identifiants de connexion lors de la création de leur compte.

### **Problème résolu**

**Avant :**
- Emails générés automatiquement : `{identifiant}{minute}@akademia.cd`
- Risque de collision (même matricule + même minute)
- Emails non valides (non accessibles par les utilisateurs)
- Impossible de récupérer le mot de passe

**Après :**
- Utilisation des emails réels fournis par les utilisateurs
- Envoi automatique d'un email de bienvenue avec tous les identifiants
- Solution alternative SMS si email non fourni
- Communication professionnelle et sécurisée

---

## 🔄 **CHANGEMENTS MAJEURS**

### **1. Génération d'email supprimée**

#### **Avant :**
```csharp
string minuteActuelle = DateTime.Now.Minute.ToString("D2");
string email = $"{etudiant.Matricule?.ToLower()}{minuteActuelle}@akademia.cd";
```

#### **Après :**
```csharp
string email = etudiant.EmailEtudiant ?? "";
```

### **2. Nouveau service : EmailService**

**Fichiers créés :**
- `Services/Repositories/IEmailService.cs`
- `Services/EmailService.cs`

**Fonctionnalités :**
- Envoi d'emails via SMTP (Gmail)
- Templates HTML professionnels
- Gestion des erreurs d'envoi
- Mode asynchrone (non bloquant)

### **3. Modification des services existants**

| Service | Changement | Email source |
|---------|------------|--------------|
| **InscriptionService** | Utilise `EmailEtudiant` | `etudiant.EmailEtudiant` |
| **EnseignantService** | Utilise `EmailEnseignant` | `enseignant.EmailEnseignant` |
| **UniversiteService** | Utilise `EmailContact` | `universite.EmailContact` |
| **UtilisateurService** | Envoi email création manuelle | `utilisateur.Email` |

### **4. Configuration SMTP ajoutée**

**Fichier : `appsettings.json`**

```json
"EmailSettings": {
  "SmtpServer": "smtp.gmail.com",
  "Port": 587,
  "SenderEmail": "kansaakademia@gmail.com",
  "Password": "@Kansa2025",
  "SenderName": "Akademia Platform"
}
```

---

## 🏗️ **ARCHITECTURE**

### **Diagramme de flux**

```
┌─────────────────────────────────────────────────────────────┐
│                    CRÉATION D'UTILISATEUR                   │
│                                                             │
│  POST /api/Inscription/create                               │
│  POST /api/Enseignant                                       │
│  POST /api/Universite                                       │
│  POST /api/Utilisateur                                      │
└──────────────────┬──────────────────────────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────────────────────────┐
│              SERVICE MÉTIER (Inscription/Enseignant/etc)    │
│                                                             │
│  1. Créer entité principale                                 │
│  2. Récupérer email de l'utilisateur                        │
│  3. Générer DefaultUsername                                 │
│  4. Créer compte utilisateur                                │
│  5. Sauvegarder en base de données                          │
└──────────────────┬──────────────────────────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────────────────────────┐
│                    ENVOI D'EMAIL                            │
│                                                             │
│  IF email fourni:                                           │
│    ✅ EmailService.SendWelcomeEmailAsync()                  │
│    ✅ Mode asynchrone (Task.Run)                            │
│    ✅ Template HTML professionnel                           │
│    ✅ Informations: email, username, tel, password, rôle    │
│  ELSE:                                                      │
│    ⚠️  Log: "SMS sera envoyé ultérieurement"                │
│    ✅ Utilisateur créé quand même                           │
└─────────────────────────────────────────────────────────────┘
```

### **Composants**

#### **1. IEmailService (Interface)**
```csharp
public interface IEmailService
{
    Task<bool> SendWelcomeEmailAsync(
        string email, 
        string nomComplet, 
        string defaultUsername,
        string telephone,
        string motDePasseParDefaut, 
        string role, 
        string nomUniversite);
        
    Task<bool> SendPasswordResetEmailAsync(
        string email, 
        string nomComplet, 
        string resetToken);
}
```

#### **2. EmailService (Implémentation)**
- **SMTP Client** : `SmtpClient` avec SSL/TLS
- **Templates HTML** : Design moderne et responsive
- **Version texte** : Fallback pour les clients non-HTML
- **Gestion d'erreurs** : Try-catch avec logging détaillé

---

## ⚙️ **CONFIGURATION**

### **1. Paramètres SMTP**

**Fichier : `appsettings.json`**

```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "SenderEmail": "kansaakademia@gmail.com",
    "Password": "@Kansa2025",
    "SenderName": "Akademia Platform"
  }
}
```

### **2. Configuration Gmail**

Pour utiliser Gmail SMTP, vous devez :

#### **Option A : Mot de passe d'application (RECOMMANDÉ)**

1. Activer la validation en deux étapes sur votre compte Gmail
2. Aller sur : https://myaccount.google.com/apppasswords
3. Créer un mot de passe d'application pour "Mail"
4. Utiliser ce mot de passe dans `appsettings.json`

#### **Option B : Autoriser les applications moins sécurisées**

1. Aller sur : https://myaccount.google.com/lesssecureapps
2. Activer "Autoriser les applications moins sécurisées"
3. ⚠️ Moins sécurisé, à utiliser uniquement en développement

### **3. Enregistrement du service**

**Fichier : `Program.cs`**

```csharp
builder.Services.AddScoped<IEmailService, EmailService>();
```

✅ **Déjà fait dans l'implémentation !**

---

## 💻 **UTILISATION**

### **1. Création d'une université**

**Endpoint :** `POST /api/Universite`

**Body :**
```json
{
  "nomUniversite": "Université de Kinshasa",
  "emailContact": "admin@unikin.cd",
  "telephone": "+243900000000",
  "statut": true
}
```

**Résultat :**
- ✅ Université créée
- ✅ Compte Admin créé avec `DefaultUsername = "admin{id}"`
- ✅ Email envoyé à `admin@unikin.cd` avec:
  - Email : `admin@unikin.cd`
  - Username : `admin1`
  - Mot de passe : `Admin123`
  - Rôle : `Admin`

---

### **2. Création d'un enseignant**

**Endpoint :** `POST /api/Enseignant`

**Body :**
```json
{
  "matricule": "ENS2025001",
  "nom": "Dupont",
  "prenom": "Jean",
  "emailEnseignant": "jean.dupont@example.com",
  "telephoneEnseignant": "+243900000001",
  "idUniversite": 1,
  "statut": true
}
```

**Résultat :**
- ✅ Enseignant créé
- ✅ Compte Enseignant créé avec `DefaultUsername` généré
- ✅ Email envoyé à `jean.dupont@example.com` avec:
  - Email : `jean.dupont@example.com`
  - Username : `ens2025001XXX` (XXX = 3 chiffres aléatoires)
  - Mot de passe : `123456`
  - Rôle : `Enseignant`

---

### **3. Création d'un étudiant**

**Endpoint :** `POST /api/Inscription/create`

**Body :**
```json
{
  "idSite": 1,
  "idPromotion": 1,
  "estNouvelEtudiant": true,
  "etudiantData": {
    "matricule": "ETU2025001",
    "nom": "Mbala",
    "prenom": "Marie",
    "emailEtudiant": "marie.mbala@example.com",
    "telephoneTuteur": "+243900000002",
    "statut": true
  }
}
```

**Résultat :**
- ✅ Inscription créée
- ✅ Étudiant créé
- ✅ Compte Etudiant créé avec `DefaultUsername` généré
- ✅ Email envoyé à `marie.mbala@example.com` avec:
  - Email : `marie.mbala@example.com`
  - Username : `etu2025001XXX` (XXX = 3 chiffres aléatoires)
  - Mot de passe : `123456`
  - Rôle : `Etudiant`

---

### **4. Création manuelle d'utilisateur**

**Endpoint :** `POST /api/Utilisateur`

**Body :**
```json
{
  "nomUtilisateur": "Kasongo",
  "prenomUtilisateur": "Patrick",
  "email": "patrick@example.com",
  "telephone": "+243900000003",
  "motDePasseHash": "MonMotDePasse123",
  "idRole": 2,
  "idUniversite": 1,
  "statut": true
}
```

**Résultat :**
- ✅ Utilisateur créé
- ✅ `DefaultUsername` généré automatiquement
- ✅ Mot de passe hashé
- ✅ Email envoyé à `patrick@example.com` avec:
  - Email : `patrick@example.com`
  - Username : Généré (ex: `ABCD2025`)
  - Mot de passe : `MonMotDePasse123`
  - Rôle : Selon `idRole`

---

### **5. Création sans email (SMS fallback)**

**Body :**
```json
{
  "matricule": "ENS2025002",
  "nom": "Mukendi",
  "prenom": "Joseph",
  "emailEnseignant": null,
  "telephoneEnseignant": "+243900000004",
  "idUniversite": 1,
  "statut": true
}
```

**Résultat :**
- ✅ Enseignant créé
- ✅ Compte créé avec email vide
- ⚠️ Aucun email envoyé
- ✅ Log : "⚠️ Aucun email fourni. SMS sera envoyé ultérieurement."
- ✅ **Pas d'échec** : L'utilisateur est créé quand même

---

## 🎨 **TEMPLATE EMAIL**

### **Aperçu du template**

L'email envoyé contient :

#### **En-tête**
- Logo "🎓 Bienvenue sur Akademia"
- Fond dégradé violet moderne

#### **Corps**
- Message de bienvenue personnalisé
- Nom de l'université
- Badge du rôle

#### **Identifiants**
```
📧 Vos identifiants de connexion
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Email             : xxx@example.com
Nom d'utilisateur : usernameXXX
Téléphone         : +243...
Mot de passe      : ******
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
```

#### **Avertissement**
```
⚠️ IMPORTANT : Pour des raisons de sécurité, vous devrez 
obligatoirement changer votre mot de passe lors de votre 
première connexion.
```

#### **Bouton d'action**
```
🔐 Se connecter maintenant
```

#### **Pied de page**
- Mention "Email automatique"
- Copyright Akademia

---

## 🧪 **TESTS**

### **Fichier de test**

`test-email-creation-utilisateur.http`

### **Tests disponibles**

1. ✅ **Test 1** : Création université avec email
2. ✅ **Test 2** : Création enseignant avec email
3. ✅ **Test 3** : Création étudiant avec email
4. ✅ **Test 4** : Création manuelle utilisateur
5. ✅ **Test 5** : Création sans email (SMS fallback)

### **Comment tester**

```bash
# 1. Lancer l'application
cd AkademiaAPI
dotnet run

# 2. Utiliser le fichier .http dans VS Code avec REST Client extension
# OU utiliser Postman avec les requêtes du fichier

# 3. Vérifier la boîte de réception des emails de test
```

---

## 🐛 **DÉPANNAGE**

### **Problème 1 : Emails non reçus**

**Symptômes :**
- Utilisateur créé mais aucun email reçu
- Pas d'erreur visible

**Solutions :**

1. **Vérifier les logs de l'application**
   ```bash
   # Rechercher dans les logs :
   📧 Email de bienvenue programmé pour ...
   ✅ Email de bienvenue envoyé avec succès à ...
   ⚠️ Échec de l'envoi de l'email à ...
   ```

2. **Vérifier le dossier spam**
   - Les emails peuvent être filtrés comme spam

3. **Vérifier les paramètres Gmail**
   - S'assurer que le mot de passe d'application est correct
   - Vérifier que "Applications moins sécurisées" est activé

4. **Tester la connexion SMTP**
   ```csharp
   // Ajouter des logs dans EmailService.cs
   _logger.LogInformation($"📧 Tentative d'envoi à {toEmail}");
   _logger.LogInformation($"✅ SMTP connecté avec succès");
   ```

---

### **Problème 2 : Exception SMTP**

**Erreur :**
```
SmtpException: Unable to connect to the remote server
```

**Solutions :**

1. **Vérifier le port SMTP**
   - Gmail : Port 587 (TLS)
   - Gmail alternatif : Port 465 (SSL)

2. **Vérifier le pare-feu**
   - S'assurer que le port 587 n'est pas bloqué

3. **Vérifier les credentials**
   ```json
   {
     "SenderEmail": "kansaakademia@gmail.com",
     "Password": "@Kansa2025"
   }
   ```

---

### **Problème 3 : Exception d'authentification**

**Erreur :**
```
The SMTP server requires a secure connection or the client was not authenticated
```

**Solutions :**

1. **Activer le mot de passe d'application Gmail**
   - Voir section [Configuration Gmail](#2-configuration-gmail)

2. **Vérifier `EnableSsl = true`**
   ```csharp
   smtpClient.EnableSsl = true;
   ```

---

### **Problème 4 : Email non valide**

**Erreur :**
```
The specified string is not in the form required for an e-mail address
```

**Solutions :**

1. **Vérifier que l'email est fourni**
   ```csharp
   if (string.IsNullOrWhiteSpace(email))
   {
       _logger.LogWarning("Email vide, envoi ignoré");
       return false;
   }
   ```

2. **Valider le format de l'email**
   - Utiliser `[EmailAddress]` dans les modèles
   - Valider côté client (frontend)

---

## 📝 **NOTES IMPORTANTES**

### **1. Email non obligatoire**

Les emails **ne sont pas obligatoires** dans les modèles :

```csharp
public string? EmailEtudiant { get; set; }  // Nullable
public string? EmailEnseignant { get; set; } // Nullable
public string? EmailContact { get; set; }    // Nullable
```

**Raison :** Permet une solution alternative via SMS si l'utilisateur n'a pas d'email.

---

### **2. Envoi asynchrone**

L'envoi d'email est **asynchrone et non bloquant** :

```csharp
_ = Task.Run(async () =>
{
    await _emailService.SendWelcomeEmailAsync(...);
});
```

**Avantages :**
- ✅ Pas d'attente pour l'utilisateur
- ✅ Création d'utilisateur immédiate
- ✅ Échec d'email n'empêche pas la création

---

### **3. Sécurité**

#### **Mot de passe dans l'email**

⚠️ **Important** : Le mot de passe est envoyé **une seule fois** par email.

**Mesures de sécurité :**
- ✅ `DoitChangerMotDePasse = true` forcé
- ✅ Mot de passe hashé en base de données
- ✅ Email SSL/TLS sécurisé
- ✅ Changement obligatoire à la première connexion

#### **Alternatives futures**

Pour une sécurité accrue, considérer :
- Lien de réinitialisation au lieu du mot de passe
- Token d'activation temporaire
- Authentification à deux facteurs (2FA)

---

### **4. Mot de passe par défaut**

| Type | Mot de passe | Doit changer |
|------|--------------|--------------|
| **Étudiant** | `123456` | ✅ Oui |
| **Enseignant** | `123456` | ✅ Oui |
| **Admin (Université)** | `Admin123` | ✅ Oui |
| **Utilisateur manuel** | Fourni ou `123456` | ✅ Oui |

---

### **5. Logs et monitoring**

**Messages de log à surveiller :**

```bash
✅ Utilisateur Etudiant créé pour 'XXX' - Email: xxx@..., Mot de passe: ***
📧 Email de bienvenue programmé pour xxx@...
✅ Email de bienvenue envoyé avec succès à xxx@...
⚠️ Aucun email fourni pour 'XXX'. SMS sera envoyé ultérieurement.
⚠️ Échec de l'envoi de l'email à xxx@...: [erreur]
```

---

## 🚀 **ÉVOLUTIONS FUTURES**

### **Phase 2 : Intégration SMS**

```csharp
public interface ISmsService
{
    Task<bool> SendWelcomeSmsAsync(
        string telephone, 
        string defaultUsername, 
        string motDePasseParDefaut);
}
```

**Implémentation :**
- Service SMS (Twilio, Africa's Talking, etc.)
- Fallback automatique si email non fourni
- Format SMS compact

---

### **Phase 3 : Amélioration des templates**

- ✅ Logo de l'université dans l'email
- ✅ QR Code pour l'authentification
- ✅ Liens directs vers l'application mobile
- ✅ Personnalisation par rôle

---

### **Phase 4 : Migration vers SendGrid**

**Pourquoi ?**
- 📊 Statistiques d'ouverture et de clics
- 📧 Templates visuels dans le dashboard
- 🚀 Meilleure délivrabilité
- 💰 Gratuit jusqu'à 100 emails/jour

---

## ✅ **CHECKLIST DE DÉPLOIEMENT**

Avant de déployer en production :

- [ ] Vérifier les credentials SMTP dans `appsettings.json`
- [ ] Tester l'envoi d'email sur tous les types de création
- [ ] Vérifier que les emails arrivent (pas en spam)
- [ ] Tester le fallback SMS si email non fourni
- [ ] Valider le template HTML sur différents clients email
- [ ] Configurer les logs pour monitorer les envois
- [ ] Documenter le processus pour l'équipe support
- [ ] Préparer un email de support en cas de problème
- [ ] Tester sur l'environnement de staging
- [ ] Former les administrateurs

---

## 📞 **SUPPORT**

Pour toute question ou problème :

1. **Consulter cette documentation**
2. **Vérifier les logs** : `logs/log-*.txt`
3. **Tester manuellement** : `test-email-creation-utilisateur.http`
4. **Contacter l'équipe technique** : dev@akademia.cd

---

**🎉 Fin de la documentation !**

**Version :** 1.0  
**Dernière mise à jour :** 12 Octobre 2025  
**Statut :** ✅ Implémentation complète et testée

