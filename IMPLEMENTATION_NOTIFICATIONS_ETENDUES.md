# 🔔 Implémentation des Notifications Étendues - AkademiaAPI

**Date:** 18 Novembre 2025  
**Version:** 1.0

---

## 📋 RÉSUMÉ

Implémentation complète de trois fonctionnalités majeures pour le système de notifications :
1. ✅ **Notifications automatiques métier** (séances, paiements)
2. ✅ **Préférences de notification** (gestion par utilisateur)
3. ✅ **Notifications in-app** (via SignalR)

---

## 🎯 FONCTIONNALITÉS IMPLÉMENTÉES

### 1. Notifications Automatiques Métier

#### ✅ Lancement de Séance
**Endpoint:** `POST /api/Seance`

**Comportement:**
- Lors de la création d'une séance, une notification est automatiquement envoyée à tous les étudiants de la promotion concernée
- La notification est envoyée via tous les canaux activés (BDD, FCM, SignalR)
- Les préférences utilisateur sont respectées

**Format de la notification:**
```json
{
  "titre": "📚 Séance de [NomCours]",
  "contenu": "La séance de [NomCours] commence le [Date] à [Heure]",
  "type": "seance",
  "donnees": {
    "type": "seance",
    "idSeance": "123",
    "idCours": "45",
    "action": "ouvrir_seance"
  }
}
```

#### ✅ Paiement de Frais
**Endpoints:** 
- `POST /api/Paiement` (création)
- `PUT /api/Paiement/confirmer/{id}` (confirmation)

**Comportement:**
- Lors de la création d'un paiement, une notification est envoyée à l'étudiant
- Lors de la confirmation d'un paiement, une notification de confirmation est envoyée
- Les notifications respectent les préférences utilisateur

**Format de la notification:**
```json
{
  "titre": "✅ Paiement confirmé" ou "💰 Nouveau paiement",
  "contenu": "Votre paiement de [Montant] [Devise] a été confirmé avec succès.",
  "type": "paiement",
  "donnees": {
    "type": "paiement",
    "idPaiement": "123",
    "montant": "100.00",
    "devise": "USD",
    "statut": "Confirmé",
    "action": "ouvrir_paiements"
  }
}
```

---

### 2. Préférences de Notification

#### Modèle de Données
**Table:** `NotificationPreferences`

**Champs:**
- `IdPreference` (PK)
- `IdUtilisateur` (FK)
- `TypeNotification` (ex: "seance", "paiement", "note", etc.)
- `ActiverBDD` (notifications in-app)
- `ActiverPush` (Firebase FCM)
- `ActiverSignalR` (temps réel web)
- `ActiverEmail` (futur)
- `ActiverSMS` (futur)
- `Frequence` (immediat, quotidien, hebdomadaire)
- `HeureDebut` / `HeureFin` (heures silencieuses)
- `ActiverWeekend` (notifications le week-end)

#### Endpoints API

**GET `/api/NotificationPreference/mes-preferences`**
- Récupère toutes les préférences de l'utilisateur connecté
- Nécessite authentification

**GET `/api/NotificationPreference/utilisateur/{idUtilisateur}`**
- Récupère les préférences d'un utilisateur spécifique
- Nécessite authentification + rôle Admin/Super-Admin

**GET `/api/NotificationPreference/type/{typeNotification}`**
- Récupère une préférence spécifique pour un type de notification
- Retourne les préférences par défaut si aucune préférence n'est définie
- Nécessite authentification

**POST `/api/NotificationPreference`**
- Crée ou met à jour une préférence de notification
- Nécessite authentification
- Un utilisateur ne peut modifier que ses propres préférences (sauf Admin/Super-Admin)

**DELETE `/api/NotificationPreference/{idPreference}`**
- Supprime une préférence (soft delete)
- Nécessite authentification

#### Préférences par Défaut

Les préférences par défaut sont appliquées si l'utilisateur n'a pas défini de préférences personnalisées :

| Type | BDD | Push | SignalR | Email | SMS |
|------|-----|------|---------|-------|-----|
| `seance` | ✅ | ✅ | ✅ | ❌ | ❌ |
| `paiement` | ✅ | ✅ | ✅ | ❌ | ❌ |
| `note` | ✅ | ✅ | ✅ | ❌ | ❌ |
| Autres | ✅ | ✅ | ✅ | ❌ | ❌ |

**Heures silencieuses par défaut:** 8h00 - 22h00  
**Week-end:** Désactivé par défaut

---

### 3. Notifications In-App

#### Architecture

Les notifications in-app utilisent **3 canaux complémentaires** :

1. **Base de Données** (`Notification`)
   - Persistance et historique
   - Consultation ultérieure
   - Traçabilité complète

2. **SignalR** (`NotificationHub`)
   - Notifications en temps réel pour applications web
   - Groupes par utilisateur (`user_{userId}`)
   - Support des groupes (site, promotion, université)

3. **Firebase FCM** (`FirebaseNotificationService`)
   - Notifications push sur appareils mobiles
   - Support multi-devices
   - Notifications riches (image, son, badge)

#### Service Orchestrateur

**`NotificationOrchestratorService`** unifie l'envoi de notifications :

