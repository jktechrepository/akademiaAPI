# 🆔 Matricule Optionnel - Résumé Rapide

## ✨ Nouveauté

Le matricule est maintenant **OPTIONNEL** !

- ✅ **Si NON fourni** → Le système le génère automatiquement
- ✅ **Si fourni** → Le système utilise le matricule fourni

---

## 🎯 Pourquoi ?

Pour permettre aux **établissements existants** de garder leurs propres matricules lors de l'intégration dans Akademia.

---

## 📝 Utilisation

### Étudiants (Inscription)

#### Sans matricule (Auto-généré)
```json
{
  "nomEtudiant": "Kalambayi",
  "prenomEtudiant": "Jonathan",
  ...
  // ⚠️ Pas de "matriculeEtudiant"
}
```
**→ Résultat:** `ISTKJ25GMK` (généré)

#### Avec matricule (Fourni)
```json
{
  "matriculeEtudiant": "UNIKIN-2024-042",
  "nomEtudiant": "Kalambayi",
  ...
}
```
**→ Résultat:** `UNIKIN-2024-042` (conservé)

---

### Enseignants

#### Sans matricule (Auto-généré)
```json
{
  "nomEnseignant": "Kabongo",
  "prenomEnseignant": "Jean",
  ...
  // ⚠️ Pas de "matricule"
}
```
**→ Résultat:** `ENSKJ25001` (généré avec séquence)

#### Avec matricule (Fourni)
```json
{
  "matricule": "PROF-UNIKIN-2020-042",
  "nomEnseignant": "Kabongo",
  ...
}
```
**→ Résultat:** `PROF-UNIKIN-2020-042` (conservé)

---

## 🔧 Modifications Apportées

### 1. `InscriptionController.cs`
```csharp
// Ligne 112-117
if (string.IsNullOrWhiteSpace(inscriptionDto.MatriculeEtudiant))
{
    inscriptionDto.MatriculeEtudiant = _inscriptionRepository.GenerateMatriculeEtudiant(...);
}
```

### 2. `EnseignantController.cs`
```csharp
// Ligne 99-105
if (string.IsNullOrWhiteSpace(enseignant.Matricule))
{
    enseignant.Matricule = await GenerateMatriculeEnseignantAsync(enseignant);
}

// Nouvelle méthode (Ligne 207-245)
private async Task<string> GenerateMatriculeEnseignantAsync(Enseignant enseignant)
{
    // Format: ENS{Initiales}{Année}{Séquence}
    // Exemple: ENSKJ25001
}
```

---

## 📊 Formats de Matricule

### Auto-générés

| Type | Format | Exemple |
|------|--------|---------|
| Étudiant | `{Site3}{Init2}{An2}{Loc3}` | `ISTKJ25GMK` |
| Enseignant | `ENS{Init2}{An2}{Seq3}` | `ENSKJ25001` |

### Personnalisés (Exemples)

| Format | Exemple |
|--------|---------|
| UNIKIN | `UNIKIN-2024-INFO-042` |
| UNILU | `UNILU/2024/1234` |
| ISP | `ISP24INFO0056` |
| Autre | **N'importe quel format** |

---

## ✅ Avantages

1. **Flexibilité** : Nouveaux OU existants
2. **Pas de migration forcée** : Établissements gardent leur système
3. **Unicité garantie** : Séquence pour enseignants
4. **Tous formats acceptés** : Aucune limitation

---

## ⚠️ À Faire

### Critique
```sql
-- Ajouter contrainte UNIQUE en base
ALTER TABLE Etudiants 
ADD CONSTRAINT UK_Matricule_Etudiant UNIQUE (Matricule);

ALTER TABLE Enseignants 
ADD CONSTRAINT UK_Matricule_Enseignant UNIQUE (Matricule);
```

### Recommandé
- Ajouter validation d'unicité côté API
- Implémenter séquence pour étudiants (comme enseignants)

---

## 🧪 Tests

Fichier de tests créé : `test-matricule-optionnel.http`

**Scénarios testés :**
- ✅ Étudiant sans matricule
- ✅ Étudiant avec matricule
- ✅ Enseignant sans matricule
- ✅ Enseignant avec matricule
- ✅ Unicité (enseignants)

---

## 📚 Documentation Complète

Consultez `MATRICULE_OPTIONNEL_DOCUMENTATION.md` pour :
- Explications détaillées
- Flux de traitement
- Exemples d'utilisation réelle
- Recommandations d'amélioration

---

**Mission accomplie !** 🎉

Le système est maintenant flexible et adapté aux besoins de tous les types d'établissements.

---

*13 Octobre 2025 - Akademia Platform*

