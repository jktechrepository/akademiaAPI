# 🔔 Documentation SignalR - AkademiaAPI

## Table des matières
1. [Introduction](#introduction)
2. [Architecture](#architecture)
3. [Configuration](#configuration)
4. [Utilisation côté serveur](#utilisation-côté-serveur)
5. [Utilisation côté client](#utilisation-côté-client)
6. [Événements disponibles](#événements-disponibles)
7. [Gestion des groupes](#gestion-des-groupes)
8. [Tests](#tests)
9. [Déploiement](#déploiement)
10. [Dépannage](#dépannage)

---

## Introduction

SignalR est une bibliothèque ASP.NET Core qui permet d'ajouter des fonctionnalités en temps réel à votre application. Dans AkademiaAPI, SignalR est utilisé pour envoyer des **notifications push instantanées** aux utilisateurs connectés.

### Avantages de SignalR dans AkademiaAPI

- ✅ **Notifications instantanées** : Les utilisateurs reçoivent les notifications sans actualiser la page
- ✅ **Bi-directionnel** : Communication serveur ↔ client en temps réel
- ✅ **Groupes** : Envoi de notifications ciblées (site, promotion, etc.)
- ✅ **Reconnexion automatique** : Gestion intelligente des déconnexions
- ✅ **Authentification JWT** : Sécurisé avec votre système d'authentification existant
- ✅ **Compatible avec Firebase** : Complémentaire à FCM pour les notifications mobiles

### Architecture hybride recommandée

```
┌─────────────────────────────────────────────────┐
│           Événement dans l'API                  │
│    (Nouvelle note, présence, message, etc.)     │
└──────────────────┬──────────────────────────────┘
                   │
                   ├──────────────┬────────────────┐
                   │              │                │
                   ▼              ▼                ▼
            ┌──────────┐   ┌──────────┐    ┌──────────┐
            │ SignalR  │   │   FCM    │    │ Base de  │
            │  (Hub)   │   │ (Mobile) │    │  données │
            └──────────┘   └──────────┘    └──────────┘
                   │              │
                   ▼              ▼
            ┌──────────┐   ┌──────────┐
            │ Clients  │   │ App      │
            │   Web    │   │  Mobile  │
            │ connectés│   │ (offline)│
            └──────────┘   └──────────┘
```

---

## Architecture

### Fichiers créés

```
akademiaAPI/
├── Hubs/
│   └── NotificationHub.cs                    # Hub SignalR principal
├── Services/
│   ├── SignalRNotificationService.cs         # Service d'envoi SignalR
│   └── Repositories/
│       └── ISignalRNotificationService.cs    # Interface du service
├── Program.cs                                 # Configuration SignalR
├── test-signalr-notifications.http           # Tests API
└── test-signalr-client.html                  # Client de test interactif
```

### Composants

#### 1. **NotificationHub** (`Hubs/NotificationHub.cs`)
- Point d'entrée pour les connexions WebSocket
- Gère les connexions/déconnexions
- Gère les groupes d'utilisateurs
- Sécurisé avec `[Authorize]`

#### 2. **SignalRNotificationService** (`Services/SignalRNotificationService.cs`)
- Service pour envoyer des notifications
- Méthodes pour cibler des utilisateurs/groupes
- Intégration avec les modèles existants

#### 3. **NotificationService** (Modifié)
- Intégration automatique avec SignalR
- Envoi automatique lors de la création de notifications

---

## Configuration

### 1. Configuration dans `Program.cs`

SignalR est déjà configuré dans votre `Program.cs` :

```csharp
// Ajouter SignalR
builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = builder.Environment.IsDevelopment();
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
    options.HandshakeTimeout = TimeSpan.FromSeconds(15);
});

// Enregistrer le service
builder.Services.AddScoped<ISignalRNotificationService, SignalRNotificationService>();

// Mapper le hub
app.MapHub<NotificationHub>("/hubs/notifications");
```

### 2. Authentification JWT avec SignalR

L'authentification JWT est configurée pour accepter le token via query string :

```csharp
OnMessageReceived = context =>
{
    var accessToken = context.Request.Query["access_token"];
    var path = context.HttpContext.Request.Path;
    
    if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
    {
        context.Token = accessToken;
    }
    
    return Task.CompletedTask;
}
```

### 3. CORS

Le CORS est configuré pour permettre les connexions SignalR :

```csharp
policy.SetIsOriginAllowed(origin => true)
      .AllowAnyHeader()
      .AllowAnyMethod()
      .AllowCredentials(); // Requis pour SignalR
```

---

## Utilisation côté serveur

### 1. Injection du service

Dans vos controllers ou services, injectez `ISignalRNotificationService` :

```csharp
public class MonController : ControllerBase
{
    private readonly ISignalRNotificationService _signalRService;
    
    public MonController(ISignalRNotificationService signalRService)
    {
        _signalRService = signalRService;
    }
}
```

### 2. Envoyer une notification à un utilisateur

```csharp
// Créer une notification
var notification = new Notification
{
    TitreNotification = "Nouvelle note disponible",
    ContenuNotification = "Votre note de Mathématiques a été publiée",
    TypeNotification = "note",
    Priorite = "haute",
    IdDestinataire = userId
};

// Envoyer via SignalR
await _signalRService.SendNotificationToUserAsync(userId, notification);
```

### 3. Envoyer à plusieurs utilisateurs

```csharp
var userIds = new List<int> { 1, 2, 3, 4, 5 };
await _signalRService.SendNotificationToUsersAsync(userIds, notification);
```

### 4. Envoyer à un groupe (site, promotion, etc.)

```csharp
// À tout un site
await _signalRService.SendNotificationToSiteAsync(siteId, notification);

// À une promotion
await _signalRService.SendNotificationToPromotionAsync(promotionId, notification);

// À une université
await _signalRService.SendNotificationToUniversiteAsync(universiteId, notification);

// À tous les utilisateurs
await _signalRService.SendNotificationToAllAsync(notification);
```

### 5. Notifications personnalisées

```csharp
// Notification simple
await _signalRService.SendCustomNotificationAsync(
    userId: 1,
    title: "Bienvenue !",
    message: "Votre compte a été créé avec succès",
    type: "success"
);

// Notification de changement de statut
await _signalRService.NotifyStatusChangeAsync(
    userId: 1,
    entityType: "Paiement",
    entityId: 123,
    newStatus: "Validé"
);

// Notification de nouveau message
await _signalRService.NotifyNewMessageAsync(
    recipientId: 1,
    senderId: 2,
    senderName: "Jean Dupont",
    messageContent: "Bonjour, avez-vous reçu mon email ?"
);

// Notification de nouvelle note
await _signalRService.NotifyNewGradeAsync(
    studentId: 1,
    courseName: "Mathématiques",
    grade: 15.5M
);
```

### 6. Intégration automatique

Le `NotificationService` est déjà intégré avec SignalR. Quand vous créez une notification :

```csharp
var notificationService = serviceProvider.GetService<INotificationRepository>();

var notification = await notificationService.CreateAsync(new Notification
{
    TitreNotification = "Test",
    ContenuNotification = "Message de test",
    IdDestinataire = 1
});

// SignalR envoie automatiquement la notification ! ✨
```

---

## Utilisation côté client

### 1. Installation (JavaScript/TypeScript)

```bash
npm install @microsoft/signalr
```

### 2. Connexion au hub

```javascript
import * as signalR from "@microsoft/signalr";

const token = "votre_jwt_token_ici";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:7104/hubs/notifications", {
        accessTokenFactory: () => token
    })
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Information)
    .build();
```

### 3. Écouter les événements

```javascript
// Recevoir des notifications
connection.on("ReceiveNotification", (notification) => {
    console.log("📬 Nouvelle notification:", notification);
    
    // Afficher une notification
    showNotification(notification.title, notification.message);
});

// Changements de statut
connection.on("StatusChanged", (statusData) => {
    console.log("📊 Statut changé:", statusData);
    updateUI(statusData.entityType, statusData.entityId, statusData.newStatus);
});

// Nouveaux messages
connection.on("NewMessage", (messageData) => {
    console.log("💬 Nouveau message:", messageData);
    addMessageToChat(messageData);
});

// Nouvelles notes
connection.on("NewGrade", (gradeData) => {
    console.log("📝 Nouvelle note:", gradeData);
    showGradeNotification(gradeData.courseName, gradeData.grade);
});
```

### 4. Démarrer la connexion

```javascript
connection.start()
    .then(() => {
        console.log("✅ Connecté au hub SignalR");
        
        // Rejoindre des groupes
        connection.invoke("JoinGroup", "site_1");
        connection.invoke("JoinGroup", "promotion_1");
    })
    .catch(err => console.error("❌ Erreur:", err));
```

### 5. Gestion des reconnexions

```javascript
connection.onreconnecting(() => {
    console.log("🟡 Reconnexion...");
    showReconnectingIndicator();
});

connection.onreconnected(() => {
    console.log("🟢 Reconnecté!");
    hideReconnectingIndicator();
});

connection.onclose(() => {
    console.log("⚫ Connexion fermée");
    showDisconnectedMessage();
});
```

### 6. Envoyer des commandes

```javascript
// Rejoindre un groupe
await connection.invoke("JoinGroup", "site_1");

// Quitter un groupe
await connection.invoke("LeaveGroup", "site_1");

// Marquer comme lu
await connection.invoke("MarkNotificationAsRead", notificationId);

// Obtenir le statut
await connection.invoke("GetConnectionStatus");
```

### 7. Exemple React

```jsx
import { useEffect, useState } from 'react';
import * as signalR from '@microsoft/signalr';

function NotificationComponent({ token }) {
    const [connection, setConnection] = useState(null);
    const [notifications, setNotifications] = useState([]);

    useEffect(() => {
        const newConnection = new signalR.HubConnectionBuilder()
            .withUrl(`${process.env.REACT_APP_API_URL}/hubs/notifications`, {
                accessTokenFactory: () => token
            })
            .withAutomaticReconnect()
            .build();

        setConnection(newConnection);
    }, [token]);

    useEffect(() => {
        if (connection) {
            connection.start()
                .then(() => {
                    console.log('Connected!');
                    
                    connection.on('ReceiveNotification', (notification) => {
                        setNotifications(prev => [notification, ...prev]);
                        
                        // Notification native du navigateur
                        if (Notification.permission === 'granted') {
                            new Notification(notification.title, {
                                body: notification.message
                            });
                        }
                    });
                })
                .catch(err => console.error('Connection error:', err));
        }

        return () => {
            if (connection) {
                connection.stop();
            }
        };
    }, [connection]);

    return (
        <div>
            <h2>Notifications en temps réel</h2>
            {notifications.map((notif, index) => (
                <div key={index} className="notification-item">
                    <h3>{notif.title}</h3>
                    <p>{notif.message}</p>
                </div>
            ))}
        </div>
    );
}
```

---

## Événements disponibles

### Événements Serveur → Client

| Événement | Description | Données |
|-----------|-------------|---------|
| `ReceiveNotification` | Nouvelle notification | `{ id, title, message, type, priority, isRead, dateCreation, expediteur, metadata }` |
| `StatusChanged` | Changement de statut | `{ entityType, entityId, newStatus, timestamp }` |
| `NewMessage` | Nouveau message | `{ senderId, senderName, message, timestamp }` |
| `NewGrade` | Nouvelle note | `{ courseName, grade, timestamp }` |
| `JoinedGroup` | Confirmation d'adhésion | `groupName` |
| `LeftGroup` | Confirmation de départ | `groupName` |
| `ConnectionStatus` | Statut de connexion | `{ Connected, UserId, UserName, ConnectionId, Timestamp }` |
| `NotificationMarkedAsRead` | Confirmation de lecture | `notificationId` |

### Méthodes Client → Serveur

| Méthode | Description | Paramètres |
|---------|-------------|-----------|
| `JoinGroup(groupName)` | Rejoindre un groupe | `string groupName` |
| `LeaveGroup(groupName)` | Quitter un groupe | `string groupName` |
| `MarkNotificationAsRead(id)` | Marquer comme lue | `int notificationId` |
| `GetConnectionStatus()` | Obtenir le statut | Aucun |

---

## Gestion des groupes

### Groupes disponibles

Les groupes permettent d'envoyer des notifications ciblées :

- `user_{userId}` : Utilisateur spécifique (automatique)
- `site_{siteId}` : Tous les utilisateurs d'un site
- `promotion_{promotionId}` : Tous les étudiants d'une promotion
- `universite_{universiteId}` : Tous les utilisateurs d'une université
- `cours_{coursId}` : Tous les participants d'un cours

### Adhésion automatique

Quand un utilisateur se connecte, il est automatiquement ajouté à :
- Son groupe utilisateur : `user_{userId}`

### Adhésion manuelle

Le client peut rejoindre d'autres groupes :

```javascript
// Rejoindre le groupe de son site
await connection.invoke("JoinGroup", "site_1");

// Rejoindre le groupe de sa promotion
await connection.invoke("JoinGroup", "promotion_1");
```

### Exemple d'usage

```csharp
// Envoyer une notification à tout un site
await _signalRService.SendNotificationToSiteAsync(siteId, new Notification {
    TitreNotification = "Fermeture exceptionnelle",
    ContenuNotification = "Le site sera fermé demain",
    TypeNotification = "annonce",
    Priorite = "haute"
});

// Les clients ayant rejoint "site_1" recevront la notification
```

---

## Tests

### 1. Client de test HTML

Ouvrez `test-signalr-client.html` dans votre navigateur :

```bash
# Démarrer l'API
dotnet run

# Ouvrir le fichier dans un navigateur
start test-signalr-client.html  # Windows
open test-signalr-client.html   # macOS
xdg-open test-signalr-client.html  # Linux
```

### 2. Tests avec .http

Utilisez `test-signalr-notifications.http` avec l'extension REST Client de VS Code :

1. Obtenir un token JWT (endpoint Login)
2. Créer des notifications
3. Observer les notifications en temps réel dans le client HTML

### 3. Tests unitaires

```csharp
[Fact]
public async Task SendNotificationToUser_ShouldSucceed()
{
    // Arrange
    var mockHubContext = new Mock<IHubContext<NotificationHub>>();
    var service = new SignalRNotificationService(mockHubContext.Object, logger);
    
    var notification = new Notification
    {
        TitreNotification = "Test",
        ContenuNotification = "Message de test"
    };
    
    // Act
    await service.SendNotificationToUserAsync(1, notification);
    
    // Assert
    mockHubContext.Verify(/* ... */);
}
```

---

## Déploiement

### 1. Configuration de production

Dans `appsettings.Production.json` :

```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://votredomaine.com",
      "https://app.votredomaine.com"
    ]
  }
}
```

### 2. HTTPS requis

SignalR fonctionne mieux avec HTTPS. Assurez-vous d'avoir un certificat SSL valide.

### 3. WebSocket

SignalR utilise WebSocket quand disponible. Assurez-vous que votre serveur/reverse proxy supporte WebSocket :

#### IIS
```xml
<webSocket enabled="true" />
```

#### Nginx
```nginx
location /hubs/ {
    proxy_pass https://localhost:7104;
    proxy_http_version 1.1;
    proxy_set_header Upgrade $http_upgrade;
    proxy_set_header Connection "upgrade";
    proxy_set_header Host $host;
    proxy_cache_bypass $http_upgrade;
}
```

#### Apache
```apache
<Location "/hubs/">
    ProxyPass "wss://localhost:7104/hubs/"
    ProxyPassReverse "wss://localhost:7104/hubs/"
</Location>
```

### 4. Azure / Cloud

SignalR est compatible avec :
- Azure SignalR Service (recommandé pour scale-out)
- AWS (avec ALB configuré pour WebSocket)
- Google Cloud Platform

---

## Dépannage

### Problème : Connexion refusée

**Solution** : Vérifiez que le token JWT est valide et passé correctement :

```javascript
.withUrl("https://localhost:7104/hubs/notifications", {
    accessTokenFactory: () => token  // ← Vérifier que 'token' n'est pas vide
})
```

### Problème : CORS Error

**Solution** : Vérifiez que `AllowCredentials()` est activé dans la config CORS.

### Problème : Déconnexions fréquentes

**Solution** : Ajustez les timeouts dans `Program.cs` :

```csharp
builder.Services.AddSignalR(options =>
{
    options.KeepAliveInterval = TimeSpan.FromSeconds(10);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
});
```

### Problème : Notifications non reçues

**Vérifications** :
1. L'utilisateur est-il connecté au hub ?
2. L'utilisateur a-t-il rejoint le bon groupe ?
3. Le `IdDestinataire` correspond-il au `userId` du token JWT ?

**Debug** :
```csharp
_logger.LogInformation($"Sending notification to user {userId}");
```

### Problème : Performance avec beaucoup d'utilisateurs

**Solution** : Utilisez Azure SignalR Service pour le scale-out automatique.

---

## Exemples avancés

### 1. Notification avec accusé de réception

```javascript
// Client
connection.on("ReceiveNotification", async (notification) => {
    // Afficher la notification
    showNotification(notification);
    
    // Accuser réception
    await connection.invoke("MarkNotificationAsRead", notification.id);
});
```

### 2. Indicateur "utilisateur en ligne"

```csharp
// Hub
public override async Task OnConnectedAsync()
{
    var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    // Notifier les autres que cet utilisateur est en ligne
    await Clients.All.SendAsync("UserOnline", userId);
    
    await base.OnConnectedAsync();
}
```

### 3. Chat en temps réel

```csharp
// Hub method
public async Task SendMessage(string recipientId, string message)
{
    await Clients.Group($"user_{recipientId}")
        .SendAsync("ReceiveMessage", new {
            SenderId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            Message = message,
            Timestamp = DateTime.UtcNow
        });
}
```

---

## Ressources

- [Documentation officielle SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr/)
- [SignalR JavaScript Client](https://www.npmjs.com/package/@microsoft/signalr)
- [Azure SignalR Service](https://azure.microsoft.com/en-us/services/signalr-service/)

---

## Support

Pour toute question ou problème, consultez :
- Les logs dans `logs/` (activés par Serilog)
- La console du navigateur (côté client)
- Le client de test HTML (`test-signalr-client.html`)

---

**✨ SignalR est maintenant configuré et prêt à l'emploi dans AkademiaAPI !**