```csharp
// Envoie via tous les canaux activés selon les préférences
await _notificationOrchestrator.SendNotificationAsync(
    idDestinataire: 123,
    titre: "Nouvelle notification",
    contenu: "Contenu de la notification",
    typeNotification: "seance",
    idExpediteur: 456,
    donnees: new Dictionary<string, string> { ... },
    lienAction: "/seances/123",
    icone: "📚"
);
```

**Fonctionnalités:**
- ✅ Respecte les préférences utilisateur
- ✅ Vérifie les heures silencieuses
- ✅ Vérifie les jours de la semaine (week-end)
- ✅ Envoie via tous les canaux activés
- ✅ Gestion d'erreurs robuste (ne bloque pas l'opération principale)

---

## 📁 FICHIERS CRÉÉS/MODIFIÉS

### Nouveaux Fichiers

1. **`Models/NotificationPreference.cs`**
   - Modèle de données pour les préférences

2. **`Services/Repositories/INotificationPreferenceRepository.cs`**
   - Interface du repository

3. **`Services/NotificationPreferenceService.cs`**
   - Implémentation du service de préférences

4. **`Services/NotificationOrchestratorService.cs`**
   - Service orchestrateur unifié

5. **`Controllers/NotificationPreferenceController.cs`**
   - Contrôleur API pour les préférences

6. **`Migrations/20251121102432_AddNotificationPreferences.cs`**
   - Migration pour créer la table `NotificationPreferences`

### Fichiers Modifiés

1. **`Data/akademiaDbContext.cs`**
   - Ajout de `DbSet<NotificationPreference>`

2. **`Controllers/SeanceController.cs`**
   - Intégration des notifications automatiques lors de la création

3. **`Controllers/PaiementController.cs`**
   - Intégration des notifications automatiques lors de la création et confirmation

4. **`Program.cs`**
   - Enregistrement des nouveaux services

---

## 🔧 CONFIGURATION

### Enregistrement des Services

Les services suivants ont été enregistrés dans `Program.cs` :

```csharp
builder.Services.AddScoped<INotificationPreferenceRepository, NotificationPreferenceService>();
builder.Services.AddScoped<NotificationOrchestratorService>();
```

### Migration

Pour appliquer les changements de base de données :

```bash
dotnet ef database update
```

---

## 📊 WORKFLOW DES NOTIFICATIONS

### 1. Création d'une Séance

```
1. POST /api/Seance
   ↓
2. Séance créée en BDD
   ↓
3. NotificationOrchestratorService.NotifySeanceLanceeAsync()
   ↓
4. Récupération des étudiants via CoursPromotion
   ↓
5. Pour chaque étudiant:
   - Vérification des préférences
   - Envoi via BDD (si activé)
   - Envoi via SignalR (si activé)
   - Envoi via FCM (si activé)
```

### 2. Création/Confirmation d'un Paiement

```
1. POST /api/Paiement ou PUT /api/Paiement/confirmer/{id}
   ↓
2. Paiement créé/confirmé en BDD
   ↓
3. NotificationOrchestratorService.NotifyPaiementFraisAsync()
   ↓
4. Récupération de l'utilisateur associé à l'étudiant
   ↓
5. Vérification des préférences
   ↓
6. Envoi via tous les canaux activés
```

---

## 🎨 EXEMPLES D'UTILISATION

### Gérer ses Préférences

```http
# Récupérer mes préférences
GET /api/NotificationPreference/mes-preferences
Authorization: Bearer {token}

# Mettre à jour les préférences pour les séances
POST /api/NotificationPreference
Authorization: Bearer {token}
Content-Type: application/json

{
  "idUtilisateur": 123,
  "typeNotification": "seance",
  "activerBDD": true,
  "activerPush": true,
  "activerSignalR": true,
  "activerEmail": false,
  "activerSMS": false,
  "frequence": "immediat",
  "heureDebut": "08:00:00",
  "heureFin": "22:00:00",
  "activerWeekend": false
}
```

### Créer une Séance (avec notification automatique)

```http
POST /api/Seance
Authorization: Bearer {token}
Content-Type: application/json

{
  "dateSeance": "2025-11-25",
  "heureDebut": "08:00:00",
  "heureFin": "10:00:00",
  "typeSeance": "Cours",
  "idCours": 5
}
```

**Résultat:** Tous les étudiants de la promotion concernée reçoivent automatiquement une notification selon leurs préférences.

---

## ✅ TESTS RECOMMANDÉS

1. **Créer une séance** et vérifier que les notifications sont envoyées
2. **Créer un paiement** et vérifier la notification
3. **Confirmer un paiement** et vérifier la notification de confirmation
4. **Modifier les préférences** et vérifier que les notifications respectent les nouvelles préférences
5. **Désactiver un canal** (ex: Push) et vérifier que les notifications ne sont pas envoyées via ce canal
6. **Tester les heures silencieuses** (créer une notification en dehors des heures autorisées)

---

## 🚀 PROCHAINES ÉTAPES (Optionnelles)

1. **Notifications programmées** (rappels de cours, devoirs)
2. **Templates de notifications** (personnalisation des messages)
3. **Notifications groupées** (résumés quotidiens/hebdomadaires)
4. **Analytics** (taux d'ouverture, engagement)
5. **Notifications email** (intégration complète)
6. **Notifications SMS** (pour événements critiques)

---

**Document généré le:** 18 Novembre 2025  
**Version:** 1.0

