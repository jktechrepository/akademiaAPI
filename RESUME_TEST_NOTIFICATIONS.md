# 🚀 DÉMARRAGE RAPIDE - TEST DES NOTIFICATIONS

## ✅ STATUT ACTUEL

**API**: 🟢 **EN LIGNE** (Healthy)
- Database: ✅ Connectée
- Firebase: ✅ Initialisé
- URL: http://localhost:5004

---

## 📁 FICHIERS CRÉÉS POUR VOUS

| Fichier | Description | Usage |
|---------|-------------|-------|
| `TEST_NOTIFICATIONS_COMPLET.http` | Tests API REST complets | Ouvrir dans VS Code |
| `test-signalr-client.html` | Interface test SignalR | Ouvrir dans navigateur |
| `GUIDE_TEST_NOTIFICATIONS.md` | Documentation complète | Lire pour détails |

---

## ⚡ DÉMARRER EN 3 ÉTAPES

### ÉTAPE 1: Authentification (30 secondes)

Ouvrez `TEST_NOTIFICATIONS_COMPLET.http` dans VS Code et exécutez:

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOrDefaultUsername": "superadmin@akademia.cd",
  "motDePasse": "Super-Admin"
}
```

✅ **Copiez le token JWT reçu**

### ÉTAPE 2: Test Notification BDD (30 secondes)

Dans le même fichier, exécutez:

```http
POST http://localhost:5004/api/Notification
Content-Type: application/json

{
  "titre": "🔔 Ma première notification",
  "contenu": "Test réussi !",
  "typeNotification": "success",
  "idExpediteur": 1,
  "idDestinataire": 1
}
```

### ÉTAPE 3: Test SignalR Temps Réel (1 minute)

1. **Ouvrez** `test-signalr-client.html` dans votre navigateur
2. **Collez** votre token JWT dans le champ
3. **Cliquez** sur "🔌 Connecter"
4. **Vous devriez voir**: 🟢 Connecté

Maintenant, exécutez une notification depuis VS Code (étape 2) et **elle apparaîtra instantanément** dans le navigateur ! 🎉

---

## 🎯 TESTS RAPIDES PAR SYSTÈME

### 📊 1. Notifications Base de Données (Persistantes)

**Cas d'usage**: Historique, traçabilité, consultation ultérieure

```http
# Créer
POST http://localhost:5004/api/Notification
{
  "titre": "Test BDD",
  "contenu": "Message de test",
  "typeNotification": "info",
  "idExpediteur": 1,
  "idDestinataire": 1
}

# Consulter toutes
GET http://localhost:5004/api/Notification/destinataire/1

# Consulter non lues
GET http://localhost:5004/api/Notification/destinataire/1/non-lues

# Marquer comme lue
PUT http://localhost:5004/api/Notification/1/marquer-lue
```

### 📱 2. Firebase Push (Mobile)

**Cas d'usage**: Notifications push même app fermée

```http
# Envoyer à un utilisateur
POST http://localhost:5004/api/NotificationPush/utilisateur/1
{
  "titre": "🔔 Test Push",
  "corps": "Notification mobile",
  "donnees": {
    "type": "test"
  }
}

# Envoyer à tous les étudiants
POST http://localhost:5004/api/NotificationPush/role/4
{
  "titre": "📚 Annonce étudiants",
  "corps": "Message pour tous les étudiants"
}

# Envoyer à toute l'université
POST http://localhost:5004/api/NotificationPush/universite/1
{
  "titre": "🎓 Annonce générale",
  "corps": "Message pour toute l'université"
}
```

**⚠️ Note**: Pour recevoir les push sur mobile, il faut:
1. Une app mobile avec Firebase SDK
2. Un token FCM valide

### 🔄 3. SignalR (Temps Réel Web)

**Cas d'usage**: Notifications instantanées pour apps web connectées

1. Ouvrir `test-signalr-client.html`
2. Se connecter avec token JWT
3. Rejoindre des groupes:
   - `user_1` : Notifications personnelles
   - `site_1` : Tout le site
   - `promotion_1` : Toute la promotion
4. Créer des notifications via l'API
5. **Les voir apparaître instantanément !**

---

## 🎬 SCÉNARIOS RÉELS À TESTER

### Scénario 1: 📝 Nouvelle Note Publiée

```http
# 1. Créer notification BDD
POST http://localhost:5004/api/Notification
{
  "titre": "📝 Nouvelle note - Mathématiques",
  "contenu": "Votre note : 16/20",
  "typeNotification": "success",
  "idExpediteur": 1,
  "idDestinataire": 2,
  "idCours": 1
}

