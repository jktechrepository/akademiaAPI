# 🚀 Firebase Notifications - Démarrage Rapide

**Temps:** 10 minutes  
**Niveau:** Débutant  
**Prérequis:** API AkademiaAPI fonctionnelle

---

## ⚡ EN 5 ÉTAPES

### ✅ ÉTAPE 1 : Vérifier l'installation (1 min)

```bash
cd AkademiaAPI
dotnet build
```

**Vérification:**
```
✅ Firebase Admin SDK initialisé avec succès
Build succeeded.
```

Si erreur, vérifier que `firebase-credentials.json` existe.

---

### ✅ ÉTAPE 2 : Lancer l'API (30 secondes)

```bash
dotnet run
```

**Attendez:**
```
Now listening on: http://0.0.0.0:5004
✅ Firebase Admin SDK initialisé avec succès
```

---

### ✅ ÉTAPE 3 : Enregistrer un device de test (1 min)

**Ouvrir:** `test-firebase-notifications.http`

**Exécuter:**
```http
POST http://localhost:5004/api/UserDevice/register
Content-Type: application/json

{
  "idUtilisateur": 1,
  "fcmToken": "TEST_TOKEN_DEMO_123456",
  "deviceType": "Android",
  "deviceModel": "Test Device",
  "osVersion": "Test"
}
```

**Résultat attendu:**
```json
{
  "message": "Device enregistré avec succès",
  "device": {
    "idUserDevice": 1,
    "fcmToken": "TEST_TOKEN_DEMO_123456",
    "statut": true
  }
}
```

---

### ✅ ÉTAPE 4 : Vérifier dans la BDD (30 secondes)

**MySQL:**
```sql
SELECT * FROM UserDevices;
```

**Résultat attendu:**
```
IdUserDevice | IdUtilisateur | FcmToken              | DeviceType | Statut
-------------|---------------|-----------------------|------------|-------
1            | 1             | TEST_TOKEN_DEMO_123456| Android    | 1
```

---

### ✅ ÉTAPE 5 : Se connecter avec un token FCM (2 min)

**Authentification avec token:**
```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "superadmin@kansaakademia.cd",
  "motDePasse": "Super-Admin",
  "fcmToken": "MON_NOUVEAU_TOKEN_FCM_789",
  "deviceType": "Android",
  "deviceModel": "Samsung Galaxy S21",
  "osVersion": "Android 12"
}
```

**Vérifier:**
```sql
SELECT * FROM UserDevices WHERE IdUtilisateur = 1;
```

**Résultat attendu:**
```
2 devices enregistrés pour l'utilisateur 1
```

---

## ✅ VALIDATION

Si tous les tests passent :

- [x] Firebase initialisé ✅
- [x] Table UserDevices créée ✅
- [x] Device enregistré manuellement ✅
- [x] Device enregistré via auth ✅
- [x] Données visibles en BDD ✅

**🎉 SYSTÈME OPÉRATIONNEL !**

---

## 📱 PROCHAINE ÉTAPE

### Pour tester les notifications RÉELLES

Il vous faut une application mobile/web avec Firebase SDK :

1. **Android/iOS:** Installer Firebase SDK
2. **Obtenir un vrai token FCM**
3. **Se connecter avec ce token**
4. **Tester l'envoi de notification:**

```http
POST http://localhost:5004/api/NotificationPush/utilisateur/1
Content-Type: application/json

{
  "titre": "Test notification",
  "corps": "Ceci est un test"
}
```

La notification devrait apparaître sur votre appareil ! 📱

---

## 🛠️ DÉPANNAGE RAPIDE

**Firebase non initialisé ?**
```
→ Vérifier que firebase-credentials.json existe
→ Vérifier le chemin dans appsettings.json
```

**Table non créée ?**
```bash
dotnet ef database update
```

**Endpoints non trouvés ?**
```
→ Relancer l'API
→ Vérifier http://localhost:5004/swagger
```

---

## 📚 DOCUMENTS COMPLETS

- `FIREBASE_NOTIFICATIONS_DOCUMENTATION.md` - Doc technique
- `GUIDE_IMPLEMENTATION_FCM_FRONTEND.md` - Guide frontend
- `test-firebase-notifications.http` - Tests complets

---

**C'est parti ! 🚀**

