# 📱 Guide d'Implémentation FCM - Frontend

**Pour:** Développeurs Frontend (Mobile & Web)  
**Date:** 10 Octobre 2025  
**API Backend:** http://localhost:5004

---

## 🎯 Vue d'ensemble

Ce guide explique comment intégrer les notifications push Firebase avec l'API AkademiaAPI depuis votre application mobile (Android/iOS) ou web.

---

## 🔧 CONFIGURATION FIREBASE

### Informations du projet

```
Project ID: akademia-app-5834b
Sender ID: 777681484893
API Key: AIzaSyDYPRtz0ZIdTFogbYjItfYDhmL_aOaX7SE
```

---

## 📱 ANDROID (Kotlin/Java)

### 1. Configuration gradle

**build.gradle (Project)**
```gradle
buildscript {
    dependencies {
        classpath 'com.google.gms:google-services:4.3.15'
    }
}
```

**build.gradle (App)**
```gradle
plugins {
    id 'com.google.gms.google-services'
}

dependencies {
    implementation 'com.google.firebase:firebase-messaging:23.2.1'
    implementation 'com.google.firebase:firebase-analytics:21.3.0'
}
```

### 2. Fichier google-services.json

Télécharger depuis Firebase Console et placer dans `app/`

### 3. Obtenir le token FCM

**Kotlin:**
```kotlin
import com.google.firebase.messaging.FirebaseMessaging

class MainActivity : AppCompatActivity() {
    
    private fun obtenirTokenFCM() {
        FirebaseMessaging.getInstance().token.addOnCompleteListener { task ->
            if (task.isSuccessful) {
                val token = task.result
                Log.d("FCM", "Token: $token")
                
                // Enregistrer lors de la connexion
                seConnecter(email, motDePasse, token)
            }
        }
    }
}
```

### 4. Se connecter avec le token

**Kotlin:**
```kotlin
import retrofit2.http.POST
import retrofit2.http.Body

data class LoginRequest(
    val emailOuTelephone: String,
    val motDePasse: String,
    val fcmToken: String,
    val deviceType: String = "Android",
    val deviceModel: String = Build.MODEL,
    val osVersion: String = "Android ${Build.VERSION.RELEASE}"
)

suspend fun seConnecter(email: String, password: String, fcmToken: String) {
    val request = LoginRequest(
        emailOuTelephone = email,
        motDePasse = password,
        fcmToken = fcmToken
    )
    
    val response = apiService.authentifier(request)
    
    if (response.isSuccessful) {
        val user = response.body()
        // Sauvegarder les infos utilisateur
        saveUserData(user)
    }
}
```

### 5. Recevoir les notifications

**MyFirebaseMessagingService.kt:**
```kotlin
import com.google.firebase.messaging.FirebaseMessagingService
import com.google.firebase.messaging.RemoteMessage

class MyFirebaseMessagingService : FirebaseMessagingService() {
    
    override fun onMessageReceived(remoteMessage: RemoteMessage) {
        // Notification reçue
        remoteMessage.notification?.let {
            val titre = it.title
            val corps = it.body
            
            // Données personnalisées
            val type = remoteMessage.data["type"]
            val action = remoteMessage.data["action"]
            
            // Afficher la notification
            afficherNotification(titre, corps, type, action)
        }
    }
    
    override fun onNewToken(token: String) {
        // Token rafraîchi
        Log.d("FCM", "Nouveau token: $token")
        
        // Mettre à jour sur le serveur
        mettreAJourToken(token)
    }
    
    private fun afficherNotification(
        titre: String?,
        corps: String?,
        type: String?,
        action: String?
    ) {
        val intent = when(action) {
            "ouvrir_notes" -> Intent(this, NotesActivity::class.java)
            "ouvrir_messages" -> Intent(this, MessagesActivity::class.java)
            else -> Intent(this, MainActivity::class.java)
        }
        
        val pendingIntent = PendingIntent.getActivity(
            this, 0, intent, PendingIntent.FLAG_UPDATE_CURRENT
        )
        
        val notification = NotificationCompat.Builder(this, CHANNEL_ID)
            .setContentTitle(titre)
            .setContentText(corps)
            .setSmallIcon(R.drawable.ic_notification)
            .setContentIntent(pendingIntent)
            .setAutoCancel(true)
            .build()
        
        notificationManager.notify(notificationId, notification)
    }
}
```

**AndroidManifest.xml:**
```xml
<service
    android:name=".MyFirebaseMessagingService"
    android:exported="false">
    <intent-filter>
        <action android:name="com.google.firebase.MESSAGING_EVENT" />
    </intent-filter>
</service>
```

---

## 🍎 iOS (Swift)

### 1. Configuration

