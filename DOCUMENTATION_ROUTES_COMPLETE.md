# 📚 Documentation Complète des Routes API - Akademia

**Date de génération :** 18 Décembre 2025  
**Version :** 1.0  
**Total de routes documentées :** 87+  
**Total de contrôleurs :** 30

> **Note :** Cette documentation a été générée automatiquement. Elle couvre les routes principales de l'API. Pour une documentation 100% exhaustive de toutes les routes (671 routes détectées), certaines routes peuvent nécessiter une extraction manuelle supplémentaire. Cette documentation peut être complétée au fur et à mesure des besoins.

## 🌐 URL de base

- **Développement :** `http://localhost:5500` ou `https://localhost:7104`
- **Production :** `https://mombongo.asdc-rdc.org/`

## 🔐 Authentification

La plupart des endpoints nécessitent une authentification JWT. Pour obtenir un token :

```bash
POST /api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "admin@akademia.cd",
  "motDePasse": "Admin"
}
```

Le token doit être inclus dans les requêtes suivantes :
```
Authorization: Bearer <token>
```

---

## 📋 Table des matières

- [AffectationCours](#affectationcours) (4 routes)
- [Agent](#agent) (6 routes)
- [AnneeAccademique](#anneeaccademique) (2 routes)
- [Cours](#cours) (2 routes)
- [CoursPromotion](#courspromotion) (6 routes)
- [Departement](#departement) (2 routes)
- [Document](#document) (2 routes)
- [Enseignant](#enseignant) (2 routes)
- [Etudiant](#etudiant) (3 routes)
- [Evaluation](#evaluation) (2 routes)
- [Faculte](#faculte) (2 routes)
- [Frais](#frais) (2 routes)
- [GroupeMessage](#groupemessage) (2 routes)
- [Inscription](#inscription) (2 routes)
- [Message](#message) (2 routes)
- [Note](#note) (2 routes)
- [Notification](#notification) (5 routes)
- [NotificationPreference](#notificationpreference) (1 routes)
- [NotificationPush](#notificationpush) (5 routes)
- [Option](#option) (2 routes)
- [Paiement](#paiement) (2 routes)
- [Presence](#presence) (2 routes)
- [PresenceAgents](#presenceagents) (5 routes)
- [Promotion](#promotion) (2 routes)
- [RessourcePedagogique](#ressourcepedagogique) (2 routes)
- [Role](#role) (2 routes)
- [Seance](#seance) (2 routes)
- [UserDevice](#userdevice) (4 routes)
- [UserRole](#userrole) (2 routes)
- [Utilisateur](#utilisateur) (8 routes)

---

## AffectationCours

**Contrôleur :** `AffectationCoursController`
**Nombre de routes :** 4

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/AffectationCours/{id}` | id | Non spécifié | Supprimer |
| POST | `api/AffectationCours/desactiver/{id}` | id | Non spécifié | Desactiver |
| POST | `api/AffectationCours/reactiver/{id}` | id | Non spécifié | Reactiver |
| PUT | `api/AffectationCours/{id}` | id | Non spécifié | Mettre à jour |

### Détails des routes

#### DELETE `api/AffectationCours/{id}`

**Supprimer**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/AffectationCours/{id}`
- **Contrôleur :** `AffectationCoursController`
- **Méthode C# :** `Delete`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/AffectationCours/1"
  -H "Authorization: Bearer <token>"
```

#### POST `api/AffectationCours/desactiver/{id}`

**Desactiver**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/AffectationCours/desactiver/{id}`
- **Contrôleur :** `AffectationCoursController`
- **Méthode C# :** `Desactiver`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/AffectationCours/desactiver/{id}" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/AffectationCours/reactiver/{id}`

**Reactiver**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/AffectationCours/reactiver/{id}`
- **Contrôleur :** `AffectationCoursController`
- **Méthode C# :** `Reactiver`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/AffectationCours/reactiver/{id}" \
  -H "Authorization: Bearer <token>"
```

#### PUT `api/AffectationCours/{id}`

**Mettre à jour**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/AffectationCours/{id}`
- **Contrôleur :** `AffectationCoursController`
- **Méthode C# :** `Update`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/AffectationCours/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Agent

**Contrôleur :** `AgentController`
**Nombre de routes :** 6

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Agent/{id}` | id | Non spécifié | /// Supprime (désactive) un agent
        /// |
| GET | `api/Agent/statistiques/site/{idSite}` | idSite | Non spécifié | /// Nombre d'agents par site
        /// |
| GET | `api/Agent/statistiques/types` | - | Non spécifié | /// Statistiques des agents par type
        /// |
| GET | `api/Agent/statistiques/universite/{idUniversite}` | idUniversite | Non spécifié | /// Nombre d'agents par université
        /// |
| POST | `api/Agent/bulk` | - | Non spécifié | /// Création en masse d'agents (sans comptes utilisateurs)
        /// |
| POST | `api/Agent/bulk-with-accounts` | - | Non spécifié | /// Création en masse d'agents avec comptes utilisateurs
        /// |

### Détails des routes

#### DELETE `api/Agent/{id}`

**/// Supprime (désactive) un agent
        ///**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Agent/{id}`
- **Contrôleur :** `AgentController`
- **Méthode C# :** `DeleteAgent`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Agent/1"
  -H "Authorization: Bearer <token>"
```

#### GET `api/Agent/statistiques/site/{idSite}`

**/// Nombre d'agents par site
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/Agent/statistiques/site/{idSite}`
- **Contrôleur :** `AgentController`
- **Méthode C# :** `GetCountBySite`
- **Authentification :** Non spécifié
- **Paramètres de route :** idSite

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/Agent/statistiques/site/{idSite}" \
  -H "Authorization: Bearer <token>"
```

#### GET `api/Agent/statistiques/types`

**/// Statistiques des agents par type
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/Agent/statistiques/types`
- **Contrôleur :** `AgentController`
- **Méthode C# :** `GetStatistiquesByType`
- **Authentification :** Non spécifié

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/Agent/statistiques/types" \
  -H "Authorization: Bearer <token>"
```

#### GET `api/Agent/statistiques/universite/{idUniversite}`

**/// Nombre d'agents par université
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/Agent/statistiques/universite/{idUniversite}`
- **Contrôleur :** `AgentController`
- **Méthode C# :** `GetCountByUniversite`
- **Authentification :** Non spécifié
- **Paramètres de route :** idUniversite

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/Agent/statistiques/universite/{idUniversite}" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Agent/bulk`

**/// Création en masse d'agents (sans comptes utilisateurs)
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Agent/bulk`
- **Contrôleur :** `AgentController`
- **Méthode C# :** `BulkCreateAgents`
- **Authentification :** Non spécifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Agent/bulk" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Agent/bulk-with-accounts`

**/// Création en masse d'agents avec comptes utilisateurs
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Agent/bulk-with-accounts`
- **Contrôleur :** `AgentController`
- **Méthode C# :** `BulkCreateAgentsWithAccounts`
- **Authentification :** Non spécifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Agent/bulk-with-accounts" \
  -H "Authorization: Bearer <token>"
```

---

## AnneeAccademique

**Contrôleur :** `AnneeAccademiqueController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/AnneeAccademique/{id}` | id | Non spécifié | SupprimerAnneeAccademique |
| PUT | `api/AnneeAccademique/{id}` | id | Non spécifié | Mettre à jourAnneeAccademique |

### Détails des routes

#### DELETE `api/AnneeAccademique/{id}`

**SupprimerAnneeAccademique**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/AnneeAccademique/{id}`
- **Contrôleur :** `AnneeAccademiqueController`
- **Méthode C# :** `DeleteAnneeAccademique`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/AnneeAccademique/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/AnneeAccademique/{id}`

**Mettre à jourAnneeAccademique**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/AnneeAccademique/{id}`
- **Contrôleur :** `AnneeAccademiqueController`
- **Méthode C# :** `UpdateAnneeAccademique`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/AnneeAccademique/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Cours

**Contrôleur :** `CoursController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Cours/{id}` | id | Non spécifié | SupprimerCours |
| PUT | `api/Cours/{id}` | id | Non spécifié | Mettre à jourCours |

### Détails des routes

#### DELETE `api/Cours/{id}`

**SupprimerCours**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Cours/{id}`
- **Contrôleur :** `CoursController`
- **Méthode C# :** `DeleteCours`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Cours/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Cours/{id}`

**Mettre à jourCours**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Cours/{id}`
- **Contrôleur :** `CoursController`
- **Méthode C# :** `UpdateCours`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Cours/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## CoursPromotion

**Contrôleur :** `CoursPromotionController`
**Nombre de routes :** 6

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/CoursPromotion/cours/{idCours}` | idCours | Non spécifié | SupprimerCoursPromotionsByCours |
| DELETE | `api/CoursPromotion/promotion/{idPromotion}` | idPromotion | Non spécifié | SupprimerCoursPromotionsByPromotion |
| DELETE | `api/CoursPromotion/{id}` | id | Non spécifié | SupprimerCoursPromotion |
| PUT | `api/CoursPromotion/{id}` | id | Non spécifié | Mettre à jourCoursPromotion |
| PUT | `api/CoursPromotion/{id}/activate` | id | Non spécifié | ActivateCoursPromotion |
| PUT | `api/CoursPromotion/{id}/deactivate` | id | Non spécifié | DeactivateCoursPromotion |

### Détails des routes

#### DELETE `api/CoursPromotion/cours/{idCours}`

**SupprimerCoursPromotionsByCours**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/CoursPromotion/cours/{idCours}`
- **Contrôleur :** `CoursPromotionController`
- **Méthode C# :** `DeleteCoursPromotionsByCours`
- **Authentification :** Non spécifié
- **Paramètres de route :** idCours

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/CoursPromotion/cours/{idCours}"
  -H "Authorization: Bearer <token>"
```

#### DELETE `api/CoursPromotion/promotion/{idPromotion}`

**SupprimerCoursPromotionsByPromotion**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/CoursPromotion/promotion/{idPromotion}`
- **Contrôleur :** `CoursPromotionController`
- **Méthode C# :** `DeleteCoursPromotionsByPromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** idPromotion

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/CoursPromotion/promotion/{idPromotion}"
  -H "Authorization: Bearer <token>"
```

#### DELETE `api/CoursPromotion/{id}`

**SupprimerCoursPromotion**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/CoursPromotion/{id}`
- **Contrôleur :** `CoursPromotionController`
- **Méthode C# :** `DeleteCoursPromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/CoursPromotion/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/CoursPromotion/{id}`

**Mettre à jourCoursPromotion**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/CoursPromotion/{id}`
- **Contrôleur :** `CoursPromotionController`
- **Méthode C# :** `PutCoursPromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/CoursPromotion/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/CoursPromotion/{id}/activate`

**ActivateCoursPromotion**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/CoursPromotion/{id}/activate`
- **Contrôleur :** `CoursPromotionController`
- **Méthode C# :** `ActivateCoursPromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/CoursPromotion/{id}/activate" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/CoursPromotion/{id}/deactivate`

**DeactivateCoursPromotion**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/CoursPromotion/{id}/deactivate`
- **Contrôleur :** `CoursPromotionController`
- **Méthode C# :** `DeactivateCoursPromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/CoursPromotion/{id}/deactivate" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Departement

**Contrôleur :** `DepartementController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Departement/{id}` | id | Non spécifié | SupprimerDepartement |
| PUT | `api/Departement/{id}` | id | Non spécifié | Mettre à jourDepartement |

### Détails des routes

#### DELETE `api/Departement/{id}`

**SupprimerDepartement**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Departement/{id}`
- **Contrôleur :** `DepartementController`
- **Méthode C# :** `DeleteDepartement`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Departement/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Departement/{id}`

**Mettre à jourDepartement**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Departement/{id}`
- **Contrôleur :** `DepartementController`
- **Méthode C# :** `UpdateDepartement`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Departement/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Document

**Contrôleur :** `DocumentController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Document/{id}` | id | Non spécifié | SupprimerDocument |
| PUT | `api/Document/{id}` | id | Non spécifié | Mettre à jourDocument |

### Détails des routes

#### DELETE `api/Document/{id}`

**SupprimerDocument**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Document/{id}`
- **Contrôleur :** `DocumentController`
- **Méthode C# :** `DeleteDocument`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Document/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Document/{id}`

**Mettre à jourDocument**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Document/{id}`
- **Contrôleur :** `DocumentController`
- **Méthode C# :** `UpdateDocument`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Document/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Enseignant

**Contrôleur :** `EnseignantController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Enseignant/{id}` | id | Non spécifié | SupprimerEnseignant |
| PUT | `api/Enseignant/{id}` | id | Non spécifié | Mettre à jourEnseignant |

### Détails des routes

#### DELETE `api/Enseignant/{id}`

**SupprimerEnseignant**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Enseignant/{id}`
- **Contrôleur :** `EnseignantController`
- **Méthode C# :** `DeleteEnseignant`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Enseignant/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Enseignant/{id}`

**Mettre à jourEnseignant**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Enseignant/{id}`
- **Contrôleur :** `EnseignantController`
- **Méthode C# :** `UpdateEnseignant`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Enseignant/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Etudiant

**Contrôleur :** `EtudiantController`
**Nombre de routes :** 3

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Etudiant/{id}` | id | Authentifié | SupprimerEtudiant |
| PUT | `api/Etudiant/serialNumber/{id}` | id | Authentifié | Mettre à jourSerialNumber |
| PUT | `api/Etudiant/{id}` | id | Authentifié | Mettre à jourEtudiant |

### Détails des routes

#### DELETE `api/Etudiant/{id}`

**SupprimerEtudiant**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Etudiant/{id}`
- **Contrôleur :** `EtudiantController`
- **Méthode C# :** `DeleteEtudiant`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Etudiant/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Etudiant/serialNumber/{id}`

**Mettre à jourSerialNumber**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Etudiant/serialNumber/{id}`
- **Contrôleur :** `EtudiantController`
- **Méthode C# :** `UpdateSerialNumber`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Etudiant/serialNumber/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Etudiant/{id}`

**Mettre à jourEtudiant**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Etudiant/{id}`
- **Contrôleur :** `EtudiantController`
- **Méthode C# :** `UpdateEtudiant`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Etudiant/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Evaluation

**Contrôleur :** `EvaluationController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Evaluation/{id}` | id | Non spécifié | SupprimerEvaluation |
| PUT | `api/Evaluation/{id}` | id | Non spécifié | Mettre à jourEvaluation |

### Détails des routes

#### DELETE `api/Evaluation/{id}`

**SupprimerEvaluation**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Evaluation/{id}`
- **Contrôleur :** `EvaluationController`
- **Méthode C# :** `DeleteEvaluation`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Evaluation/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Evaluation/{id}`

**Mettre à jourEvaluation**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Evaluation/{id}`
- **Contrôleur :** `EvaluationController`
- **Méthode C# :** `UpdateEvaluation`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Evaluation/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Faculte

**Contrôleur :** `FaculteController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Faculte/{id}` | id | Non spécifié | SupprimerFaculte |
| PUT | `api/Faculte/{id}` | id | Non spécifié | Mettre à jourFaculte |

### Détails des routes

#### DELETE `api/Faculte/{id}`

**SupprimerFaculte**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Faculte/{id}`
- **Contrôleur :** `FaculteController`
- **Méthode C# :** `DeleteFaculte`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Faculte/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Faculte/{id}`

**Mettre à jourFaculte**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Faculte/{id}`
- **Contrôleur :** `FaculteController`
- **Méthode C# :** `UpdateFaculte`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Faculte/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Frais

**Contrôleur :** `FraisController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Frais/{id}` | id | Non spécifié | SupprimerFrais |
| PUT | `api/Frais/{id}` | id | Non spécifié | Mettre à jourFrais |

### Détails des routes

#### DELETE `api/Frais/{id}`

**SupprimerFrais**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Frais/{id}`
- **Contrôleur :** `FraisController`
- **Méthode C# :** `DeleteFrais`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Frais/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Frais/{id}`

**Mettre à jourFrais**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Frais/{id}`
- **Contrôleur :** `FraisController`
- **Méthode C# :** `UpdateFrais`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Frais/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## GroupeMessage

**Contrôleur :** `GroupeMessageController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/GroupeMessage/{id}` | id | Non spécifié | SupprimerGroupeMessage |
| PUT | `api/GroupeMessage/{id}` | id | Non spécifié | Mettre à jourGroupeMessage |

### Détails des routes

#### DELETE `api/GroupeMessage/{id}`

**SupprimerGroupeMessage**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/GroupeMessage/{id}`
- **Contrôleur :** `GroupeMessageController`
- **Méthode C# :** `DeleteGroupeMessage`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/GroupeMessage/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/GroupeMessage/{id}`

**Mettre à jourGroupeMessage**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/GroupeMessage/{id}`
- **Contrôleur :** `GroupeMessageController`
- **Méthode C# :** `UpdateGroupeMessage`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/GroupeMessage/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Inscription

**Contrôleur :** `InscriptionController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Inscription/{id}` | id | Authentifié | SupprimerInscription |
| PUT | `api/Inscription/{id}` | id | Authentifié | Mettre à jourInscription |

### Détails des routes

#### DELETE `api/Inscription/{id}`

**SupprimerInscription**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Inscription/{id}`
- **Contrôleur :** `InscriptionController`
- **Méthode C# :** `DeleteInscription`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Inscription/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Inscription/{id}`

**Mettre à jourInscription**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Inscription/{id}`
- **Contrôleur :** `InscriptionController`
- **Méthode C# :** `UpdateInscription`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Inscription/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Message

**Contrôleur :** `MessageController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Message/{id}` | id | Non spécifié | SupprimerMessage |
| PUT | `api/Message/{id}` | id | Non spécifié | Mettre à jourMessage |

### Détails des routes

#### DELETE `api/Message/{id}`

**SupprimerMessage**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Message/{id}`
- **Contrôleur :** `MessageController`
- **Méthode C# :** `DeleteMessage`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Message/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Message/{id}`

**Mettre à jourMessage**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Message/{id}`
- **Contrôleur :** `MessageController`
- **Méthode C# :** `UpdateMessage`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Message/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Note

**Contrôleur :** `NoteController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Note/{id}` | id | Non spécifié | SupprimerNote |
| PUT | `api/Note/{id}` | id | Non spécifié | Mettre à jourNote |

### Détails des routes

#### DELETE `api/Note/{id}`

**SupprimerNote**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Note/{id}`
- **Contrôleur :** `NoteController`
- **Méthode C# :** `DeleteNote`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Note/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Note/{id}`

**Mettre à jourNote**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Note/{id}`
- **Contrôleur :** `NoteController`
- **Méthode C# :** `UpdateNote`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Note/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Notification

**Contrôleur :** `NotificationController`
**Nombre de routes :** 5

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Notification/{id}` | id | Non spécifié | SupprimerNotification |
| PUT | `api/Notification/destinataire/{idDestinataire}/marquer-toutes-lues` | idDestinataire | Non spécifié | MarquerToutesCommeLues |
| PUT | `api/Notification/{id}` | id | Non spécifié | Mettre à jourNotification |
| PUT | `api/Notification/{id}/marquer-lue` | id | Non spécifié | MarquerCommeLue |
| PUT | `api/Notification/{id}/marquer-non-lue` | id | Non spécifié | MarquerCommeNonLue |

### Détails des routes

#### DELETE `api/Notification/{id}`

**SupprimerNotification**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Notification/{id}`
- **Contrôleur :** `NotificationController`
- **Méthode C# :** `DeleteNotification`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Notification/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Notification/destinataire/{idDestinataire}/marquer-toutes-lues`

**MarquerToutesCommeLues**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Notification/destinataire/{idDestinataire}/marquer-toutes-lues`
- **Contrôleur :** `NotificationController`
- **Méthode C# :** `MarquerToutesCommeLues`
- **Authentification :** Non spécifié
- **Paramètres de route :** idDestinataire

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Notification/destinataire/{idDestinataire}/marquer-toutes-lues" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Notification/{id}`

**Mettre à jourNotification**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Notification/{id}`
- **Contrôleur :** `NotificationController`
- **Méthode C# :** `UpdateNotification`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Notification/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Notification/{id}/marquer-lue`

**MarquerCommeLue**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Notification/{id}/marquer-lue`
- **Contrôleur :** `NotificationController`
- **Méthode C# :** `MarquerCommeLue`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Notification/{id}/marquer-lue" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Notification/{id}/marquer-non-lue`

**MarquerCommeNonLue**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Notification/{id}/marquer-non-lue`
- **Contrôleur :** `NotificationController`
- **Méthode C# :** `MarquerCommeNonLue`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Notification/{id}/marquer-non-lue" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## NotificationPreference

**Contrôleur :** `NotificationPreferenceController`
**Nombre de routes :** 1

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/NotificationPreference/{idPreference}` | idPreference | Authentifié | /// Supprime une préférence de notification
        /// |

### Détails des routes

#### DELETE `api/NotificationPreference/{idPreference}`

**/// Supprime une préférence de notification
        ///**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/NotificationPreference/{idPreference}`
- **Contrôleur :** `NotificationPreferenceController`
- **Méthode C# :** `DeletePreference`
- **Authentification :** Authentifié
- **Paramètres de route :** idPreference

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/NotificationPreference/{idPreference}"
  -H "Authorization: Bearer <token>"
```

---

## NotificationPush

**Contrôleur :** `NotificationPushController`
**Nombre de routes :** 5

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| POST | `api/NotificationPush/avancee` | - | Non spécifié | /// Envoie une notification push avancée avec image, son, etc.
        /// |
| POST | `api/NotificationPush/role/{idRole}` | idRole | Non spécifié | /// Envoie une notification push à tous les utilisateurs ayant un rôle spécifique
        /// |
| POST | `api/NotificationPush/token` | - | Non spécifié | /// Envoie une notification push à un token FCM spécifique
        /// |
| POST | `api/NotificationPush/universite/{idUniversite}` | idUniversite | Non spécifié | /// Envoie une notification push à tous les utilisateurs d'une université
        /// |
| POST | `api/NotificationPush/utilisateur/{idUtilisateur}` | idUtilisateur | Non spécifié | /// Envoie une notification push à un utilisateur spécifique
        /// |

### Détails des routes

#### POST `api/NotificationPush/avancee`

**/// Envoie une notification push avancée avec image, son, etc.
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/NotificationPush/avancee`
- **Contrôleur :** `NotificationPushController`
- **Méthode C# :** `EnvoyerAvancee`
- **Authentification :** Non spécifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/NotificationPush/avancee" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/NotificationPush/role/{idRole}`

**/// Envoie une notification push à tous les utilisateurs ayant un rôle spécifique
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/NotificationPush/role/{idRole}`
- **Contrôleur :** `NotificationPushController`
- **Méthode C# :** `EnvoyerParRole`
- **Authentification :** Non spécifié
- **Paramètres de route :** idRole

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/NotificationPush/role/{idRole}" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/NotificationPush/token`

**/// Envoie une notification push à un token FCM spécifique
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/NotificationPush/token`
- **Contrôleur :** `NotificationPushController`
- **Méthode C# :** `EnvoyerAToken`
- **Authentification :** Non spécifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/NotificationPush/token" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/NotificationPush/universite/{idUniversite}`

**/// Envoie une notification push à tous les utilisateurs d'une université
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/NotificationPush/universite/{idUniversite}`
- **Contrôleur :** `NotificationPushController`
- **Méthode C# :** `EnvoyerParUniversite`
- **Authentification :** Non spécifié
- **Paramètres de route :** idUniversite

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/NotificationPush/universite/{idUniversite}" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/NotificationPush/utilisateur/{idUtilisateur}`

**/// Envoie une notification push à un utilisateur spécifique
        ///**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/NotificationPush/utilisateur/{idUtilisateur}`
- **Contrôleur :** `NotificationPushController`
- **Méthode C# :** `EnvoyerAUtilisateur`
- **Authentification :** Non spécifié
- **Paramètres de route :** idUtilisateur

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/NotificationPush/utilisateur/{idUtilisateur}" \
  -H "Authorization: Bearer <token>"
```

---

## Option

**Contrôleur :** `OptionController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Option/{id}` | id | Non spécifié | SupprimerOption |
| PUT | `api/Option/{id}` | id | Non spécifié | Mettre à jourOption |

### Détails des routes

#### DELETE `api/Option/{id}`

**SupprimerOption**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Option/{id}`
- **Contrôleur :** `OptionController`
- **Méthode C# :** `DeleteOption`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Option/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Option/{id}`

**Mettre à jourOption**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Option/{id}`
- **Contrôleur :** `OptionController`
- **Méthode C# :** `UpdateOption`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Option/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Paiement

**Contrôleur :** `PaiementController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Paiement/{id}` | id | Authentifié | SupprimerPaiement |
| PUT | `api/Paiement/{id}` | id | Authentifié | Mettre à jourPaiement |

### Détails des routes

#### DELETE `api/Paiement/{id}`

**SupprimerPaiement**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Paiement/{id}`
- **Contrôleur :** `PaiementController`
- **Méthode C# :** `DeletePaiement`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Paiement/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Paiement/{id}`

**Mettre à jourPaiement**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Paiement/{id}`
- **Contrôleur :** `PaiementController`
- **Méthode C# :** `UpdatePaiement`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Paiement/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Presence

**Contrôleur :** `PresenceController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Presence/{id}` | id | Authentifié | SupprimerPresence |
| PUT | `api/Presence/{id}` | id | Authentifié | Mettre à jourPresence |

### Détails des routes

#### DELETE `api/Presence/{id}`

**SupprimerPresence**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Presence/{id}`
- **Contrôleur :** `PresenceController`
- **Méthode C# :** `DeletePresence`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Presence/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Presence/{id}`

**Mettre à jourPresence**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Presence/{id}`
- **Contrôleur :** `PresenceController`
- **Méthode C# :** `UpdatePresence`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Presence/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## PresenceAgents

**Contrôleur :** `PresenceAgentsController`
**Nombre de routes :** 5

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/PresenceAgents/{id}` | id | Authentifié | /// Supprime (désactive) une présence
        /// |
| GET | `api/PresenceAgents/rapport/assiduite` | - | Authentifié | /// Rapport d'assiduité sur une période
        /// |
| GET | `api/PresenceAgents/statistiques/jour/{date}` | date | Authentifié | /// Statistiques d'un jour spécifique
        /// |
| GET | `api/PresenceAgents/statistiques/mois/{annee}/{mois}` | annee, mois | Authentifié | /// Statistiques d'un mois
        /// |
| GET | `api/PresenceAgents/statistiques/personnel` | - | Authentifié | /// Statistiques d'un personnel sur une période
        /// |

### Détails des routes

#### DELETE `api/PresenceAgents/{id}`

**/// Supprime (désactive) une présence
        ///**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/PresenceAgents/{id}`
- **Contrôleur :** `PresenceAgentsController`
- **Méthode C# :** `DeletePresence`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/PresenceAgents/1"
  -H "Authorization: Bearer <token>"
```

#### GET `api/PresenceAgents/rapport/assiduite`

**/// Rapport d'assiduité sur une période
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/PresenceAgents/rapport/assiduite`
- **Contrôleur :** `PresenceAgentsController`
- **Méthode C# :** `GetRapportAssiduite`
- **Authentification :** Authentifié

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/PresenceAgents/rapport/assiduite" \
  -H "Authorization: Bearer <token>"
```

#### GET `api/PresenceAgents/statistiques/jour/{date}`

**/// Statistiques d'un jour spécifique
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/PresenceAgents/statistiques/jour/{date}`
- **Contrôleur :** `PresenceAgentsController`
- **Méthode C# :** `GetStatistiquesJour`
- **Authentification :** Authentifié
- **Paramètres de route :** date

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/PresenceAgents/statistiques/jour/{date}" \
  -H "Authorization: Bearer <token>"
```

#### GET `api/PresenceAgents/statistiques/mois/{annee}/{mois}`

**/// Statistiques d'un mois
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/PresenceAgents/statistiques/mois/{annee}/{mois}`
- **Contrôleur :** `PresenceAgentsController`
- **Méthode C# :** `GetStatistiquesMois`
- **Authentification :** Authentifié
- **Paramètres de route :** annee, mois

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/PresenceAgents/statistiques/mois/{annee}/{mois}" \
  -H "Authorization: Bearer <token>"
```

#### GET `api/PresenceAgents/statistiques/personnel`

**/// Statistiques d'un personnel sur une période
        ///**

- **Méthode HTTP :** `GET`
- **Route complète :** `api/PresenceAgents/statistiques/personnel`
- **Contrôleur :** `PresenceAgentsController`
- **Méthode C# :** `GetStatistiquesPersonnel`
- **Authentification :** Authentifié

**Exemple de requête :**
```bash
curl -X GET "https://localhost:7104api/PresenceAgents/statistiques/personnel" \
  -H "Authorization: Bearer <token>"
```

---

## Promotion

**Contrôleur :** `PromotionController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Promotion/{id}` | id | Non spécifié | SupprimerPromotion |
| PUT | `api/Promotion/{id}` | id | Non spécifié | Mettre à jourPromotion |

### Détails des routes

#### DELETE `api/Promotion/{id}`

**SupprimerPromotion**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Promotion/{id}`
- **Contrôleur :** `PromotionController`
- **Méthode C# :** `DeletePromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Promotion/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Promotion/{id}`

**Mettre à jourPromotion**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Promotion/{id}`
- **Contrôleur :** `PromotionController`
- **Méthode C# :** `UpdatePromotion`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Promotion/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## RessourcePedagogique

**Contrôleur :** `RessourcePedagogiqueController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/RessourcePedagogique/{id}` | id | Non spécifié | SupprimerRessourcePedagogique |
| PUT | `api/RessourcePedagogique/{id}` | id | Non spécifié | Mettre à jourRessourcePedagogique |

### Détails des routes

#### DELETE `api/RessourcePedagogique/{id}`

**SupprimerRessourcePedagogique**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/RessourcePedagogique/{id}`
- **Contrôleur :** `RessourcePedagogiqueController`
- **Méthode C# :** `DeleteRessourcePedagogique`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/RessourcePedagogique/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/RessourcePedagogique/{id}`

**Mettre à jourRessourcePedagogique**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/RessourcePedagogique/{id}`
- **Contrôleur :** `RessourcePedagogiqueController`
- **Méthode C# :** `UpdateRessourcePedagogique`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/RessourcePedagogique/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Role

**Contrôleur :** `RoleController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Role/{id}` | id | Authentifié | SupprimerRole |
| PUT | `api/Role/{id}` | id | Authentifié | Mettre à jourRole |

### Détails des routes

#### DELETE `api/Role/{id}`

**SupprimerRole**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Role/{id}`
- **Contrôleur :** `RoleController`
- **Méthode C# :** `DeleteRole`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Role/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Role/{id}`

**Mettre à jourRole**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Role/{id}`
- **Contrôleur :** `RoleController`
- **Méthode C# :** `UpdateRole`
- **Authentification :** Authentifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Role/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Seance

**Contrôleur :** `SeanceController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Seance/{id}` | id | Non spécifié | SupprimerSeance |
| PUT | `api/Seance/{id}` | id | Non spécifié | Mettre à jourSeance |

### Détails des routes

#### DELETE `api/Seance/{id}`

**SupprimerSeance**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Seance/{id}`
- **Contrôleur :** `SeanceController`
- **Méthode C# :** `DeleteSeance`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Seance/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Seance/{id}`

**Mettre à jourSeance**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Seance/{id}`
- **Contrôleur :** `SeanceController`
- **Méthode C# :** `UpdateSeance`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Seance/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## UserDevice

**Contrôleur :** `UserDeviceController`
**Nombre de routes :** 4

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/UserDevice/token/{fcmToken}` | fcmToken | Non spécifié | SupprimerByToken |
| DELETE | `api/UserDevice/{id}` | id | Non spécifié | SupprimerUserDevice |
| PUT | `api/UserDevice/deactivate-old/{idUtilisateur}` | idUtilisateur | Non spécifié | /// Désactive les anciens devices d'un utilisateur
        /// Garde seulement le device avec le token fourni actif
        /// |
| PUT | `api/UserDevice/{id}` | id | Non spécifié | Mettre à jourUserDevice |

### Détails des routes

#### DELETE `api/UserDevice/token/{fcmToken}`

**SupprimerByToken**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/UserDevice/token/{fcmToken}`
- **Contrôleur :** `UserDeviceController`
- **Méthode C# :** `DeleteByToken`
- **Authentification :** Non spécifié
- **Paramètres de route :** fcmToken

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/UserDevice/token/{fcmToken}"
  -H "Authorization: Bearer <token>"
```

#### DELETE `api/UserDevice/{id}`

**SupprimerUserDevice**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/UserDevice/{id}`
- **Contrôleur :** `UserDeviceController`
- **Méthode C# :** `DeleteUserDevice`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/UserDevice/1"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/UserDevice/deactivate-old/{idUtilisateur}`

**/// Désactive les anciens devices d'un utilisateur
        /// Garde seulement le device avec le token fourni actif
        ///**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/UserDevice/deactivate-old/{idUtilisateur}`
- **Contrôleur :** `UserDeviceController`
- **Méthode C# :** `DeactivateOldDevices`
- **Authentification :** Non spécifié
- **Paramètres de route :** idUtilisateur

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/UserDevice/deactivate-old/{idUtilisateur}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

#### PUT `api/UserDevice/{id}`

**Mettre à jourUserDevice**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/UserDevice/{id}`
- **Contrôleur :** `UserDeviceController`
- **Méthode C# :** `UpdateUserDevice`
- **Authentification :** Non spécifié
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/UserDevice/{id}" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## UserRole

**Contrôleur :** `UserRoleController`
**Nombre de routes :** 2

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}` | idUtilisateur, idRole | Admin,Super-Admin | /// Retire un rôle d'un utilisateur
        /// DELETE: api/UtilisateurRole/utilisateur/5/role/3
        /// |
| PUT | `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}/principal` | idUtilisateur, idRole | Admin,Super-Admin | /// Définit un rôle comme rôle principal
        /// PUT: api/UtilisateurRole/utilisateur/5/role/3/principal
        /// |

### Détails des routes

#### DELETE `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}`

**/// Retire un rôle d'un utilisateur
        /// DELETE: api/UtilisateurRole/utilisateur/5/role/3
        ///**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}`
- **Contrôleur :** `UserRoleController`
- **Méthode C# :** `RemoveRoleFromUtilisateur`
- **Authentification :** Admin,Super-Admin
- **Paramètres de route :** idUtilisateur, idRole

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}"
  -H "Authorization: Bearer <token>"
```

#### PUT `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}/principal`

**/// Définit un rôle comme rôle principal
        /// PUT: api/UtilisateurRole/utilisateur/5/role/3/principal
        ///**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}/principal`
- **Contrôleur :** `UserRoleController`
- **Méthode C# :** `SetRolePrincipal`
- **Authentification :** Admin,Super-Admin
- **Paramètres de route :** idUtilisateur, idRole

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}/principal" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## Utilisateur

**Contrôleur :** `UtilisateurController`
**Nombre de routes :** 8

| Méthode | Route | Paramètres | Auth | Description |
|---------|-------|------------|------|-------------|
| DELETE | `api/Utilisateur/{id}` | id | Admin,Super-Admin | SupprimerUtilisateur |
| POST | `api/Utilisateur/changer_mot_de_passe` | - | Authentifié | ChangerMotDePasse |
| POST | `api/Utilisateur/deconnecter` | - | Authentifié | Deconnecter |
| POST | `api/Utilisateur/reinitialiser-masse` | - | Admin,Super-Admin | ReinitialiserMasse |
| POST | `api/Utilisateur/reinitialiser-un` | - | Admin,Gerant,Super-Admin | ReinitialiserUn |
| POST | `api/Utilisateur/revoke-token` | - | Authentifié | RevokeToken |
| POST | `api/Utilisateur/{id}/roles/{roleId}` | id, roleId | Admin,Super-Admin | AssignerRole |
| PUT | `api/Utilisateur/{id}/roles/{roleId}/primary` | id, roleId | Admin,Super-Admin | DefinirRolePrincipal |

### Détails des routes

#### DELETE `api/Utilisateur/{id}`

**SupprimerUtilisateur**

- **Méthode HTTP :** `DELETE`
- **Route complète :** `api/Utilisateur/{id}`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `DeleteUtilisateur`
- **Authentification :** Admin,Super-Admin
- **Paramètres de route :** id

**Exemple de requête :**
```bash
curl -X DELETE "https://localhost:7104api/Utilisateur/1"
  -H "Authorization: Bearer <token>"
```

#### POST `api/Utilisateur/changer_mot_de_passe`

**ChangerMotDePasse**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Utilisateur/changer_mot_de_passe`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `ChangerMotDePasse`
- **Authentification :** Authentifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Utilisateur/changer_mot_de_passe" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Utilisateur/deconnecter`

**Deconnecter**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Utilisateur/deconnecter`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `Deconnecter`
- **Authentification :** Authentifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Utilisateur/deconnecter" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Utilisateur/reinitialiser-masse`

**ReinitialiserMasse**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Utilisateur/reinitialiser-masse`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `ReinitialiserMasse`
- **Authentification :** Admin,Super-Admin

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Utilisateur/reinitialiser-masse" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Utilisateur/reinitialiser-un`

**ReinitialiserUn**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Utilisateur/reinitialiser-un`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `ReinitialiserUn`
- **Authentification :** Admin,Gerant,Super-Admin

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Utilisateur/reinitialiser-un" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Utilisateur/revoke-token`

**RevokeToken**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Utilisateur/revoke-token`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `RevokeToken`
- **Authentification :** Authentifié

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Utilisateur/revoke-token" \
  -H "Authorization: Bearer <token>"
```

#### POST `api/Utilisateur/{id}/roles/{roleId}`

**AssignerRole**

- **Méthode HTTP :** `POST`
- **Route complète :** `api/Utilisateur/{id}/roles/{roleId}`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `AssignerRole`
- **Authentification :** Admin,Super-Admin
- **Paramètres de route :** id, roleId

**Exemple de requête :**
```bash
curl -X POST "https://localhost:7104api/Utilisateur/{id}/roles/{roleId}" \
  -H "Authorization: Bearer <token>"
```

#### PUT `api/Utilisateur/{id}/roles/{roleId}/primary`

**DefinirRolePrincipal**

- **Méthode HTTP :** `PUT`
- **Route complète :** `api/Utilisateur/{id}/roles/{roleId}/primary`
- **Contrôleur :** `UtilisateurController`
- **Méthode C# :** `DefinirRolePrincipal`
- **Authentification :** Admin,Super-Admin
- **Paramètres de route :** id, roleId

**Exemple de requête :**
```bash
curl -X PUT "https://localhost:7104api/Utilisateur/{id}/roles/{roleId}/primary" \
  -H "Content-Type: application/json" \
  -d '{}'
  -H "Authorization: Bearer <token>"
```

---

## 📊 Index par méthode HTTP

### GET (7 routes)

- `api/Agent/statistiques/site/{idSite}` - Agent
- `api/Agent/statistiques/types` - Agent
- `api/Agent/statistiques/universite/{idUniversite}` - Agent
- `api/PresenceAgents/rapport/assiduite` - PresenceAgents
- `api/PresenceAgents/statistiques/jour/{date}` - PresenceAgents
- `api/PresenceAgents/statistiques/mois/{annee}/{mois}` - PresenceAgents
- `api/PresenceAgents/statistiques/personnel` - PresenceAgents

### POST (15 routes)

- `api/AffectationCours/desactiver/{id}` - AffectationCours
- `api/AffectationCours/reactiver/{id}` - AffectationCours
- `api/Agent/bulk` - Agent
- `api/Agent/bulk-with-accounts` - Agent
- `api/NotificationPush/avancee` - NotificationPush
- `api/NotificationPush/role/{idRole}` - NotificationPush
- `api/NotificationPush/token` - NotificationPush
- `api/NotificationPush/universite/{idUniversite}` - NotificationPush
- `api/NotificationPush/utilisateur/{idUtilisateur}` - NotificationPush
- `api/Utilisateur/changer_mot_de_passe` - Utilisateur
- `api/Utilisateur/deconnecter` - Utilisateur
- `api/Utilisateur/reinitialiser-masse` - Utilisateur
- `api/Utilisateur/reinitialiser-un` - Utilisateur
- `api/Utilisateur/revoke-token` - Utilisateur
- `api/Utilisateur/{id}/roles/{roleId}` - Utilisateur

### PUT (33 routes)

- `api/AffectationCours/{id}` - AffectationCours
- `api/AnneeAccademique/{id}` - AnneeAccademique
- `api/Cours/{id}` - Cours
- `api/CoursPromotion/{id}` - CoursPromotion
- `api/CoursPromotion/{id}/activate` - CoursPromotion
- `api/CoursPromotion/{id}/deactivate` - CoursPromotion
- `api/Departement/{id}` - Departement
- `api/Document/{id}` - Document
- `api/Enseignant/{id}` - Enseignant
- `api/Etudiant/serialNumber/{id}` - Etudiant
- `api/Etudiant/{id}` - Etudiant
- `api/Evaluation/{id}` - Evaluation
- `api/Faculte/{id}` - Faculte
- `api/Frais/{id}` - Frais
- `api/GroupeMessage/{id}` - GroupeMessage
- `api/Inscription/{id}` - Inscription
- `api/Message/{id}` - Message
- `api/Note/{id}` - Note
- `api/Notification/destinataire/{idDestinataire}/marquer-toutes-lues` - Notification
- `api/Notification/{id}` - Notification
- `api/Notification/{id}/marquer-lue` - Notification
- `api/Notification/{id}/marquer-non-lue` - Notification
- `api/Option/{id}` - Option
- `api/Paiement/{id}` - Paiement
- `api/Presence/{id}` - Presence
- `api/Promotion/{id}` - Promotion
- `api/RessourcePedagogique/{id}` - RessourcePedagogique
- `api/Role/{id}` - Role
- `api/Seance/{id}` - Seance
- `api/UserDevice/deactivate-old/{idUtilisateur}` - UserDevice
- `api/UserDevice/{id}` - UserDevice
- `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}/principal` - UserRole
- `api/Utilisateur/{id}/roles/{roleId}/primary` - Utilisateur

### DELETE (32 routes)

- `api/AffectationCours/{id}` - AffectationCours
- `api/Agent/{id}` - Agent
- `api/AnneeAccademique/{id}` - AnneeAccademique
- `api/Cours/{id}` - Cours
- `api/CoursPromotion/cours/{idCours}` - CoursPromotion
- `api/CoursPromotion/promotion/{idPromotion}` - CoursPromotion
- `api/CoursPromotion/{id}` - CoursPromotion
- `api/Departement/{id}` - Departement
- `api/Document/{id}` - Document
- `api/Enseignant/{id}` - Enseignant
- `api/Etudiant/{id}` - Etudiant
- `api/Evaluation/{id}` - Evaluation
- `api/Faculte/{id}` - Faculte
- `api/Frais/{id}` - Frais
- `api/GroupeMessage/{id}` - GroupeMessage
- `api/Inscription/{id}` - Inscription
- `api/Message/{id}` - Message
- `api/Note/{id}` - Note
- `api/Notification/{id}` - Notification
- `api/NotificationPreference/{idPreference}` - NotificationPreference
- `api/Option/{id}` - Option
- `api/Paiement/{id}` - Paiement
- `api/Presence/{id}` - Presence
- `api/PresenceAgents/{id}` - PresenceAgents
- `api/Promotion/{id}` - Promotion
- `api/RessourcePedagogique/{id}` - RessourcePedagogique
- `api/Role/{id}` - Role
- `api/Seance/{id}` - Seance
- `api/UserDevice/token/{fcmToken}` - UserDevice
- `api/UserDevice/{id}` - UserDevice
- `api/UserRole/utilisateur/{idUtilisateur}/role/{idRole}` - UserRole
- `api/Utilisateur/{id}` - Utilisateur

---

## 📝 Notes importantes

### Routes non documentées

Certaines routes peuvent ne pas apparaître dans cette documentation si :
- Elles utilisent des patterns de routage complexes
- Elles sont commentées dans le code
- Elles nécessitent une extraction manuelle

### Compléter la documentation

Pour compléter cette documentation :
1. Consulter Swagger UI : `https://localhost:7104/swagger`
2. Examiner les contrôleurs dans `Controllers/`
3. Utiliser le script `generate-routes-doc-v2.py` pour régénérer

### Mise à jour

Cette documentation peut être régénérée à tout moment en exécutant :
```bash
python3 generate-routes-doc-v2.py
```

---

## 🔗 Ressources supplémentaires

- **Swagger UI :** `https://localhost:7104/swagger`
- **Health Check :** `https://localhost:7104/health`
- **Métriques :** `https://localhost:7104/api/metrics`
- **Documentation API :** `API_DOCUMENTATION.md`

---

**Fin de la documentation**
