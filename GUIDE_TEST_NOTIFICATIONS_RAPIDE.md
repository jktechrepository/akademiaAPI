# 🔔 GUIDE DE TEST RAPIDE - NOTIFICATIONS AKADEMIA

**Date :** 1 Décembre 2025  
**Objectif :** Tester rapidement le système de notifications

---

## 🚀 DÉMARRAGE RAPIDE

### 1. Vérifier que l'API est en cours d'exécution

```bash
curl -k https://localhost:7104/api/Utilisateur
```

Si vous obtenez une réponse (même une erreur 401), l'API fonctionne.

### 2. Obtenir un token JWT

```bash
curl -k -X POST https://localhost:7104/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{
    "emailOuTelephone": "votre.email@example.com",
    "motDePasse": "votre.mot.de.passe"
  }'
```

Copiez le `accessToken` de la réponse.

---

## 📝 TEST 1 : NOTIFICATIONS BASE DE DONNÉES

### Créer une notification

```bash
curl -k -X POST https://localhost:7104/api/Notification \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer VOTRE_TOKEN" \
  -d '{
    "titre": "Test de notification",
    "contenu": "Ceci est un test",
    "typeNotification": "info",
    "idDestinataire": 1,
    "icone": "🔔",
    "lienAction": "/notifications"
  }'
```

### ✅ Vérifications

- [ ] Notification créée avec succès
- [ ] ID de notification retourné
- [ ] Notification visible dans la base de données

### Récupérer les notifications non lues

```bash
curl -k -X GET https://localhost:7104/api/Notification/destinataire/1/non-lues \
  -H "Authorization: Bearer VOTRE_TOKEN"
```

### Marquer comme lue

```bash
curl -k -X PUT https://localhost:7104/api/Notification/1/marquer-lue \
  -H "Authorization: Bearer VOTRE_TOKEN"
```

---

## 📱 TEST 2 : NOTIFICATIONS PUSH (FIREBASE FCM)

### Prérequis

- ✅ Fichier `firebase-credentials.json` doit exister
- ✅ Utilisateur doit avoir un device enregistré (via authentification avec FCM token)

### Envoyer une notification push

```bash
curl -k -X POST https://localhost:7104/api/NotificationPush/utilisateur/1 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer VOTRE_TOKEN" \
  -d '{
    "titre": "Test Push",
    "corps": "Notification push de test",
    "donnees": {
      "type": "test"
    }
  }'
```

### ✅ Vérifications

- [ ] Notification envoyée avec succès
- [ ] Notification reçue sur le device mobile (si FCM configuré)
- [ ] Logs Firebase dans la console

### Envoyer par rôle

```bash
curl -k -X POST https://localhost:7104/api/NotificationPush/role/2 \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer VOTRE_TOKEN" \
  -d '{
    "titre": "Annonce aux enseignants",
    "corps": "Les cours reprennent lundi"
  }'
```

---

## 🔔 TEST 3 : SIGNALR (TEMPS RÉEL)

### Prérequis

- ✅ Client WebSocket (navigateur web ou application)
- ✅ Token JWT valide

### URL du Hub

```
wss://localhost:7104/hubs/notifications
```

### Test avec JavaScript (navigateur)

Ouvrez la console du navigateur et exécutez :

```javascript
// Charger SignalR (si pas déjà chargé)
// <script src="https://cdn.jsdelivr.net/npm/@microsoft/signalr@latest/dist/browser/signalr.min.js"></script>

const connection = new signalR.HubConnectionBuilder()
    .withUrl("https://localhost:7104/hubs/notifications", {
        accessTokenFactory: () => "VOTRE_TOKEN_JWT",
        skipNegotiation: true,
        transport: signalR.HttpTransportType.WebSockets
    })
    .withAutomaticReconnect()
    .build();

// Démarrer la connexion
connection.start()
    .then(() => console.log("✅ Connecté à SignalR"))
    .catch(err => console.error("❌ Erreur de connexion:", err));

// Écouter les notifications
connection.on("ReceiveNotification", (notification) => {
    console.log("🔔 Nouvelle notification:", notification);
});

// Écouter le nombre de non-lues
connection.on("UnreadCountUpdated", (count) => {
    console.log("📬 Non-lues:", count);
});

// Marquer comme lue
connection.invoke("MarkNotificationAsRead", 1)
    .then(() => console.log("✅ Notification marquée comme lue"))
    .catch(err => console.error("❌ Erreur:", err));
```