**Podfile:**
```ruby
pod 'Firebase/Messaging'
pod 'Firebase/Analytics'
```

**AppDelegate.swift:**
```swift
import Firebase
import FirebaseMessaging

@UIApplicationMain
class AppDelegate: UIResponder, UIApplicationDelegate {
    
    func application(_ application: UIApplication, 
                     didFinishLaunchingWithOptions launchOptions: [UIApplication.LaunchOptionsKey: Any]?) -> Bool {
        
        FirebaseApp.configure()
        
        // Demander les permissions
        UNUserNotificationCenter.current().requestAuthorization(options: [.alert, .sound, .badge]) { granted, _ in
            if granted {
                DispatchQueue.main.async {
                    application.registerForRemoteNotifications()
                }
            }
        }
        
        Messaging.messaging().delegate = self
        
        return true
    }
}

extension AppDelegate: MessagingDelegate {
    
    func messaging(_ messaging: Messaging, didReceiveRegistrationToken fcmToken: String?) {
        guard let token = fcmToken else { return }
        
        print("Token FCM: \(token)")
        
        // Enregistrer lors de la connexion
        UserDefaults.standard.set(token, forKey: "fcmToken")
    }
}
```

### 2. Se connecter avec le token

**Swift:**
```swift
struct LoginRequest: Codable {
    let emailOuTelephone: String
    let motDePasse: String
    let fcmToken: String
    let deviceType: String
    let deviceModel: String
    let osVersion: String
}

func seConnecter(email: String, password: String) {
    let token = UserDefaults.standard.string(forKey: "fcmToken") ?? ""
    
    let request = LoginRequest(
        emailOuTelephone: email,
        motDePasse: password,
        fcmToken: token,
        deviceType: "iOS",
        deviceModel: UIDevice.current.model,
        osVersion: UIDevice.current.systemVersion
    )
    
    // Appel API
    APIService.authentifier(request) { result in
        switch result {
        case .success(let user):
            // Sauvegarder les infos utilisateur
            self.saveUserData(user)
        case .failure(let error):
            print("Erreur: \(error)")
        }
    }
}
```

### 3. Recevoir les notifications

**UNUserNotificationCenterDelegate:**
```swift
extension AppDelegate: UNUserNotificationCenterDelegate {
    
    // Notification reçue en foreground
    func userNotificationCenter(_ center: UNUserNotificationCenter,
                                willPresent notification: UNNotification,
                                withCompletionHandler completionHandler: @escaping (UNNotificationPresentationOptions) -> Void) {
        
        let userInfo = notification.request.content.userInfo
        
        // Extraire les données
        let type = userInfo["type"] as? String
        let action = userInfo["action"] as? String
        
        // Afficher la notification
        completionHandler([[.banner, .sound, .badge]])
    }
    
    // Notification cliquée
    func userNotificationCenter(_ center: UNUserNotificationCenter,
                                didReceive response: UNNotificationResponse,
                                withCompletionHandler completionHandler: @escaping () -> Void) {
        
        let userInfo = response.notification.request.content.userInfo
        
        // Navigation selon l'action
        if let action = userInfo["action"] as? String {
            switch action {
            case "ouvrir_notes":
                navigationController?.pushViewController(NotesViewController(), animated: true)
            case "ouvrir_messages":
                navigationController?.pushViewController(MessagesViewController(), animated: true)
            default:
                break
            }
        }
        
        completionHandler()
    }
}
```

---

## 🌐 WEB (JavaScript/React)

### 1. Configuration

**Installation:**
```bash
npm install firebase
```

**firebase-config.js:**
```javascript
import { initializeApp } from 'firebase/app';
import { getMessaging, getToken, onMessage } from 'firebase/messaging';

const firebaseConfig = {
  apiKey: "AIzaSyDYPRtz0ZIdTFogbYjItfYDhmL_aOaX7SE",
  authDomain: "akademia-app-5834b.firebaseapp.com",
  projectId: "akademia-app-5834b",
  storageBucket: "akademia-app-5834b.appspot.com",
  messagingSenderId: "777681484893",
  appId: "1:777681484893:web:YOUR_APP_ID"
};

const app = initializeApp(firebaseConfig);
const messaging = getMessaging(app);

export { messaging, getToken, onMessage };
```

### 2. Obtenir le token

**useNotifications.js (Hook React):**
```javascript
import { useState, useEffect } from 'react';
import { messaging, getToken, onMessage } from './firebase-config';

export const useNotifications = () => {
  const [fcmToken, setFcmToken] = useState(null);

  useEffect(() => {
    const requestPermission = async () => {
      try {
        const permission = await Notification.requestPermission();
        
        if (permission === 'granted') {
          const token = await getToken(messaging, {
            vapidKey: 'YOUR_VAPID_KEY'
          });
          
          setFcmToken(token);
          console.log('Token FCM:', token);
        }
      } catch (error) {
        console.error('Erreur obtention token:', error);
      }
    };

    requestPermission();
  }, []);

  return fcmToken;
};
```

