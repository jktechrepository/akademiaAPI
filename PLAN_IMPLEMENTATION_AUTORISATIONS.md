# 🔐 PLAN D'IMPLÉMENTATION DES AUTORISATIONS

**Date:** 11 Octobre 2025  
**Objectif:** Implémenter un système d'autorisation granulaire par rôles  
**Statut:** 🚀 **EN COURS**

---

## 📊 ÉTAT ACTUEL

### **Rôles existants (5):**
```
1. Super-Admin (ID: 1) - Accès total
2. Admin (ID: 2) - Gestion université  
3. Enseignant (ID: 3) - Gestion cours/notes
4. Etudiant (ID: 4) - Consultation limitée
5. Parent (ID: 5) - Consultation enfants
```

### **Rôles manquants à ajouter:**
```
6. Personnel (ID: 6) - Accès intermédiaire Admin/Enseignant
7. CP (ID: 7) - Représentant promotion (Étudiant+)
```

---

## 🎯 HIÉRARCHIE DES AUTORISATIONS

### **1. SUPER-ADMIN (Niveau 0)**
```
🔓 ACCÈS TOTAL
├── Toutes les universités
├── Tous les sites, facultés, départements
├── Gestion des rôles et utilisateurs
├── Configuration système
└── Statistiques globales
```

### **2. ADMIN (Niveau 1)**
```
🔒 ACCÈS LIMITÉ À SON UNIVERSITÉ
├── Son université uniquement
├── Sites de son université
├── Facultés et départements
├── Étudiants et enseignants
├── Gestion académique
└── Rapports universitaires
```

### **3. PERSONNEL (Niveau 2)**
```
🔒 ACCÈS LIMITÉ À SON SITE/FACULTÉ
├── Site/faculté assigné
├── Départements sous sa responsabilité
├── Étudiants de sa zone
├── Consultation rapports
└── Gestion administrative limitée
```

### **4. ENSEIGNANT (Niveau 3)**
```
🔒 ACCÈS LIMITÉ À SES COURS
├── Cours assignés uniquement
├── Étudiants de ses cours
├── Gestion notes et présences
├── Ressources pédagogiques
└── Consultation horaires
```

### **5. CP (Niveau 4)**
```
🔒 ACCÈS LIMITÉ À SA PROMOTION
├── Sa promotion uniquement
├── Étudiants de sa promotion
├── Consultation notes promotion
├── Communication avec promotion
└── Représentation étudiants
```

### **6. ÉTUDIANT (Niveau 5)**
```
🔒 ACCÈS TRÈS LIMITÉ
├── Ses informations personnelles
├── Ses notes et cours
├── Ses présences
├── Ressources de ses cours
└── Messages reçus
```

### **7. PARENT (Niveau 6)**
```
🔒 ACCÈS LIMITÉ AUX ENFANTS
├── Informations de ses enfants
├── Notes des enfants
├── Présences des enfants
└── Communication école
```

---

## 🏗️ ARCHITECTURE D'IMPLÉMENTATION

### **1. Middleware d'Autorisation**
```csharp
public class AuthorizationMiddleware
{
    // Vérification des permissions par endpoint
    // Filtrage des données selon le rôle
    // Logging des tentatives d'accès
}
```

### **2. Service d'Autorisation**
```csharp
public interface IAuthorizationService
{
    Task<bool> CanAccessAsync(int userId, string resource, string action);
    Task<IEnumerable<T>> FilterByScopeAsync<T>(IEnumerable<T> data, int userId);
    Task<bool> IsInScopeAsync(int userId, int targetId, string scope);
}
```

### **3. Attributs d'Autorisation**
```csharp
[Authorize(Roles = "Admin,Super-Admin")]
[RequireScope("University")] // Limite à l'université
[RequireScope("Site")]       // Limite au site
[RequireScope("Promotion")]  // Limite à la promotion
```

### **4. Filtrage des Données**
```csharp
// Dans les services
public async Task<IEnumerable<Etudiant>> GetEtudiantsAsync(int userId)
{
    var data = await _repository.GetAllAsync();
    return await _authService.FilterByScopeAsync(data, userId);
}
```

---

## 📋 MATRICE DES AUTORISATIONS

### **Gestion des Universités**
| Rôle | Créer | Lire | Modifier | Supprimer | Scope |
|------|-------|------|----------|-----------|-------|
| Super-Admin | ✅ | ✅ | ✅ | ✅ | Toutes |
| Admin | ❌ | ✅ | ❌ | ❌ | Sa seule |
| Personnel | ❌ | ✅ | ❌ | ❌ | Son site |
| Enseignant | ❌ | ❌ | ❌ | ❌ | - |
| CP | ❌ | ❌ | ❌ | ❌ | - |
| Etudiant | ❌ | ❌ | ❌ | ❌ | - |
| Parent | ❌ | ❌ | ❌ | ❌ | - |

### **Gestion des Étudiants**
| Rôle | Créer | Lire | Modifier | Supprimer | Scope |
|------|-------|------|----------|-----------|-------|
| Super-Admin | ✅ | ✅ | ✅ | ✅ | Tous |
| Admin | ✅ | ✅ | ✅ | ❌ | Son université |
| Personnel | ✅ | ✅ | ✅ | ❌ | Son site |
| Enseignant | ❌ | ✅ | ❌ | ❌ | Ses cours |
| CP | ❌ | ✅ | ❌ | ❌ | Sa promotion |
| Etudiant | ❌ | ✅ | ❌ | ❌ | Lui-même |
| Parent | ❌ | ✅ | ❌ | ❌ | Ses enfants |

