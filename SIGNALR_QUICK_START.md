# 🚀 SignalR Quick Start - AkademiaAPI

## ✅ Ce qui a été fait

### 1. **Hub SignalR créé**
- ✅ `Hubs/NotificationHub.cs` - Hub principal pour les notifications
- ✅ Authentification JWT intégrée
- ✅ Gestion des groupes d'utilisateurs

### 2. **Service SignalR implémenté**
- ✅ `Services/SignalRNotificationService.cs` - Service d'envoi
- ✅ `Services/Repositories/ISignalRNotificationService.cs` - Interface
- ✅ Méthodes pour envoyer à un utilisateur, plusieurs utilisateurs, groupes

### 3. **Configuration complète**
- ✅ `Program.cs` mis à jour avec SignalR
- ✅ CORS configuré pour SignalR
- ✅ Authentification JWT via query string
- ✅ Hub mappé à `/hubs/notifications`

### 4. **Intégration automatique**
- ✅ `NotificationService` modifié pour envoyer automatiquement via SignalR
- ✅ Les notifications créées sont envoyées en temps réel

### 5. **Tests et documentation**
- ✅ `test-signalr-notifications.http` - Tests API
- ✅ `test-signalr-client.html` - Client de test interactif
- ✅ `SIGNALR_DOCUMENTATION.md` - Documentation complète

---

## 🎯 Démarrage rapide

### 1. Lancer l'API

```bash
dotnet run
```

L'API démarre sur :
- HTTPS: `https://localhost:7104`
- HTTP: `http://localhost:5004`

Le hub SignalR est accessible à : `https://localhost:7104/hubs/notifications`

### 2. Tester avec le client HTML

1. Ouvrir `test-signalr-client.html` dans un navigateur
2. Se connecter à l'API pour obtenir un token JWT
3. Coller le token dans le client
4. Cliquer sur "Se connecter"
5. Créer des notifications via l'API

### 3. Test rapide avec .http

1. Ouvrir `test-signalr-notifications.http` dans VS Code
2. Exécuter la requête de login (étape 1)
3. Copier le token reçu
4. Remplacer `YOUR_JWT_TOKEN_HERE` par le token
5. Exécuter les requêtes de création de notification

---

## 📋 Endpoints disponibles

### Hub SignalR
```
wss://localhost:7104/hubs/notifications?access_token=YOUR_JWT_TOKEN
```

### Méthodes Hub (Client → Serveur)
- `JoinGroup(groupName)` - Rejoindre un groupe
- `LeaveGroup(groupName)` - Quitter un groupe
- `MarkNotificationAsRead(notificationId)` - Marquer comme lue
- `GetConnectionStatus()` - Obtenir le statut de connexion

### Événements Hub (Serveur → Client)
- `ReceiveNotification` - Nouvelle notification
- `StatusChanged` - Changement de statut
- `NewMessage` - Nouveau message
- `NewGrade` - Nouvelle note
- `JoinedGroup` - Confirmation d'adhésion
- `LeftGroup` - Confirmation de départ

---

## 💻 Utilisation côté serveur

### Envoyer une notification à un utilisateur

```csharp
// Injecter le service
private readonly ISignalRNotificationService _signalRService;

// Utiliser
await _signalRService.SendNotificationToUserAsync(userId, notification);
```

### Notification automatique

Quand vous créez une notification via `NotificationService`, elle est automatiquement envoyée via SignalR :

```csharp
var notification = await _notificationService.CreateAsync(new Notification
{
    TitreNotification = "Test",
    ContenuNotification = "Message de test",
    IdDestinataire = 1
});
// ✨ SignalR envoie automatiquement !
```

---

## 🌐 Utilisation côté client (JavaScript)

### Installation

```bash
npm install @microsoft/signalr
```

### Connexion

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:7104/hubs/notifications", {
        accessTokenFactory: () => "VOTRE_JWT_TOKEN"
    })
    .withAutomaticReconnect()
    .build();

// Écouter les notifications
connection.on("ReceiveNotification", (notification) => {
    console.log("📬 Notification:", notification);
    // Afficher la notification à l'utilisateur
});

// Se connecter
await connection.start();
console.log("✅ Connecté!");