### 3. Se connecter avec le token

**login.js:**
```javascript
import { useNotifications } from './useNotifications';

function LoginComponent() {
  const fcmToken = useNotifications();

  const login = async (email, password) => {
    const response = await fetch('http://localhost:5004/api/Utilisateur/authentifier', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify({
        emailOuTelephone: email,
        motDePasse: password,
        fcmToken: fcmToken,
        deviceType: 'Web',
        deviceModel: navigator.userAgent,
        osVersion: 'Web'
      })
    });

    const data = await response.json();
    // Sauvegarder les infos utilisateur
    localStorage.setItem('user', JSON.stringify(data));
  };

  return (
    <form onSubmit={(e) => {
      e.preventDefault();
      login(email, password);
    }}>
      {/* Formulaire de connexion */}
    </form>
  );
}
```

### 4. Écouter les notifications

**App.js:**
```javascript
import { useEffect } from 'react';
import { messaging, onMessage } from './firebase-config';
import { toast } from 'react-toastify'; // ou votre lib de notifications

function App() {
  useEffect(() => {
    // Écouter les notifications en foreground
    const unsubscribe = onMessage(messaging, (payload) => {
      console.log('Notification reçue:', payload);
      
      const { title, body } = payload.notification;
      const { type, action } = payload.data;
      
      // Afficher une notification dans l'app
      toast.info(`${title}: ${body}`, {
        onClick: () => {
          // Navigation selon l'action
          if (action === 'ouvrir_notes') {
            navigate('/notes');
          } else if (action === 'ouvrir_messages') {
            navigate('/messages');
          }
        }
      });
    });

    return () => unsubscribe();
  }, []);

  return <div>{/* Votre app */}</div>;
}
```

**firebase-messaging-sw.js (Service Worker):**
```javascript
importScripts('https://www.gstatic.com/firebasejs/9.0.0/firebase-app-compat.js');
importScripts('https://www.gstatic.com/firebasejs/9.0.0/firebase-messaging-compat.js');

firebase.initializeApp({
  apiKey: "AIzaSyDYPRtz0ZIdTFogbYjItfYDhmL_aOaX7SE",
  projectId: "akademia-app-5834b",
  messagingSenderId: "777681484893"
});

const messaging = firebase.messaging();

// Notification en background
messaging.onBackgroundMessage((payload) => {
  console.log('Notification background:', payload);
  
  const notificationTitle = payload.notification.title;
  const notificationOptions = {
    body: payload.notification.body,
    icon: '/logo192.png',
    data: payload.data
  };

  self.registration.showNotification(notificationTitle, notificationOptions);
});
```

---

## 🔄 WORKFLOW COMPLET

### Étape 1 : Installation Firebase dans l'app

**Android:**
```bash
# Ajouter dans build.gradle
implementation 'com.google.firebase:firebase-messaging:23.2.1'
```

**iOS:**
```bash
pod install Firebase/Messaging
```

**Web:**
```bash
npm install firebase
```

---

### Étape 2 : Obtenir le token FCM

Au démarrage de l'app, obtenir le token Firebase.

**Exemple React:**
```javascript
useEffect(() => {
  async function requestToken() {
    const token = await getToken(messaging);
    setFcmToken(token);
  }
  requestToken();
}, []);
```

---

### Étape 3 : Se connecter avec le token

**POST** `/api/Utilisateur/authentifier`

```json
{
  "emailOuTelephone": "kakmj25gcv42@akademia.cd",
  "motDePasse": "123456",
  "fcmToken": "dXJf0jKpS9Y:APA91...",
  "deviceType": "Android",
  "deviceModel": "Samsung Galaxy S21",
  "osVersion": "Android 12"
}
```

**Réponse:**
```json
{
  "idUtilisateur": 5,
  "email": "kakmj25gcv42@akademia.cd",
  "nomComplet": "Jean MUKENDI"
}
```

✅ **Le token est automatiquement enregistré côté serveur !**

---

### Étape 4 : Recevoir les notifications

**Foreground (app ouverte):**
```javascript
onMessage(messaging, (payload) => {
  // Afficher dans l'app
  showInAppNotification(payload.notification.title, payload.notification.body);
  
  // Action personnalisée
  if (payload.data.action === 'ouvrir_notes') {
    navigate('/notes');
  }
});
```

**Background (app fermée/en arrière-plan):**
```javascript
// Géré automatiquement par le Service Worker
// L'utilisateur voit la notification dans la barre système
```

---

