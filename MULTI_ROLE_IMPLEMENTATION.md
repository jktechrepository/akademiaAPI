# 🔐 IMPLÉMENTATION DU SYSTÈME MULTI-RÔLE

**Date:** 2025-01-XX  
**Objectif:** Permettre à un utilisateur d'avoir plusieurs rôles simultanément  
**Statut:** ✅ **IMPLÉMENTÉ**

---

## 📋 **RÉSUMÉ**

Le système multi-rôle permet à un utilisateur d'avoir plusieurs rôles en même temps (par exemple : Enseignant + Admin, ou Etudiant + CP). Un seul rôle peut être marqué comme "rôle principal" pour la compatibilité avec l'ancien système.

---

## 🏗️ **ARCHITECTURE**

### **1. Modèle de données**

#### **Table `UtilisateurRoles` (nouvelle)**
Table de liaison many-to-many entre `Utilisateurs` et `Roles` :

```sql
- IdUtilisateurRole (PK, Auto-increment)
- IdUtilisateur (FK → Utilisateurs)
- IdRole (FK → Roles)
- EstRolePrincipal (BOOLEAN) - Un seul rôle principal par utilisateur
- DateAttribution (DATETIME)
- Statut (BOOLEAN) - Soft delete
```

#### **Modifications du modèle `Utilisateur`**
- ✅ Ajout de la collection `UtilisateurRoles` (navigation property)
- ✅ Ajout de la propriété calculée `Roles` (accès simplifié aux rôles actifs)
- ✅ Conservation de `IdRole` et `Role` pour la compatibilité avec l'ancien système

---

## 🔧 **COMPOSANTS CRÉÉS**

### **1. Modèle `UtilisateurRole`**
📁 `Models/UtilisateurRole.cs`
- Table de liaison avec toutes les propriétés nécessaires
- Support du rôle principal et du soft delete

### **2. Service `UtilisateurRoleService`**
📁 `Services/UtilisateurRoleService.cs`  
📁 `Services/Repositories/IUtilisateurRoleRepository.cs`

**Méthodes principales :**
- `GetRolesByUtilisateurIdAsync()` - Récupère tous les rôles d'un utilisateur
- `GetRolePrincipalAsync()` - Récupère le rôle principal
- `HasRoleAsync()` - Vérifie si un utilisateur a un rôle
- `AddRoleToUtilisateurAsync()` - Ajoute un rôle à un utilisateur
- `RemoveRoleFromUtilisateurAsync()` - Retire un rôle (soft delete)
- `SetRolePrincipalAsync()` - Définit un rôle comme principal
- `GetUtilisateursByRoleIdAsync()` - Récupère tous les utilisateurs ayant un rôle

### **3. Contrôleur `UtilisateurRoleController`**
📁 `Controllers/UtilisateurRoleController.cs`

**Endpoints :**
- `GET /api/UtilisateurRole/utilisateur/{id}` - Liste des rôles d'un utilisateur
- `GET /api/UtilisateurRole/utilisateur/{id}/principal` - Rôle principal
- `GET /api/UtilisateurRole/utilisateur/{id}/role/{roleId}` - Vérifier un rôle
- `POST /api/UtilisateurRole` - Ajouter un rôle (Admin/Super-Admin)
- `DELETE /api/UtilisateurRole/utilisateur/{id}/role/{roleId}` - Retirer un rôle (Admin/Super-Admin)
- `PUT /api/UtilisateurRole/utilisateur/{id}/role/{roleId}/principal` - Définir rôle principal (Admin/Super-Admin)
- `GET /api/UtilisateurRole/role/{roleId}/utilisateurs` - Liste des utilisateurs ayant un rôle

### **4. Mise à jour du `JwtService`**
📁 `Services/JwtService.cs`

**Modifications :**
- ✅ Injection du service `IUtilisateurRoleRepository`
- ✅ Récupération de tous les rôles de l'utilisateur lors de la génération du token
- ✅ Ajout de tous les rôles dans les claims JWT :
  - `ClaimTypes.Role` - Tous les rôles (pour compatibilité ASP.NET Core)
  - `RoleIds` - Liste des IDs de rôles (séparés par virgules)
  - `RoleNames` - Liste des noms de rôles (séparés par virgules)
  - `RoleName` - Rôle principal (compatibilité)
- ✅ Nouvelle méthode `GetUserRolesFromToken()` - Récupère tous les rôles depuis un token

### **5. Configuration du `DbContext`**
📁 `Data/akademiaDbContext.cs`

**Ajouts :**
- ✅ `DbSet<UtilisateurRole>`
- ✅ Configuration de la relation many-to-many
- ✅ Contrainte d'unicité : un utilisateur ne peut avoir qu'un seul rôle principal
- ✅ Index pour améliorer les performances

---

## 🗄️ **SCRIPT SQL POUR PRODUCTION**