### **Gestion des Notes**
| Rôle | Créer | Lire | Modifier | Supprimer | Scope |
|------|-------|------|----------|-----------|-------|
| Super-Admin | ✅ | ✅ | ✅ | ✅ | Toutes |
| Admin | ✅ | ✅ | ✅ | ❌ | Son université |
| Personnel | ❌ | ✅ | ❌ | ❌ | Son site |
| Enseignant | ✅ | ✅ | ✅ | ❌ | Ses cours |
| CP | ❌ | ✅ | ❌ | ❌ | Sa promotion |
| Etudiant | ❌ | ✅ | ❌ | ❌ | Les siennes |
| Parent | ❌ | ✅ | ❌ | ❌ | Ses enfants |

---

## 🚀 PLAN D'IMPLÉMENTATION

### **Phase 1: Préparation (30 min)**
1. ✅ Ajouter les rôles "Personnel" et "CP"
2. ✅ Créer la migration
3. ✅ Mettre à jour les seeds

### **Phase 2: Service d'Autorisation (45 min)**
1. ✅ Créer `IAuthorizationService`
2. ✅ Implémenter `AuthorizationService`
3. ✅ Logique de filtrage par scope

### **Phase 3: Middleware (30 min)**
1. ✅ Créer `AuthorizationMiddleware`
2. ✅ Intégrer dans le pipeline
3. ✅ Logging des accès

### **Phase 4: Protection des Endpoints (60 min)**
1. ✅ Ajouter les attributs `[Authorize]`
2. ✅ Implémenter le filtrage dans les services
3. ✅ Tester chaque endpoint

### **Phase 5: Tests et Validation (45 min)**
1. ✅ Tests unitaires
2. ✅ Tests d'intégration
3. ✅ Validation des scopes

---

## 🎯 ENDPOINTS À PROTÉGER

### **Critiques (Priorité 1):**
- `GET/POST/PUT/DELETE /api/Universite`
- `GET/POST/PUT/DELETE /api/Etudiant`
- `GET/POST/PUT/DELETE /api/Enseignant`
- `GET/POST/PUT/DELETE /api/Inscription`
- `GET/POST/PUT/DELETE /api/Role`

### **Important (Priorité 2):**
- `GET/POST/PUT/DELETE /api/Note`
- `GET/POST/PUT/DELETE /api/Cours`
- `GET/POST/PUT/DELETE /api/Presence`
- `GET/POST/PUT/DELETE /api/Frais`

### **Standard (Priorité 3):**
- `GET/POST/PUT/DELETE /api/Site`
- `GET/POST/PUT/DELETE /api/Faculte`
- `GET/POST/PUT/DELETE /api/Departement`
- `GET/POST/PUT/DELETE /api/Promotion`

---

## 🔧 IMPLÉMENTATION TECHNIQUE

### **1. Ajout des Nouveaux Rôles**
```sql
INSERT INTO Roles (IdRole, Nom, Statut, DateCreation) VALUES
(6, 'Personnel', 1, NOW()),
(7, 'CP', 1, NOW());
```

### **2. Service d'Autorisation**
```csharp
public class AuthorizationService : IAuthorizationService
{
    public async Task<bool> CanAccessAsync(int userId, string resource, string action)
    {
        var user = await GetUserWithRoleAsync(userId);
        return CheckPermission(user.Role.Nom, resource, action);
    }
    
    public async Task<IEnumerable<T>> FilterByScopeAsync<T>(IEnumerable<T> data, int userId)
    {
        var user = await GetUserWithScopeAsync(userId);
        return FilterDataByScope(data, user);
    }
}
```

### **3. Filtrage par Scope**
```csharp
// Exemple pour les étudiants
public async Task<IEnumerable<Etudiant>> GetFilteredEtudiantsAsync(int userId)
{
    var user = await _context.Utilisateurs
        .Include(u => u.Role)
        .Include(u => u.Universite)
        .FirstAsync(u => u.IdUtilisateur == userId);
    
    var query = _context.Etudiants.AsQueryable();
    
    switch (user.Role.Nom)
    {
        case "Super-Admin":
            return await query.ToListAsync();
            
        case "Admin":
            return await query
                .Where(e => e.Promotion.Faculte.Site.IdUniversite == user.IdUniversite)
                .ToListAsync();
                
        case "Personnel":
            // Filtrage par site assigné
            break;
            
        case "CP":
            // Filtrage par promotion
            break;
            
        default:
            return new List<Etudiant>();
    }
}
```

---

## 📊 MÉTRIQUES DE SÉCURITÉ

### **Avant implémentation:**
- ❌ Accès non contrôlé
- ❌ Pas de filtrage par scope
- ❌ Sécurité basique

### **Après implémentation:**
- ✅ Autorisation granulaire
- ✅ Filtrage automatique
- ✅ Audit des accès
- ✅ Sécurité renforcée

---

## 🎯 RÉSULTATS ATTENDUS

### **Sécurité:**
- ✅ 7 niveaux d'autorisation
- ✅ Filtrage automatique des données
- ✅ Protection de tous les endpoints
- ✅ Audit complet des accès

### **Performance:**
- ✅ Filtrage au niveau base de données
- ✅ Cache des permissions
- ✅ Optimisation des requêtes

### **Maintenabilité:**
- ✅ Code centralisé
- ✅ Configuration flexible
- ✅ Tests automatisés

---

**Prochaine étape:** Commencer par l'ajout des rôles manquants ! 🚀