## 🎯 CAS D'USAGE SPÉCIFIQUES

### Cas 1 : Étudiant reçoit une nouvelle note

**Backend (automatique):**
```csharp
// Dans NoteController après création de la note
await _firebaseService.EnvoyerNotificationAUtilisateurAsync(
    idEtudiant,
    "📊 Nouvelle note",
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

**Frontend (réception):**
```javascript
onMessage(messaging, (payload) => {
  if (payload.data.type === 'note') {
    // Afficher notification
    toast.success(`Nouvelle note: ${payload.notification.body}`);
    
    // Rediriger vers les notes
    if (payload.data.action === 'ouvrir_notes') {
      navigate(`/notes/${payload.data.idNote}`);
    }
  }
});
```

---

### Cas 2 : Enseignant reçoit un rappel

**Backend:**
```csharp
// Notification à tous les enseignants
await _firebaseService.EnvoyerNotificationParRoleAsync(
    3, // Enseignant
    "📝 Rappel",
    "N'oubliez pas de saisir les notes avant le 15",
    new Dictionary<string, string>
    {
        { "type", "rappel" },
        { "action", "ouvrir_notes_saisie" }
    }
);
```

**Frontend:**
```javascript
onMessage(messaging, (payload) => {
  if (payload.data.type === 'rappel') {
    showAlert(payload.notification.body, 'warning');
  }
});
```

---

## 📊 DONNÉES PERSONNALISÉES

### Structure des données

**Backend:**
```json
{
  "donnees": {
    "type": "note|message|paiement|evenement|rappel",
    "action": "ouvrir_notes|ouvrir_messages|ouvrir_paiements",
    "idEntite": "123",
    "parametres": "..."
  }
}
```

**Frontend:**
```javascript
const { type, action, idEntite, parametres } = payload.data;

switch (action) {
  case 'ouvrir_notes':
    navigate(`/notes/${idEntite}`);
    break;
  case 'ouvrir_messages':
    navigate(`/messages/${idEntite}`);
    break;
  case 'ouvrir_paiements':
    navigate(`/paiements/${idEntite}`);
    break;
}
```

---

## 🔔 GESTION DES PERMISSIONS

### Android

**Manifest:**
```xml
<uses-permission android:name="android.permission.POST_NOTIFICATIONS" />
```

**Demande au runtime (Android 13+):**
```kotlin
if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
    requestPermissions(arrayOf(Manifest.permission.POST_NOTIFICATIONS), REQUEST_CODE)
}
```

### iOS

**Info.plist:** Pas de configuration nécessaire

**Code:**
```swift
UNUserNotificationCenter.current().requestAuthorization(options: [.alert, .sound, .badge]) { granted, _ in
    if granted {
        DispatchQueue.main.async {
            UIApplication.shared.registerForRemoteNotifications()
        }
    }
}
```

### Web

```javascript
const permission = await Notification.requestPermission();
if (permission === 'granted') {
  const token = await getToken(messaging);
  // Token obtenu
}
```

---

## ✅ CHECKLIST D'IMPLÉMENTATION

### Pour chaque plateforme

- [ ] Firebase SDK installé
- [ ] Configuration Firebase ajoutée
- [ ] Token FCM obtenu
- [ ] Token envoyé lors de la connexion
- [ ] Réception des notifications testée
- [ ] Actions personnalisées implémentées
- [ ] Gestion des erreurs
- [ ] Refresh du token géré

---

## 🧪 TESTS

### Test 1 : Obtenir le token

**Console:**
```
FCM Token: dXJf0jKpS9Y:APA91bG...
```

### Test 2 : Connexion avec token

**Vérifier dans MySQL:**
```sql
SELECT * FROM UserDevices WHERE IdUtilisateur = 5;
```

**Résultat attendu:**
```
IdUserDevice | IdUtilisateur | FcmToken       | DeviceType | Statut
-------------|---------------|----------------|------------|-------
1            | 5             | dXJf0jK...     | Android    | 1
```

### Test 3 : Recevoir une notification

**Depuis Postman/HTTP:**
```http
POST http://localhost:5004/api/NotificationPush/utilisateur/5
{
  "titre": "Test",
  "corps": "Notification de test"
}
```

**Vérifier:**
- Notification reçue sur l'appareil ✅
- Son joué ✅
- Badge mis à jour ✅

---

## 📞 SUPPORT

### Erreurs communes

**"Permission denied"**
- Vérifier les permissions dans le manifest/Info.plist
- Demander les permissions au runtime

**"Token not registered"**
- Token expiré → Régénérer
- Mauvais projet Firebase → Vérifier la configuration

**"Invalid registration token"**
- Format de token incorrect
- Token d'un autre projet

---

**Document créé pour les développeurs frontend - 10 Octobre 2025**

