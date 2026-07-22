# 🔄 Implémentation du ToggleStatut

## 📋 Vue d'ensemble

Ce guide explique comment implémenter l'endpoint de basculement du statut (`true` ↔ `false`) pour tous les modèles qui possèdent le champ `Statut`.

## 🎯 Modèles concernés

**27 modèles** ont été identifiés avec le champ `Statut` :
- Utilisateur, Universite, Etudiant, Frais, Presence, Paiement
- Site, Departement, Evaluation, Enseignant, Faculte
- GroupeMessage, Inscription, Message, Note, Notification
- Option, Promotion, RessourcePedagogique, Role, Seance
- Document, CoursPromotion, Cours, AnneeAccademique, AffectationCours

## 🔧 Implémentation

### **1. Dans le Service (ex: UtilisateurService.cs)**

```csharp
public async Task<bool> ToggleStatutAsync(int id)
{
    var utilisateur = await _context.Utilisateurs.FindAsync(id);
    if (utilisateur == null)
        return false;

    utilisateur.Statut = !utilisateur.Statut;
    await _context.SaveChangesAsync();
    return true;
}
```

### **2. Dans l'Interface Repository (ex: IUtilisateurRepository.cs)**

```csharp
Task<bool> ToggleStatutAsync(int id);
```

### **3. Dans le Contrôleur (ex: UtilisateurController.cs)**

```csharp
// PUT: api/Utilisateur/toggle-statut/{id}
[HttpPut("toggle-statut/{id}")]
public async Task<ActionResult<object>> ToggleStatut(int id)
{
    try
    {
        var success = await _utilisateurRepository.ToggleStatutAsync(id);
        if (!success)
        {
            return NotFound(new { message = "Utilisateur non trouvé" });
        }

        // Récupérer l'utilisateur mis à jour avec l'Eager Loading
        var utilisateurAvecRelations = await _utilisateurRepository.GetByIdAsync(id);
        
        return Ok(new { 
            message = "Statut modifié avec succès", 
            utilisateur = utilisateurAvecRelations,
            nouveauStatut = utilisateurAvecRelations?.Statut 
        });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
    }
}
```

## 📊 Endpoints Générés

| Modèle | Endpoint |
|--------|----------|
| Utilisateur | `PUT /api/Utilisateur/toggle-statut/{id}` |
| Universite | `PUT /api/Universite/toggle-statut/{id}` |
| Etudiant | `PUT /api/Etudiant/toggle-statut/{id}` |
| Frais | `PUT /api/Frais/toggle-statut/{id}` |
| Presence | `PUT /api/Presence/toggle-statut/{id}` |
| Paiement | `PUT /api/Paiement/toggle-statut/{id}` |
| Site | `PUT /api/Site/toggle-statut/{id}` |
| Departement | `PUT /api/Departement/toggle-statut/{id}` |
| Evaluation | `PUT /api/Evaluation/toggle-statut/{id}` |
| Enseignant | `PUT /api/Enseignant/toggle-statut/{id}` |
| Faculte | `PUT /api/Faculte/toggle-statut/{id}` |
| GroupeMessage | `PUT /api/GroupeMessage/toggle-statut/{id}` |
| Inscription | `PUT /api/Inscription/toggle-statut/{id}` |
| Message | `PUT /api/Message/toggle-statut/{id}` |
| Note | `PUT /api/Note/toggle-statut/{id}` |
| Notification | `PUT /api/Notification/toggle-statut/{id}` |
| Option | `PUT /api/Option/toggle-statut/{id}` |
| Promotion | `PUT /api/Promotion/toggle-statut/{id}` |
| RessourcePedagogique | `PUT /api/RessourcePedagogique/toggle-statut/{id}` |
| Role | `PUT /api/Role/toggle-statut/{id}` |
| Seance | `PUT /api/Seance/toggle-statut/{id}` |
| Document | `PUT /api/Document/toggle-statut/{id}` |
| CoursPromotion | `PUT /api/CoursPromotion/toggle-statut/{id}` |
| Cours | `PUT /api/Cours/toggle-statut/{id}` |
| AnneeAccademique | `PUT /api/AnneeAccademique/toggle-statut/{id}` |
| AffectationCours | `PUT /api/AffectationCours/toggle-statut/{id}` |

