# 🔔 Documentation Firebase Cloud Messaging - AkademiaAPI

**Date:** 10 Octobre 2025  
**Version:** 1.0  
**Type:** Système de notifications push

---

## 📋 TABLE DES MATIÈRES

1. [Vue d'ensemble](#vue-densemble)
2. [Architecture](#architecture)
3. [Configuration Firebase](#configuration-firebase)
4. [Modèle de données](#modèle-de-données)
5. [Enregistrement des devices](#enregistrement-des-devices)
6. [Envoi de notifications](#envoi-de-notifications)
7. [Intégration avec le système existant](#intégration-avec-le-système-existant)
8. [Cas d'usage Akademia](#cas-dusage-akademia)
9. [Tests](#tests)
10. [Troubleshooting](#troubleshooting)

---

## 📖 VUE D'ENSEMBLE

Le système de notifications push Firebase Cloud Messaging (FCM) permet d'envoyer des **notifications en temps réel** aux utilisateurs de l'application Akademia sur leurs appareils mobiles (Android, iOS) et web.

### Fonctionnalités principales

✅ **Enregistrement automatique** des devices lors de la connexion  
✅ **Notifications ciblées** par utilisateur, rôle ou université  
✅ **Support multi-devices** (un utilisateur peut avoir plusieurs appareils)  
✅ **Gestion automatique** des tokens invalides/expirés  
✅ **Notifications avancées** avec images, sons, badges  
✅ **Intégration transparente** avec le système d'authentification  

---

## 🏗️ ARCHITECTURE

### Diagramme du système

```
┌─────────────────────────────────────────────────────────────┐
│ APPLICATION MOBILE/WEB (Client)                             │
│ • Firebase SDK installé                                     │
│ • Obtient le token FCM                                      │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ AUTHENTIFICATION                                            │
│ POST /api/Utilisateur/authentifier                          │
│ {                                                           │
│   "emailOuTelephone": "...",                                │
│   "motDePasse": "...",                                      │
│   "fcmToken": "...",      ← Token FCM fourni                │
│   "deviceType": "Android"                                   │
│ }                                                           │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ USERDEVICESERVICE                                           │
│ • CreateOrUpdateAsync()                                     │
│ • Enregistre/Met à jour le device                           │
│ • Table UserDevices en BDD                                  │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ BASE DE DONNÉES - Table UserDevices                         │
│ • IdUserDevice, IdUtilisateur                               │
│ • FcmToken, DeviceType, DeviceModel                         │
│ • Statut, DateEnregistrement                                │
└─────────────────────────────────────────────────────────────┘

                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ ENVOI DE NOTIFICATION                                       │
│ POST /api/NotificationPush/utilisateur/5                    │
│ { "titre": "...", "corps": "..." }                          │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ FIREBASENOTIFICATIONSERVICE                                 │
│ • Récupère les tokens FCM actifs                            │
│ • Envoie via Firebase Admin SDK                             │
│ • Gère les erreurs et tokens invalides                      │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ FIREBASE CLOUD MESSAGING                                    │
│ • Traite la notification                                    │
│ • Envoie aux devices                                        │
└────────────────────────┬────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────────┐
│ APPAREIL DE L'UTILISATEUR                                   │
│ • Reçoit la notification push                               │
│ • Affiche dans la barre de notification                     │
│ • Déclenche l'action personnalisée                          │
└─────────────────────────────────────────────────────────────┘
```

---

## ⚙️ CONFIGURATION FIREBASE

### 1. Credentials Firebase

**Fichier:** `firebase-credentials.json`

```json
{
  "type": "service_account",
  "project_id": "akademia-app-5834b",
  "private_key_id": "854334ec439b2d284680d489d22d11b556dbac83",
  "client_email": "firebase-adminsdk-fbsvc@akademia-app-5834b.iam.gserviceaccount.com",
  "client_id": "110494578338896121912"
}
```

### 2. Configuration dans appsettings.json

```json
{
  "Firebase": {
    "ProjectId": "akademia-app-5834b",
    "SenderId": "777681484893",
    "ApiKey": "AIzaSyDYPRtz0ZIdTFogbYjItfYDhmL_aOaX7SE",
    "ServiceAccountEmail": "firebase-adminsdk-fbsvc@akademia-app-5834b.iam.gserviceaccount.com",
    "CredentialsPath": "firebase-credentials.json"
  }
}
```

### 3. Initialisation au démarrage

**Dans Program.cs:**

```csharp
// Initialiser Firebase Admin SDK au démarrage
var firebaseCredentialsPath = builder.Configuration["Firebase:CredentialsPath"] 
    ?? "firebase-credentials.json";
FirebaseNotificationService.InitializeFirebase(firebaseCredentialsPath);
```

**Logs:**
```
✅ Firebase Admin SDK initialisé avec succès
```

---

## 📊 MODÈLE DE DONNÉES

### Table UserDevices

```sql
CREATE TABLE `UserDevices` (
    `IdUserDevice` int NOT NULL AUTO_INCREMENT,
    `IdUtilisateur` int NOT NULL,
    `FcmToken` varchar(500) NOT NULL,
    `DeviceType` varchar(50) NULL,      -- Android, iOS, Web
    `DeviceModel` varchar(100) NULL,    -- iPhone 14, Galaxy S21, etc.
    `OsVersion` varchar(50) NULL,       -- iOS 16.2, Android 12, etc.
    `Statut` tinyint(1) NOT NULL,       -- true = actif, false = inactif
    `DateEnregistrement` datetime(6) NOT NULL,
    `DateDerniereUtilisation` datetime(6) NULL,
    
    PRIMARY KEY (`IdUserDevice`),
    FOREIGN KEY (`IdUtilisateur`) REFERENCES `Utilisateurs`(`IdUtilisateur`) 
        ON DELETE CASCADE,
    INDEX `IX_UserDevices_FcmToken` (`FcmToken`),
    INDEX `IX_UserDevices_IdUtilisateur` (`IdUtilisateur`)
) CHARACTER SET=utf8mb4;
```

### Modèle C#

```csharp
public class UserDevice
{
    [Key]
    public int IdUserDevice { get; set; }
    
    [Required]
    public int IdUtilisateur { get; set; }
    
    [Required]
    [MaxLength(500)]
    public string FcmToken { get; set; }
    
    public string? DeviceType { get; set; }    // Android, iOS, Web
    public string? DeviceModel { get; set; }   // iPhone 12, Samsung S21
    public string? OsVersion { get; set; }     // Android 12, iOS 15.2
    public bool Statut { get; set; } = true;
    
    public DateTime DateEnregistrement { get; set; } = DateTime.Now;
    public DateTime? DateDerniereUtilisation { get; set; }
    
    // Navigation
    public Utilisateur Utilisateur { get; set; }
}
```

### Relation avec Utilisateur

**Relation:** 1 Utilisateur → N UserDevices

```csharp
// Dans Utilisateur.cs
public ICollection<UserDevice> UserDevices { get; set; }

// Configuration dans DbContext
modelBuilder.Entity<UserDevice>()
    .HasOne(ud => ud.Utilisateur)
    .WithMany(u => u.UserDevices)
    .HasForeignKey(ud => ud.IdUtilisateur)
    .OnDelete(DeleteBehavior.Cascade);
```

**Cascade Delete:** Si un utilisateur est supprimé, tous ses devices sont supprimés automatiquement.

---

## 📱 ENREGISTREMENT DES DEVICES

### Méthode 1 : Lors de l'authentification (AUTOMATIQUE)

**Endpoint:** `POST /api/Utilisateur/authentifier`

**Requête:**
```json
{
  "emailOuTelephone": "etudiant@akademia.cd",
  "motDePasse": "123456",
  "fcmToken": "dXJf0jK...", 
  "deviceType": "Android",
  "deviceModel": "Samsung Galaxy S21",
  "osVersion": "Android 12"
}
```

**Workflow:**
1. Authentification de l'utilisateur
2. **Enregistrement automatique du token FCM**
3. Device créé ou mis à jour dans la table UserDevices
4. Retour de la réponse d'authentification normale

**Avantages:**
- ✅ Transparent pour le client
- ✅ Pas d'appel API supplémentaire
- ✅ Token toujours à jour

### Méthode 2 : Enregistrement manuel

**Endpoint:** `POST /api/UserDevice/register`

**Requête:**
```json
{
  "idUtilisateur": 5,
  "fcmToken": "dXJf0jK...",
  "deviceType": "iOS",
  "deviceModel": "iPhone 14 Pro",
  "osVersion": "iOS 16.2"
}
```

**Réponse:**
```json
{
  "message": "Device enregistré avec succès",
  "device": {
    "idUserDevice": 12,
    "idUtilisateur": 5,
    "fcmToken": "dXJf0jK...",
    "deviceType": "iOS",
    "statut": true,
    "dateEnregistrement": "2025-10-10T10:30:00"
  }
}
```

### Logique CreateOrUpdate

```csharp
public async Task<UserDevice> CreateOrUpdateAsync(...)
{
    // Si le token existe déjà → Mettre à jour
    var existingDevice = await FindByTokenAsync(fcmToken);
    
    if (existingDevice != null)
    {
        existingDevice.IdUtilisateur = idUtilisateur;
        existingDevice.DateDerniereUtilisation = DateTime.Now;
        existingDevice.Statut = true;
        await SaveChangesAsync();
        return existingDevice;
    }
    
    // Sinon → Créer un nouveau device
    var newDevice = new UserDevice { ... };
    await CreateAsync(newDevice);
    return newDevice;
}
```

**Avantages:**
- ✅ Pas de doublons
- ✅ Tokens toujours à jour
- ✅ Gestion automatique du multi-devices

---

## 🔔 ENVOI DE NOTIFICATIONS

### 1. Notification à un utilisateur spécifique

**Endpoint:** `POST /api/NotificationPush/utilisateur/{idUtilisateur}`

**Requête:**
```json
{
  "titre": "📊 Nouvelle note disponible",
  "corps": "Votre note de Mathématiques a été publiée : 15/20",
  "donnees": {
    "type": "note",
    "idNote": "123",
    "cours": "Mathématiques",
    "action": "ouvrir_note"
  }
}
```

**Comportement:**
- Récupère **tous les devices actifs** de l'utilisateur
- Envoie la notification à chaque device
- Retourne le nombre de devices atteints

**Code:**
```csharp
var tokens = await GetActiveTokensByUtilisateurIdAsync(idUtilisateur);
var message = new MulticastMessage
{
    Tokens = tokens,
    Notification = new Notification { Title = titre, Body = corps },
    Data = donnees
};
var response = await FirebaseMessaging.DefaultInstance
    .SendEachForMulticastAsync(message);
```

---

### 2. Notification par rôle

**Endpoint:** `POST /api/NotificationPush/role/{idRole}`

**Exemples:**

**Tous les étudiants (IdRole = 4):**
```json
{
  "titre": "📚 Nouvel horaire publié",
  "corps": "L'horaire du semestre 2025-2026 est disponible",
  "donnees": {
    "type": "horaire",
    "action": "ouvrir_horaire"
  }
}
```

**Tous les enseignants (IdRole = 3):**
```json
{
  "titre": "📝 Rappel : Conseil pédagogique",
  "corps": "Réunion ce vendredi à 14h en salle des profs",
  "donnees": {
    "type": "reunion",
    "date": "2025-10-12T14:00:00",
    "lieu": "Salle des professeurs"
  }
}
```

**Comportement:**
- Récupère tous les tokens des utilisateurs ayant ce rôle
- Envoie en multicast
- Retourne le nombre total de devices atteints

---

### 3. Notification par université

**Endpoint:** `POST /api/NotificationPush/universite/{idUniversite}`

**Exemple:**
```json
{
  "titre": "🎉 Événement universitaire",
  "corps": "Journée portes ouvertes ce samedi de 9h à 16h",
  "donnees": {
    "type": "evenement",
    "date": "2025-10-13",
    "action": "ouvrir_evenements"
  }
}
```

**Comportement:**
- Récupère tous les tokens des utilisateurs de l'université
- Inclut tous les rôles (Admin, Enseignants, Étudiants)
- Envoi massif

---

### 4. Notification à un token spécifique

**Endpoint:** `POST /api/NotificationPush/token`

**Requête:**
```json
{
  "fcmToken": "dXJf0jK...",
  "titre": "Test",
  "corps": "Notification de test",
  "donnees": { "type": "test" }
}
```

**Cas d'usage:**
- Tests
- Notifications très ciblées
- Debug

---

### 5. Notification avancée

**Endpoint:** `POST /api/NotificationPush/avancee`

**Requête:**
```json
{
  "fcmToken": "dXJf0jK...",
  "titre": "💰 Paiement confirmé",
  "corps": "Votre paiement de 500$ a été confirmé",
  "imageUrl": "https://akademia.cd/images/payment-success.png",
  "clickAction": "OPEN_PAYMENTS",
  "donnees": {
    "type": "paiement",
    "idPaiement": "456",
    "montant": "500",
    "devise": "USD"
  },
  "sound": "cash_register",
  "badge": "1"
}
```

**Fonctionnalités avancées:**
- ✅ Image dans la notification
- ✅ Son personnalisé
- ✅ Badge sur l'icône de l'app
- ✅ Action au clic (deep linking)
- ✅ Données personnalisées

---

## 🔗 INTÉGRATION AVEC LE SYSTÈME EXISTANT

### Modification de l'authentification

**Avant:**
```csharp
POST /api/Utilisateur/authentifier
{
  "emailOuTelephone": "...",
  "motDePasse": "..."
}
```

**Maintenant:**
```csharp
POST /api/Utilisateur/authentifier
{
  "emailOuTelephone": "...",
  "motDePasse": "...",
  "fcmToken": "...",           // ← Optionnel
  "deviceType": "Android",     // ← Optionnel
  "deviceModel": "Galaxy S21", // ← Optionnel
  "osVersion": "Android 12"    // ← Optionnel
}
```

**Comportement:**
- Si `fcmToken` fourni → Enregistre le device automatiquement
- Si non fourni → Connexion normale sans notification push
- **Rétrocompatible** avec les anciennes applications

### Code d'intégration

```csharp
// Dans UtilisateurController.Authentifier()
if (!string.IsNullOrEmpty(request.FcmToken))
{
    await _userDeviceRepository.CreateOrUpdateAsync(
        utilisateur.IdUtilisateur,
        request.FcmToken,
        request.DeviceType,
        request.DeviceModel,
        request.OsVersion
    );
    
    _logger.LogInformation($"Token FCM enregistré pour l'utilisateur {utilisateur.IdUtilisateur}");
}
```

**Robustesse:**
- Try-catch autour de l'enregistrement
- Échec n'empêche pas l'authentification
- Erreur loguée mais silencieuse pour le client

---

## 🎓 CAS D'USAGE AKADEMIA

### 1. Nouvelle note publiée

**Déclencheur:** Un enseignant publie une note

**Action:**
```csharp
// Dans NoteController.CreateNote()
await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
    idEtudiant,
    "📊 Nouvelle note disponible",
    $"Note de {nomCours}: {note}/20",
    new Dictionary<string, string>
    {
        { "type", "note" },
        { "idNote", idNote.ToString() },
        { "idCours", idCours.ToString() },
        { "action", "ouvrir_notes" }
    }
);
```

---

### 2. Absence détectée

**Déclencheur:** Pointage de présence (absence)

**Action:**
```csharp
// Dans PresenceController.CreatePresence()
if (presence.StatutPresence == "Absent")
{
    // Notifier l'étudiant
    await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
        idEtudiant,
        "⚠️ Absence enregistrée",
        $"Absence au cours de {nomCours} le {date}",
        new Dictionary<string, string>
        {
            { "type", "absence" },
            { "idPresence", idPresence.ToString() }
        }
    );
    
    // TODO: Notifier aussi le tuteur (parent)
}
```

---

### 3. Paiement confirmé

**Déclencheur:** Confirmation d'un paiement

**Action:**
```csharp
// Dans PaiementController.ConfirmerPaiement()
await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
    idEtudiant,
    "💰 Paiement confirmé",
    $"Votre paiement de {montant} {devise} a été confirmé",
    new Dictionary<string, string>
    {
        { "type", "paiement" },
        { "idPaiement", idPaiement.ToString() },
        { "montant", montant.ToString() },
        { "devise", devise }
    }
);
```

---

### 4. Nouveau cours ajouté

**Déclencheur:** Ajout d'un cours à une promotion

**Action:**
```csharp
// Dans CoursPromotionController.CreateCoursPromotion()
var tokens = await _userDeviceRepository.GetActiveTokensByPromotionAsync(idPromotion);

await _firebaseService.EnvoyerNotificationParRoleAsync(
    4, // Étudiants
    "📚 Nouveau cours",
    $"Le cours '{nomCours}' a été ajouté à votre promotion",
    new Dictionary<string, string>
    {
        { "type", "cours" },
        { "idCours", idCours.ToString() },
        { "idPromotion", idPromotion.ToString() }
    }
);
```

---

### 5. Message reçu

**Déclencheur:** Réception d'un message privé

**Action:**
```csharp
// Dans MessageController.CreateMessage()
await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
    idDestinataire,
    $"💬 Nouveau message de {nomExpediteur}",
    message.ContenuMessage.Substring(0, Math.Min(50, message.ContenuMessage.Length)),
    new Dictionary<string, string>
    {
        { "type", "message" },
        { "idMessage", idMessage.ToString() },
        { "idExpediteur", idExpediteur.ToString() },
        { "action", "ouvrir_messages" }
    }
);
```

---

### 6. Événement universitaire

**Déclencheur:** Création d'un événement

**Action:**
```csharp
// Notification à toute l'université
await _firebaseService.EnvoyerNotificationParUniversiteAsync(
    idUniversite,
    "🎉 Nouvel événement",
    "Conférence sur l'IA - Vendredi 14h",
    new Dictionary<string, string>
    {
        { "type", "evenement" },
        { "date", "2025-10-12T14:00:00" },
        { "lieu", "Amphithéâtre A" }
    }
);
```

---

## 🧪 TESTS

### Test 1 : Enregistrement de device lors de la connexion

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "kakmj25gcv42@akademia.cd",
  "motDePasse": "123456",
  "fcmToken": "eGFmcGxlX3Rva2VuXzEyMzQ1Njc4OTA",
  "deviceType": "Android",
  "deviceModel": "Samsung Galaxy S21",
  "osVersion": "Android 12"
}
```

**Vérification:**
```sql
SELECT * FROM UserDevices WHERE IdUtilisateur = 5;
```

---

### Test 2 : Envoyer une notification à un utilisateur

```http
POST http://localhost:5004/api/NotificationPush/utilisateur/5
Content-Type: application/json

{
  "titre": "Test de notification",
  "corps": "Ceci est un test",
  "donnees": {
    "type": "test"
  }
}
```

**Vérification:**
- Notification reçue sur l'appareil
- Logs console : "Notification envoyée à l'utilisateur 5. Succès: 1/1"

---

### Test 3 : Notification à tous les étudiants

```http
POST http://localhost:5004/api/NotificationPush/role/4
Content-Type: application/json

{
  "titre": "📚 Nouvelle ressource pédagogique",
  "corps": "Un nouveau document a été ajouté au cours de Mathématiques"
}
```

---

## ⚙️ API ENDPOINTS

### UserDevice Management

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| GET | `/api/UserDevice` | Liste tous les devices |
| GET | `/api/UserDevice/{id}` | Récupère un device par ID |
| GET | `/api/UserDevice/utilisateur/{idUtilisateur}` | Devices d'un utilisateur |
| GET | `/api/UserDevice/token/{fcmToken}` | Device par token |
| POST | `/api/UserDevice` | Créer un device |
| POST | `/api/UserDevice/register` | Enregistrer/mettre à jour device |
| PUT | `/api/UserDevice/{id}` | Mettre à jour un device |
| DELETE | `/api/UserDevice/{id}` | Supprimer un device |
| DELETE | `/api/UserDevice/token/{token}` | Supprimer par token |
| PUT | `/api/UserDevice/toggle-statut/{id}` | Activer/désactiver |
| PUT | `/api/UserDevice/deactivate-old/{id}` | Désactiver anciens devices |

### Notification Push

| Méthode | Endpoint | Description |
|---------|----------|-------------|
| POST | `/api/NotificationPush/utilisateur/{id}` | Notification à un utilisateur |
| POST | `/api/NotificationPush/role/{idRole}` | Notification par rôle |
| POST | `/api/NotificationPush/universite/{id}` | Notification à une université |
| POST | `/api/NotificationPush/token` | Notification à un token |
| POST | `/api/NotificationPush/avancee` | Notification avancée |

---

## 🔒 SÉCURITÉ

### Gestion des tokens invalides

```csharp
private async Task DesactiverTokensInvalidesAsync(BatchResponse response, List<string> tokens)
{
    for (int i = 0; i < response.Responses.Count; i++)
    {
        if (!response.Responses[i].IsSuccess)
        {
            var exception = response.Responses[i].Exception;
            if (exception is FirebaseMessagingException fmEx)
            {
                if (fmEx.MessagingErrorCode == MessagingErrorCode.InvalidArgument ||
                    fmEx.MessagingErrorCode == MessagingErrorCode.Unregistered)
                {
                    // Supprimer le token invalide
                    await DeleteByFcmTokenAsync(tokens[i]);
                }
            }
        }
    }
}
```

**Avantages:**
- ✅ Nettoyage automatique
- ✅ Base de données propre
- ✅ Performance optimale

### Protection des credentials

**Fichier:** `firebase-credentials.json`

⚠️ **IMPORTANT:** Ce fichier contient la clé privée Firebase

**Bonnes pratiques:**
1. ✅ Ajouter à `.gitignore`
2. ✅ Ne JAMAIS commiter sur Git
3. ✅ Utiliser des variables d'environnement en production
4. ✅ Restreindre les permissions du fichier

**En production:**
```bash
# Chmod du fichier
chmod 600 firebase-credentials.json

# Ou utiliser une variable d'environnement
export GOOGLE_APPLICATION_CREDENTIALS="/path/to/firebase-credentials.json"
```

---

## 📊 MONITORING ET STATISTIQUES

### Requêtes SQL utiles

```sql
-- Total de devices enregistrés
SELECT COUNT(*) as TotalDevices FROM UserDevices WHERE Statut = 1;

-- Devices par type
SELECT DeviceType, COUNT(*) as Total
FROM UserDevices
WHERE Statut = 1
GROUP BY DeviceType;

-- Devices par utilisateur
SELECT 
    u.Email,
    COUNT(ud.IdUserDevice) as NombreDevices,
    MAX(ud.DateDerniereUtilisation) as DerniereUtilisation
FROM Utilisateurs u
LEFT JOIN UserDevices ud ON u.IdUtilisateur = ud.IdUtilisateur
WHERE ud.Statut = 1
GROUP BY u.Email
ORDER BY NombreDevices DESC;

-- Devices inactifs depuis plus de 30 jours
SELECT 
    u.Email,
    ud.DeviceType,
    ud.DateDerniereUtilisation
FROM UserDevices ud
JOIN Utilisateurs u ON ud.IdUtilisateur = u.IdUtilisateur
WHERE ud.Statut = 1
  AND TIMESTAMPDIFF(DAY, ud.DateDerniereUtilisation, NOW()) > 30;
```

### Métriques à suivre

```csharp
public class NotificationMetrics
{
    public int TotalDevicesActifs { get; set; }
    public int TotalUtilisateursAvecNotifications { get; set; }
    public Dictionary<string, int> DevicesParType { get; set; }
    public int NotificationsEnvoyeesAujourdHui { get; set; }
    public double TauxSucces { get; set; }
}
```

---

## 🛠️ TROUBLESHOOTING

### Problème 1 : Firebase non initialisé

**Erreur:**
```
❌ Erreur lors de l'initialisation de Firebase Admin SDK
```

**Solutions:**
1. Vérifier que `firebase-credentials.json` existe
2. Vérifier le chemin dans `appsettings.json`
3. Vérifier les permissions du fichier

---

### Problème 2 : Token FCM invalide

**Erreur:**
```
FirebaseMessagingException: The registration token is not a valid FCM registration token
```

**Solutions:**
1. Token expiré → Regénérer depuis l'app
2. Token malformé → Vérifier le format
3. Token d'un autre projet Firebase → Vérifier la configuration

---

### Problème 3 : Notification non reçue

**Checklist:**
- [ ] Device enregistré dans la BDD ?
- [ ] Token FCM valide ?
- [ ] Device statut = true ?
- [ ] Utilisateur statut = true ?
- [ ] Firebase initialisé correctement ?
- [ ] Application mobile/web a les bonnes permissions ?

---

## 📚 DOCUMENTATION POUR LE FRONTEND

### Configuration Firebase côté client

#### Android (Kotlin)
```kotlin
// build.gradle (app)
implementation 'com.google.firebase:firebase-messaging:23.0.0'

// Obtenir le token
FirebaseMessaging.getInstance().token.addOnCompleteListener { task ->
    if (task.isSuccessful) {
        val token = task.result
        // Envoyer lors de la connexion
        authentifier(email, password, token)
    }
}
```

#### iOS (Swift)
```swift
// AppDelegate.swift
import Firebase
import FirebaseMessaging

// Obtenir le token
Messaging.messaging().token { token, error in
    if let token = token {
        // Envoyer lors de la connexion
        authentifier(email: email, password: password, fcmToken: token)
    }
}
```

#### Web (JavaScript)
```javascript
// Firebase Web SDK
import { getMessaging, getToken } from "firebase/messaging";

const messaging = getMessaging();
getToken(messaging, { 
    vapidKey: 'YOUR_VAPID_KEY' 
}).then((currentToken) => {
    if (currentToken) {
        // Envoyer lors de la connexion
        authentifier(email, password, currentToken);
    }
});
```

### Format de connexion avec FCM

```javascript
const response = await fetch('http://localhost:5004/api/Utilisateur/authentifier', {
    method: 'POST',
    headers: {
        'Content-Type': 'application/json'
    },
    body: JSON.stringify({
        emailOuTelephone: 'etudiant@akademia.cd',
        motDePasse: '123456',
        fcmToken: currentToken,
        deviceType: 'Android',
        deviceModel: navigator.userAgent, // Pour web
        osVersion: 'Web'
    })
});
```

---

## 🚀 PROCHAINES ÉTAPES

### Priorité Haute 🔴

1. **Hooks automatiques** sur les événements importants
   - Nouvelle note → Notification étudiant
   - Nouveau message → Notification destinataire
   - Paiement confirmé → Notification étudiant

2. **Gestion des préférences** de notification
   - Table UserNotificationPreferences
   - Activer/désactiver par type
   - Horaires de silence

### Priorité Moyenne 🟡

3. **Statistiques d'envoi**
   - Nombre d'envois par jour
   - Taux de succès
   - Devices les plus actifs

4. **Nettoyage automatique**
   - Suppression des devices inactifs > 90 jours
   - Job planifié quotidien

### Priorité Basse 🟢

5. **Notifications programmées**
   - Rappels automatiques
   - Notifications récurrentes
   - Queue de notifications

6. **Templates de notifications**
   - Modèles prédéfinis
   - Personnalisation
   - Multilingue

---

## ✅ CHECKLIST D'IMPLÉMENTATION

- [x] Package FirebaseAdmin installé
- [x] Modèle UserDevice créé
- [x] Migration créée et appliquée
- [x] Service UserDeviceService implémenté
- [x] Service FirebaseNotificationService créé
- [x] Contrôleurs créés (UserDevice + NotificationPush)
- [x] Authentification modifiée
- [x] Firebase initialisé au démarrage
- [x] Fichier de credentials créé
- [x] Configuration dans appsettings.json
- [ ] Tests manuels effectués
- [ ] Intégration avec le système de Notification existant
- [ ] Hooks automatiques sur événements

---

**Date de création:** 10 Octobre 2025  
**Version:** 1.0  
**Status:** ✅ Implémenté - Prêt pour les tests  

---

*Système de notifications push Firebase intégré à AkademiaAPI*