// Rejoindre des groupes
await connection.invoke("JoinGroup", "site_1");
```

---

## 🎯 Groupes disponibles

Les clients peuvent rejoindre ces groupes pour recevoir des notifications ciblées :

| Groupe | Description |
|--------|-------------|
| `user_{userId}` | Utilisateur spécifique (automatique) |
| `site_{siteId}` | Tous les utilisateurs d'un site |
| `promotion_{promotionId}` | Tous les étudiants d'une promotion |
| `universite_{universiteId}` | Tous les utilisateurs d'une université |
| `cours_{coursId}` | Tous les participants d'un cours |

---

## 🔧 Méthodes du service SignalR

```csharp
// Envoyer à un utilisateur
await _signalRService.SendNotificationToUserAsync(userId, notification);

// Envoyer à plusieurs utilisateurs
await _signalRService.SendNotificationToUsersAsync(userIds, notification);

// Envoyer à un site
await _signalRService.SendNotificationToSiteAsync(siteId, notification);

// Envoyer à une promotion
await _signalRService.SendNotificationToPromotionAsync(promotionId, notification);

// Envoyer à une université
await _signalRService.SendNotificationToUniversiteAsync(universiteId, notification);

// Envoyer à tous
await _signalRService.SendNotificationToAllAsync(notification);

// Notification personnalisée
await _signalRService.SendCustomNotificationAsync(userId, "Titre", "Message", "info");

// Notifier un changement de statut
await _signalRService.NotifyStatusChangeAsync(userId, "Paiement", 123, "Validé");

// Notifier un nouveau message
await _signalRService.NotifyNewMessageAsync(recipientId, senderId, "Nom", "Message");

// Notifier une nouvelle note
await _signalRService.NotifyNewGradeAsync(studentId, "Mathématiques", 15.5M);
```

---

## 🎨 Exemple React complet

```jsx
import { useEffect, useState } from 'react';
import * as signalR from '@microsoft/signalr';

function App() {
    const [connection, setConnection] = useState(null);
    const [notifications, setNotifications] = useState([]);
    const token = localStorage.getItem('jwt_token');

    useEffect(() => {
        const newConnection = new signalR.HubConnectionBuilder()
            .withUrl('https://localhost:7104/hubs/notifications', {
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
                    console.log('✅ Connecté à SignalR');
                    
                    // Rejoindre les groupes
                    connection.invoke('JoinGroup', 'site_1');
                    
                    // Écouter les notifications
                    connection.on('ReceiveNotification', (notif) => {
                        setNotifications(prev => [notif, ...prev]);
                        
                        // Notification native
                        if (Notification.permission === 'granted') {
                            new Notification(notif.title, {
                                body: notif.message,
                                icon: '/logo.png'
                            });
                        }
                    });
                })
                .catch(err => console.error('❌ Erreur:', err));
        }

        return () => {
            connection?.stop();
        };
    }, [connection]);

    return (
        <div>
            <h1>📬 Notifications</h1>
            {notifications.map((notif, i) => (
                <div key={i} className="notification">
                    <h3>{notif.title}</h3>
                    <p>{notif.message}</p>
                    <small>{new Date(notif.dateCreation).toLocaleString()}</small>
                </div>
            ))}
        </div>
    );
}
```

---

## 🐛 Dépannage

### Problème : "401 Unauthorized"
**Solution** : Vérifiez que le token JWT est valide et passé correctement.

### Problème : "CORS Error"
**Solution** : Le CORS est configuré, vérifiez que `AllowCredentials` est activé.

### Problème : Déconnexions fréquentes
**Solution** : Les timeouts sont configurés à 30 secondes. Si besoin, ajustez dans `Program.cs`.

### Problème : Notifications non reçues
**Vérifications** :
1. Le client est-il connecté ? → Vérifier `connection.state`
2. Le client a-t-il rejoint le bon groupe ?
3. Le `IdDestinataire` correspond-il à l'utilisateur ?

---

## 📚 Documentation complète

Pour plus de détails, consultez :
- `SIGNALR_DOCUMENTATION.md` - Documentation complète
- `test-signalr-client.html` - Client de test interactif
- `test-signalr-notifications.http` - Tests API

---

## 🎉 C'est tout !

SignalR est maintenant configuré et prêt à l'emploi. Les notifications sont envoyées automatiquement en temps réel quand vous créez des notifications dans l'API.

**Testez dès maintenant avec le client HTML !** 🚀