### ✅ Vérifications

- [ ] Connexion SignalR réussie
- [ ] Notification reçue en temps réel
- [ ] Nombre de non-lues mis à jour automatiquement

---

## 🧪 SCRIPT DE TEST AUTOMATISÉ

### Utiliser le script bash

```bash
./test-notifications-rapide.sh
```

Le script vous demandera :
- Votre token JWT
- L'ID du destinataire

Il effectuera automatiquement :
1. Création d'une notification en BDD
2. Récupération des notifications non lues
3. Envoi d'une notification push
4. Marquage d'une notification comme lue

---

## 📊 CHECKLIST COMPLÈTE

### Notifications BDD
- [ ] Créer une notification
- [ ] Récupérer les notifications d'un destinataire
- [ ] Récupérer les notifications non lues
- [ ] Marquer une notification comme lue
- [ ] Marquer toutes les notifications comme lues
- [ ] Supprimer une notification

### Notifications Push (FCM)
- [ ] Envoyer à un utilisateur
- [ ] Envoyer par rôle
- [ ] Envoyer par université
- [ ] Envoyer à un token spécifique

### SignalR (Temps Réel)
- [ ] Se connecter au hub
- [ ] Recevoir une notification en temps réel
- [ ] Recevoir le nombre de non-lues mis à jour

---

## 🐛 DÉPANNAGE

### Les notifications push ne sont pas reçues

1. **Vérifier Firebase**
   ```bash
   ls -la firebase-credentials.json
   ```
   Le fichier doit exister.

2. **Vérifier les logs**
   ```bash
   tail -f logs/log-*.txt | grep -i firebase
   ```
   Recherchez les erreurs Firebase.

3. **Vérifier les devices**
   ```bash
   curl -k -X GET https://localhost:7104/api/UserDevice/utilisateur/1 \
     -H "Authorization: Bearer VOTRE_TOKEN"
   ```
   L'utilisateur doit avoir au moins un device actif.

### SignalR ne fonctionne pas

1. **Vérifier CORS**
   - Le hub doit être accessible depuis votre domaine
   - Vérifier la configuration CORS dans `Program.cs`

2. **Vérifier le token JWT**
   - Le token doit être valide
   - Le token doit être passé dans `accessTokenFactory`

3. **Vérifier la connexion WebSocket**
   - Ouvrir les DevTools du navigateur
   - Onglet Network → WS (WebSocket)
   - Vérifier que la connexion est établie

### Les notifications BDD ne sont pas créées

1. **Vérifier la base de données**
   ```bash
   # Vérifier la connexion
   # Vérifier que la table Notifications existe
   ```

2. **Vérifier les logs**
   ```bash
   tail -f logs/log-*.txt | grep -i notification
   ```

---

## 📚 FICHIERS DE TEST

- **`test-notifications-rapide.sh`** : Script bash automatisé
- **`test-notifications-complet.http`** : Fichier HTTP complet pour VS Code REST Client
- **`TEST_NOTIFICATIONS_COMPLET.http`** : Fichier de test existant (plus détaillé)

---

## 🎯 RÉSULTATS ATTENDUS

### Notifications BDD
- ✅ Création réussie avec ID retourné
- ✅ Récupération des notifications fonctionne
- ✅ Marquage comme lue fonctionne

### Notifications Push
- ✅ Envoi réussi (si device enregistré)
- ✅ Notification reçue sur le device mobile
- ✅ Logs Firebase sans erreur

### SignalR
- ✅ Connexion réussie
- ✅ Notifications reçues en temps réel
- ✅ Mise à jour automatique du nombre de non-lues

---

**✅ Tests terminés !**  
Si tous les éléments sont vérifiés, le système de notifications fonctionne correctement.