# 2. Envoyer push mobile
POST http://localhost:5004/api/NotificationPush/utilisateur/2
{
  "titre": "📝 Nouvelle note",
  "corps": "Mathématiques : 16/20",
  "donnees": {
    "type": "nouvelle_note"
  }
}
```

### Scénario 2: ⚠️ Absence Détectée

```http
POST http://localhost:5004/api/Notification
{
  "titre": "⚠️ Absence enregistrée",
  "contenu": "Absent au cours de Physique",
  "typeNotification": "warning",
  "idExpediteur": 1,
  "idDestinataire": 2,
  "idCours": 2
}
```

### Scénario 3: 💰 Paiement Confirmé

```http
POST http://localhost:5004/api/Notification
{
  "titre": "✅ Paiement confirmé",
  "contenu": "Paiement de 500 USD confirmé",
  "typeNotification": "success",
  "idExpediteur": 1,
  "idDestinataire": 2
}
```

---

## 📊 TABLEAU DE COMPARAISON

| Critère | BDD | Firebase Push | SignalR |
|---------|-----|---------------|---------|
| **Persistance** | ✅ Oui | ❌ Non | ❌ Non |
| **App fermée** | ➖ N/A | ✅ Oui | ❌ Non |
| **Instantané** | ❌ Non | ⚡ Rapide | ⚡⚡ Très rapide |
| **Historique** | ✅ Oui | ❌ Non | ❌ Non |
| **Device mobile** | ➖ N/A | ✅ Oui | ➖ Possible |
| **Web temps réel** | ❌ Non | ❌ Non | ✅ Oui |
| **Traçabilité** | ✅ Complète | ➖ Limitée | ❌ Non |

**💡 Recommandation**: Utilisez les 3 systèmes en parallèle pour une couverture complète !

---

## 🔍 VÉRIFICATIONS RAPIDES

### API fonctionne ?
```bash
curl http://localhost:5004/health
```

✅ Devrait retourner: `"status": "Healthy"`

### Base de données connectée ?
```bash
curl http://localhost:5004/health/ready
```

### Firebase initialisé ?
Regardez les logs au démarrage de l'API:
```
✅ Firebase Admin SDK initialisé avec succès
```

---

## 🐛 PROBLÈMES FRÉQUENTS

### ❌ Erreur 401 Unauthorized
**Solution**: Token JWT expiré ou invalide → Se réauthentifier

### ❌ Notification pas reçue (Push)
**Solution**: Vérifier qu'un device existe:
```http
GET http://localhost:5004/api/UserDevice/utilisateur/1
```

### ❌ SignalR ne connecte pas
**Solution**: 
1. Vérifier que l'API est lancée
2. Vérifier l'URL du hub
3. Token JWT valide

---

## 📚 RÉFÉRENCES

- **Tests complets**: Voir `TEST_NOTIFICATIONS_COMPLET.http`
- **Documentation**: Voir `GUIDE_TEST_NOTIFICATIONS.md`
- **Analyse complète**: Voir `ANALYSE_COMPLETE_OCTOBRE_2025.md`

---

## 🎯 CHECKLIST DE TEST

### Tests Essentiels
- [ ] ✅ API lancée et healthy
- [ ] ✅ Authentification réussie
- [ ] ✅ Notification BDD créée
- [ ] ✅ Notification récupérée
- [ ] ✅ Notification marquée comme lue
- [ ] ✅ SignalR connecté
- [ ] ✅ Notification reçue en temps réel

### Tests Avancés
- [ ] Notification à un groupe (site, promotion)
- [ ] Push mobile (nécessite app réelle)
- [ ] Rejoindre/quitter groupes SignalR
- [ ] Notifications par rôle
- [ ] Scénarios métier complets

---

## 🚀 COMMANDES UTILES

```bash
# Lancer l'API
dotnet run

# Vérifier santé
curl http://localhost:5004/health

# Voir tous les endpoints
curl http://localhost:5004/swagger
```

---

## 💡 PROCHAINES ÉTAPES

1. ✅ Tester les 3 systèmes de base
2. 📱 Configurer une app mobile Firebase (pour push réel)
3. 🌐 Intégrer SignalR dans votre frontend
4. 🔔 Automatiser les notifications sur événements métier
5. 📊 Dashboard de monitoring des notifications

---

**Bon test ! Si ça marche, vous verrez les notifications arriver instantanément ! 🎉**

**Questions ? Consultez `GUIDE_TEST_NOTIFICATIONS.md` pour plus de détails.**