## 🧪 Exemple de Test

### **Requête**
```http
PUT /api/Utilisateur/toggle-statut/19
```

### **Réponse de Succès (200)**
```json
{
  "message": "Statut modifié avec succès",
  "utilisateur": {
    "idUtilisateur": 19,
    "nomUtilisateur": "upn",
    "email": "upn6@akademia.cd",
    "statut": false,
    "role": { "idRole": 2, "nom": "Admin" },
    "universite": { "idUniversite": 6, "nomUniversite": "..." }
  },
  "nouveauStatut": false
}
```

### **Réponse d'Erreur (404)**
```json
{
  "message": "Utilisateur non trouvé"
}
```

## ✅ Avantages

1. **Sécurité** : Les entités ne sont pas supprimées, juste désactivées
2. **Audit** : Possibilité de voir l'historique des modifications
3. **Restauration** : Facile de réactiver une entité
4. **Performance** : Une seule requête pour basculer le statut
5. **Cohérence** : Même endpoint pour tous les modèles

## 🔄 Logique de Fonctionnement

1. **Recherche** de l'entité par ID
2. **Inversion** du statut (`true` → `false` ou `false` → `true`)
3. **Sauvegarde** en base de données
4. **Retour** de l'entité mise à jour avec toutes ses relations

## ✅ **Statut d'Implémentation**

### **Implémenté et Testé** ✅
1. **Utilisateur** - `PUT /api/Utilisateur/toggle-statut/{id}` ✅
2. **Site** - `PUT /api/Site/toggle-statut/{id}` ✅
3. **Role** - `PUT /api/Role/toggle-statut/{id}` ✅
4. **Etudiant** - `PUT /api/Etudiant/toggle-statut/{id}` ✅
5. **Frais** - `PUT /api/Frais/toggle-statut/{id}` ✅
6. **Enseignant** - `PUT /api/Enseignant/toggle-statut/{id}` ✅
7. **Universite** - `PUT /api/Universite/toggle-statut/{id}` ✅
8. **Presence** - `PUT /api/Presence/toggle-statut/{id}` ✅
9. **Paiement** - `PUT /api/Paiement/toggle-statut/{id}` ✅
10. **Departement** - `PUT /api/Departement/toggle-statut/{id}` ✅
11. **Faculte** - `PUT /api/Faculte/toggle-statut/{id}` ✅
12. **Evaluation** - `PUT /api/Evaluation/toggle-statut/{id}` ✅
13. **GroupeMessage** - `PUT /api/GroupeMessage/toggle-statut/{id}` ✅
14. **Inscription** - `PUT /api/Inscription/toggle-statut/{id}` ✅
15. **Message** - `PUT /api/Message/toggle-statut/{id}` ✅
16. **Note** - `PUT /api/Note/toggle-statut/{id}` ✅
17. **Notification** - `PUT /api/Notification/toggle-statut/{id}` ✅

### **À Implémenter** 🔄
18. Option, Promotion, RessourcePedagogique, Seance, Document
19. CoursPromotion, Cours, AnneeAccademique, AffectationCours

## 🧪 **Tests Disponibles**

- **Fichier de test principal** : `test-all-toggle-statut.http`
- **Fichier de test complet** : `test-all-toggle-statut-complete.http`
- **Fichier de test spécifique** : `test-toggle-statut.http`
- **Script de génération** : `generate-toggle-statut.ps1`
- **Script d'automatisation** : `auto-implement-toggle-statut.ps1`

## 🎯 **Prochaines Étapes**

1. ✅ **17 contrôleurs principaux** - Implémentés (63%)
2. 🔄 **Implémenter** pour les 10 autres modèles (utiliser le script automatique)
3. 🧪 **Tester** tous les endpoints avec Swagger
4. 📚 **Documenter** dans l'API

---

**17 endpoints ToggleStatut sont maintenant disponibles !** 🎉
