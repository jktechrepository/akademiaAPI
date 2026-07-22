# 🔔 GUIDE COMPLET - TEST DES NOTIFICATIONS AKADEMIA

## 📋 Table des Matières

1. [Vue d'ensemble](#vue-densemble)
2. [Prérequis](#prérequis)
3. [Architecture des notifications](#architecture-des-notifications)
4. [Test des notifications BDD](#test-des-notifications-bdd)
5. [Test Firebase (Push Mobile)](#test-firebase-push-mobile)
6. [Test SignalR (Temps Réel)](#test-signalr-temps-réel)
7. [Scénarios de test complets](#scénarios-de-test-complets)
8. [Dépannage](#dépannage)

---

## 📊 VUE D'ENSEMBLE

AkademiaAPI dispose de **3 systèmes de notifications complémentaires** :

| Système | Usage | Avantages |
|---------|-------|-----------|
| **Base de Données** | Persistance et historique | Traçabilité, consultation ultérieure |
| **Firebase FCM** | Notifications push mobiles | Reçues même app fermée |
| **SignalR** | Notifications temps réel web | Instantané pour les apps web |

### 🎯 Workflow Recommandé

```
Événement
    ↓
1. Créer notification en BDD (traçabilité)
    ↓
2. Envoyer via FCM (si device mobile)
    ↓
3. Envoyer via SignalR (si connecté web)
    ↓
Utilisateur reçoit sur tous ses devices
```

---

## ✅ PRÉREQUIS

### 1. Backend (API)

```bash
# Lancer l'API
cd G:\KelasiNaBiso\AkademiaAPI
dotnet run
```

✅ API doit être accessible sur:
- HTTP: `http://localhost:5004`
- HTTPS: `https://localhost:7104`

### 2. Firebase (pour FCM)

✅ Vérifier que le fichier existe: `firebase-credentials.json`
✅ Dans les logs au démarrage, vous devez voir:
```
✅ Firebase Admin SDK initialisé avec succès
```

### 3. Base de Données

✅ MySQL doit être lancé
✅ Base de données `akademiaDb` doit exister
✅ Au moins un utilisateur créé (Super-Admin par défaut)

### 4. Outils de Test

- **VS Code** avec extension REST Client (pour fichiers .http)
- **Postman** (alternative)
- **Navigateur web** (pour test SignalR)

---

## 🗄️ ARCHITECTURE DES NOTIFICATIONS

### Modèle Notification (BDD)

```csharp
public class Notification
{
    public int IdNotification { get; set; }
    public string Titre { get; set; }
    public string Contenu { get; set; }
    public string TypeNotification { get; set; }  // info, success, warning, error
    public bool EstLue { get; set; }
    public DateTime DateCreation { get; set; }
    public string? LienAction { get; set; }
    public string? Icone { get; set; }
    
    // Relations
    public int? IdExpediteur { get; set; }
    public int? IdDestinataire { get; set; }
    public int? IdSite { get; set; }
    public int? IdPromotion { get; set; }
    public int? IdEtudiant { get; set; }
    public int? IdCours { get; set; }
}
```

### Endpoints Disponibles

#### 📬 Notifications BDD
```
GET    /api/Notification                                    - Liste toutes
GET    /api/Notification/{id}                              - Par ID
GET    /api/Notification/destinataire/{id}                 - Par destinataire
GET    /api/Notification/destinataire/{id}/non-lues        - Non lues
GET    /api/Notification/destinataire/{id}/nombre-non-lues - Compteur
POST   /api/Notification                                    - Créer
PUT    /api/Notification/{id}/marquer-lue                  - Marquer lue
DELETE /api/Notification/{id}                              - Supprimer
```

#### 📱 Notifications Push (FCM)
```
POST /api/NotificationPush/utilisateur/{id}   - À un utilisateur
POST /api/NotificationPush/role/{id}          - À un rôle
POST /api/NotificationPush/universite/{id}    - À une université
POST /api/NotificationPush/token              - À un token spécifique
POST /api/NotificationPush/avancee            - Notification avancée
```

#### 🔄 Notifications Temps Réel (SignalR)
```
Hub URL: /hubs/notifications

Méthodes serveur → client:
- ReceiveNotification    : Nouvelle notification
- StatusChanged          : Changement de statut
- NewMessage            : Nouveau message
- NewGrade              : Nouvelle note

Méthodes client → serveur:
- JoinGroup(groupName)              : Rejoindre groupe
- LeaveGroup(groupName)             : Quitter groupe
- MarkNotificationAsRead(id)        : Marquer lue
- GetConnectionStatus()             : Statut connexion
```

---

## 🧪 TEST DES NOTIFICATIONS BDD

### Étape 1: S'authentifier

Ouvrez `TEST_NOTIFICATIONS_COMPLET.http` dans VS Code

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOrDefaultUsername": "superadmin@akademia.cd",
  "motDePasse": "Super-Admin"
}
```

✅ Résultat attendu:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "utilisateur": {...},
  "expiresIn": 1440
}
```

### Étape 2: Créer une notification

```http
POST http://localhost:5004/api/Notification
Content-Type: application/json

{
  "titre": "Test de notification",
  "contenu": "Ceci est une notification de test",
  "typeNotification": "info",
  "idExpediteur": 1,
  "idDestinataire": 1
}
```

✅ Résultat attendu: Notification créée avec ID

### Étape 3: Consulter les notifications

```http
# Toutes les notifications d'un utilisateur
GET http://localhost:5004/api/Notification/destinataire/1

# Uniquement les non lues
GET http://localhost:5004/api/Notification/destinataire/1/non-lues

# Nombre de non lues
GET http://localhost:5004/api/Notification/destinataire/1/nombre-non-lues
```

### Étape 4: Marquer comme lue

```http
PUT http://localhost:5004/api/Notification/1/marquer-lue
```

### ✅ Tests à effectuer

- [x] Créer notification utilisateur → utilisateur
- [x] Créer notification pour un site
- [x] Créer notification pour une promotion
- [x] Récupérer notifications non lues
- [x] Marquer comme lue
- [x] Marquer toutes comme lues
- [x] Supprimer une notification

---

## 📱 TEST FIREBASE (PUSH MOBILE)

### Étape 1: Obtenir un Token FCM

**Important**: Le token FCM doit venir d'une vraie application mobile ou web.

Pour tester sans app mobile, utilisez l'option de connexion avec token:

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOrDefaultUsername": "superadmin@akademia.cd",
  "motDePasse": "Super-Admin",
  "fcmToken": "VOTRE_TOKEN_FCM_ICI",
  "deviceType": "Android",
  "deviceModel": "Samsung Galaxy S23",
  "osVersion": "Android 14"
}
```

### Étape 2: Vérifier l'enregistrement du device

```http
GET http://localhost:5004/api/UserDevice/utilisateur/1
```

✅ Vous devriez voir votre device enregistré

### Étape 3: Envoyer une notification push

```http
POST http://localhost:5004/api/NotificationPush/utilisateur/1
Content-Type: application/json

{
  "titre": "🔔 Test de notification push",
  "corps": "Si vous voyez cette notification sur votre mobile, ça marche !",
  "donnees": {
    "type": "test",
    "action": "open_app"
  }
}
```

### Étape 4: Tests par groupe

#### À tous les étudiants (Role ID = 4)
```http
POST http://localhost:5004/api/NotificationPush/role/4
Content-Type: application/json

{
  "titre": "📚 Nouveaux cours",
  "corps": "Les cours sont disponibles",
  "donnees": {
    "type": "cours"
  }
}
```

#### À toute l'université
```http
POST http://localhost:5004/api/NotificationPush/universite/1
Content-Type: application/json

{
  "titre": "🎉 Événement",
  "corps": "Grande conférence demain",
  "donnees": {
    "type": "evenement"
  }
}
```

### ✅ Tests à effectuer

- [x] Enregistrer un device
- [x] Envoyer notification à un utilisateur
- [x] Envoyer à tous les étudiants
- [x] Envoyer à tous les enseignants
- [x] Envoyer à toute l'université
- [x] Notification avancée (avec image)
- [x] Vérifier désactivation tokens invalides

---

## 🔄 TEST SIGNALR (TEMPS RÉEL)

### Méthode 1: Page HTML de Test (Recommandé)

#### Étape 1: Obtenir un token JWT

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOrDefaultUsername": "superadmin@akademia.cd",
  "motDePasse": "Super-Admin"
}
```

Copiez le token reçu.

#### Étape 2: Ouvrir la page de test

1. Ouvrez `test-signalr-client.html` dans votre navigateur
2. Collez votre token JWT dans le champ prévu
3. Cliquez sur "🔌 Connecter"

✅ Vous devriez voir: **🟢 Connecté**

#### Étape 3: Rejoindre des groupes

Dans la page HTML:
1. Sélectionnez un groupe (ex: `user_1`, `site_1`)
2. Cliquez sur "➕ Rejoindre"
3. Le groupe apparaît dans la liste

#### Étape 4: Tester les notifications

Depuis VS Code ou Postman, envoyez une notification via l'API:

```http
POST http://localhost:5004/api/Notification
Content-Type: application/json

{
  "titre": "🔔 Test SignalR",
  "contenu": "Vous devriez voir cette notification en temps réel !",
  "typeNotification": "info",
  "idExpediteur": 1,
  "idDestinataire": 1
}
```

✅ La notification doit apparaître **instantanément** dans la page HTML !

### Méthode 2: Code JavaScript

```javascript
// Installer le client SignalR
// npm install @microsoft/signalr

import * as signalR from "@microsoft/signalr";

const token = "VOTRE_TOKEN_JWT";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:7104/hubs/notifications", {
        accessTokenFactory: () => token
    })
    .withAutomaticReconnect()
    .build();

// Écouter les notifications
connection.on("ReceiveNotification", (notification) => {
    console.log("📬 Notification reçue:", notification);
    alert(`${notification.title}: ${notification.message}`);
});

// Démarrer
await connection.start();
console.log("✅ Connecté !");

// Rejoindre un groupe
await connection.invoke("JoinGroup", "site_1");
```

### ✅ Tests à effectuer

- [x] Connexion au hub avec JWT
- [x] Rejoindre un groupe
- [x] Recevoir notification en temps réel
- [x] Quitter un groupe
- [x] Tester reconnexion automatique
- [x] Vérifier les événements (NewGrade, NewMessage, etc.)

---

## 🎬 SCÉNARIOS DE TEST COMPLETS

### Scénario 1: Nouvelle Note Publiée

**Objectif**: Notifier un étudiant qu'une nouvelle note est disponible

#### 1. Créer notification BDD
```http
POST http://localhost:5004/api/Notification
Content-Type: application/json

{
  "titre": "📝 Nouvelle note - Mathématiques",
  "contenu": "Votre note pour l'examen est disponible : 16/20",
  "typeNotification": "success",
  "idExpediteur": 1,
  "idDestinataire": 2,
  "idEtudiant": 1,
  "idCours": 1,
  "lienAction": "/notes/1"
}
```

#### 2. Envoyer push mobile
```http
POST http://localhost:5004/api/NotificationPush/utilisateur/2
Content-Type: application/json

{
  "titre": "📝 Nouvelle note disponible",
  "corps": "Mathématiques : 16/20",
  "donnees": {
    "type": "nouvelle_note",
    "action": "ouvrir_notes",
    "idNote": "1"
  }
}
```

✅ **Résultat attendu**:
- Notification enregistrée en BDD ✓
- Push reçu sur le mobile ✓
- Si connecté en web, notification temps réel ✓

### Scénario 2: Absence Détectée

**Objectif**: Notifier étudiant ET parent d'une absence

#### 1. Notification à l'étudiant
```http
POST http://localhost:5004/api/Notification
Content-Type: application/json

{
  "titre": "⚠️ Absence enregistrée",
  "contenu": "Vous avez été marqué absent au cours de Physique",
  "typeNotification": "warning",
  "idExpediteur": 1,
  "idDestinataire": 2,
  "idEtudiant": 1,
  "idCours": 2
}
```

#### 2. Push à l'étudiant
```http
POST http://localhost:5004/api/NotificationPush/utilisateur/2
Content-Type: application/json

{
  "titre": "⚠️ Absence",
  "corps": "Vous êtes absent au cours de Physique",
  "donnees": {
    "type": "absence",
    "cours": "Physique"
  }
}
```

### Scénario 3: Annonce Générale

**Objectif**: Notifier toute une promotion

#### 1. Créer notification pour la promotion
```http
POST http://localhost:5004/api/Notification
Content-Type: application/json

{
  "titre": "📢 Examen reporté",
  "contenu": "L'examen de Chimie est reporté au 29/10",
  "typeNotification": "warning",
  "idExpediteur": 1,
  "idPromotion": 1
}
```

#### 2. Push à tous les étudiants de la promotion

*Note: Cela nécessiterait une logique métier pour récupérer tous les étudiants*

---

## 🐛 DÉPANNAGE

### Problème: Firebase non initialisé

**Symptôme**: 
```
❌ Erreur lors de l'initialisation de Firebase Admin SDK
```

**Solution**:
1. Vérifier que `firebase-credentials.json` existe à la racine
2. Vérifier les permissions du fichier
3. Vérifier le contenu du fichier (JSON valide)

### Problème: SignalR ne se connecte pas

**Symptôme**: Erreur 401 Unauthorized

**Solution**:
1. Vérifier que le token JWT est valide
2. Vérifier que le token n'est pas expiré (24h)
3. Se réauthentifier pour obtenir un nouveau token

### Problème: Notifications push non reçues

**Symptôme**: API dit "envoyé" mais rien ne s'affiche

**Solution**:
1. Vérifier qu'un device actif existe:
   ```http
   GET http://localhost:5004/api/UserDevice/utilisateur/1
   ```
2. Vérifier que le token FCM est valide
3. Vérifier les logs de l'API
4. Pour un vrai test mobile, utiliser une vraie app Firebase

### Problème: Notifications BDD non créées

**Symptôme**: Erreur 500 lors de la création

**Solution**:
1. Vérifier que la base de données est accessible
2. Vérifier que les IDs (IdExpediteur, IdDestinataire) existent
3. Vérifier les logs de l'API

---

## 📊 RÉSUMÉ DES TESTS

### Checklist Complète

#### Notifications BDD ✅
- [ ] Créer notification simple
- [ ] Créer notification avec relations (site, promotion, cours)
- [ ] Récupérer toutes les notifications
- [ ] Récupérer notifications non lues
- [ ] Marquer comme lue
- [ ] Marquer toutes comme lues
- [ ] Toggle statut
- [ ] Supprimer notification

#### Firebase FCM ✅
- [ ] Enregistrer un device
- [ ] Envoyer à un utilisateur
- [ ] Envoyer à un token spécifique
- [ ] Envoyer par rôle (étudiants, enseignants)
- [ ] Envoyer par université
- [ ] Notification avancée (image, son)
- [ ] Vérifier désactivation anciens devices

#### SignalR Temps Réel ✅
- [ ] Se connecter au hub avec JWT
- [ ] Rejoindre un groupe
- [ ] Recevoir notification temps réel
- [ ] Tester événements personnalisés (NewGrade, NewMessage)
- [ ] Quitter un groupe
- [ ] Vérifier reconnexion automatique

#### Scénarios Métier ✅
- [ ] Nouvelle note publiée (étudiant notifié)
- [ ] Absence détectée (étudiant + parent)
- [ ] Paiement confirmé
- [ ] Annonce à une promotion
- [ ] Événement à toute l'université

---

## 🚀 COMMANDES RAPIDES

### Lancer l'API
```bash
cd G:\KelasiNaBiso\AkademiaAPI
dotnet run
```

### Vérifier la santé de l'API
```bash
curl http://localhost:5004/health
```

### Ouvrir la page de test SignalR
```bash
# Double-cliquez sur test-signalr-client.html
```

---

## 📚 RESSOURCES

- **Fichier de tests**: `TEST_NOTIFICATIONS_COMPLET.http`
- **Page test SignalR**: `test-signalr-client.html`
- **Documentation Firebase**: [Firebase Cloud Messaging](https://firebase.google.com/docs/cloud-messaging)
- **Documentation SignalR**: [ASP.NET Core SignalR](https://docs.microsoft.com/en-us/aspnet/core/signalr)

---

## 🎯 PROCHAINES ÉTAPES

1. ✅ Tester tous les endpoints BDD
2. ✅ Configurer un device mobile réel
3. ✅ Tester SignalR avec une vraie app web
4. 📝 Implémenter la logique métier complète
5. 🔔 Configurer les notifications automatiques sur événements

---

**Bon test ! 🚀**

Si vous rencontrez des problèmes, consultez la section Dépannage ou vérifiez les logs de l'API.