📁 `Scripts/create_table_utilisateur_roles.sql`

**Fonctionnalités :**
- ✅ Création idempotente de la table `UtilisateurRoles`
- ✅ Migration automatique des rôles existants depuis `Utilisateurs.IdRole`
- ✅ Création de triggers pour garantir un seul rôle principal par utilisateur
- ✅ Index et contraintes pour les performances et l'intégrité

**Exécution :**
```bash
mysql -u root -p AkademiaDB < Scripts/create_table_utilisateur_roles.sql
```

---

## 🔄 **MIGRATION DES DONNÉES**

Le script SQL migre automatiquement les rôles existants :
- Tous les utilisateurs actifs avec un `IdRole` sont migrés vers `UtilisateurRoles`
- Le rôle existant est marqué comme `EstRolePrincipal = 1`
- La date d'attribution est définie à `DateCreation` de l'utilisateur

---

## 🔐 **COMPATIBILITÉ**

### **Ancien système (mono-rôle)**
- ✅ `Utilisateur.IdRole` est conservé
- ✅ `Utilisateur.Role` fonctionne toujours
- ✅ Les tokens JWT incluent toujours `IdRole` et `RoleName` (rôle principal)
- ✅ Les endpoints existants continuent de fonctionner

### **Nouveau système (multi-rôle)**
- ✅ Les utilisateurs peuvent avoir plusieurs rôles
- ✅ Un seul rôle principal est défini
- ✅ Les tokens JWT incluent tous les rôles
- ✅ Les autorisations peuvent vérifier plusieurs rôles

---

## 📝 **UTILISATION**

### **Ajouter un rôle à un utilisateur**
```http
POST /api/UtilisateurRole
Authorization: Bearer {token}
Content-Type: application/json

{
  "idUtilisateur": 1,
  "idRole": 3,
  "estRolePrincipal": false
}
```

### **Récupérer les rôles d'un utilisateur**
```http
GET /api/UtilisateurRole/utilisateur/1
Authorization: Bearer {token}
```

### **Définir un rôle comme principal**
```http
PUT /api/UtilisateurRole/utilisateur/1/role/3/principal
Authorization: Bearer {token}
```

### **Vérifier les rôles dans le code**
```csharp
// Dans un contrôleur
var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value);
if (roles.Contains("Admin") || roles.Contains("Super-Admin"))
{
    // Autoriser l'accès
}
```

---

## ⚠️ **POINTS D'ATTENTION**

1. **Rôle principal unique** : Un utilisateur ne peut avoir qu'un seul rôle principal. Si vous définissez un nouveau rôle comme principal, l'ancien est automatiquement désactivé.

2. **Soft delete** : La suppression d'un rôle est un soft delete (`Statut = false`). Le rôle peut être réactivé plus tard.

3. **Migration automatique** : Le script SQL migre automatiquement les rôles existants. Vérifiez les résultats après l'exécution.

4. **Performance** : Les requêtes utilisent des index pour optimiser les performances. La table `UtilisateurRoles` est indexée sur `(IdUtilisateur, Statut)` et `IdRole`.

5. **JWT** : Les tokens JWT incluent tous les rôles. Si un utilisateur change de rôles, il doit se reconnecter pour obtenir un nouveau token.

---

## 🚀 **PROCHAINES ÉTAPES (OPTIONNEL)**

1. **Mise à jour du système d'autorisation** : Adapter `AuthorizationService` pour vérifier plusieurs rôles
2. **Interface d'administration** : Créer une interface pour gérer les rôles utilisateur
3. **Audit** : Ajouter un système de logs pour tracer les changements de rôles
4. **Notifications** : Notifier les utilisateurs lorsqu'ils reçoivent un nouveau rôle

---

## 📚 **DOCUMENTATION TECHNIQUE**

### **Relations EF Core**
```csharp
Utilisateur (1) ←→ (N) UtilisateurRole (N) ←→ (1) Role
```

### **Contraintes de base de données**
- Un utilisateur ne peut avoir qu'un seul rôle principal (`EstRolePrincipal = 1`)
- Un utilisateur ne peut avoir qu'une seule fois le même rôle (contrainte unique sur `IdUtilisateur, IdRole`)
- Suppression en cascade des rôles si l'utilisateur est supprimé
- Restriction de suppression si le rôle est utilisé

---

## ✅ **VALIDATION**

- [x] Modèle `UtilisateurRole` créé
- [x] Service `UtilisateurRoleService` implémenté
- [x] Contrôleur `UtilisateurRoleController` créé
- [x] `JwtService` mis à jour pour inclure tous les rôles
- [x] `DbContext` configuré avec les relations
- [x] Script SQL créé pour la production
- [x] Migration des données existantes
- [x] Compatibilité avec l'ancien système maintenue

---

**🎉 Le système multi-rôle est maintenant opérationnel !**

