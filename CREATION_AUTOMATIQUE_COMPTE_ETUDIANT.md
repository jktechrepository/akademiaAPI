# 🎓 Création Automatique de Compte Utilisateur pour les Étudiants

## 📋 Vue d'ensemble

Cette fonctionnalité crée **automatiquement** un compte utilisateur avec le rôle "Etudiant" lors de l'inscription d'un nouvel étudiant. Cette logique suit **exactement le même pattern** que la création automatique d'un compte "Admin" lors de la création d'une université.

---

## 🎯 Objectif

Lorsqu'un nouvel étudiant est inscrit dans le système, il reçoit automatiquement un compte utilisateur qui lui permet de :
- 🔐 Se connecter à l'application
- 📊 Consulter ses notes
- 📅 Voir son emploi du temps
- 💰 Consulter ses paiements
- 📧 Recevoir des notifications
- 💬 Utiliser la messagerie

---

## ⚙️ Fonctionnement

### 1. Déclenchement

La création du compte utilisateur est déclenchée **automatiquement** lors de :
- ✅ Une **nouvelle inscription** (Type = "Inscription")
- ❌ **PAS** lors d'une réinscription (Type = "Réinscription")

### 2. Processus de création

```
┌─────────────────────────────────────────────────────────────┐
│ 1. Création de l'inscription                                │
│    ↓                                                         │
│ 2. Création de l'étudiant (si nouveau)                      │
│    ↓                                                         │
│ 3. Génération du matricule                                  │
│    ↓                                                         │
│ 4. Création automatique du compte utilisateur Etudiant      │
│    ↓                                                         │
│ 5. Retour des informations complètes (inscription + compte) │
└─────────────────────────────────────────────────────────────┘
```

### 3. Informations du compte créé

| Champ | Source | Exemple |
|-------|--------|---------|
| **Email** | `{matricule}@akademia.cd` | `kakmj25gcv@akademia.cd` |
| **Mot de passe** | Le matricule lui-même | `KAKMJ25GCV` |
| **Rôle** | "Etudiant" (IdRole = 4) | Etudiant |
| **Téléphone** | Téléphone du tuteur | `+243812345678` |
| **Nom** | Nom de l'étudiant | `MUKENDI` |
| **PostNom** | PostNom de l'étudiant | `KABONGO` |
| **Prénom** | Prénom de l'étudiant | `Jean` |
| **Date naissance** | Date de naissance de l'étudiant | `2005-03-15` |
| **Genre** | Genre de l'étudiant | `M` |
| **Adresse** | Adresse complète de l'étudiant | Province, Ville, Commune, etc. |
| **IdUniversite** | Via le site d'inscription | `1` |

---

## 📝 Code implémenté

### Modifications apportées

#### 1. Modèle `InscriptionResult.cs`

```csharp
public class InscriptionResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public int? IdInscription { get; set; }
    public int? IdEtudiant { get; set; }
    public int? IdTuteur { get; set; }
    public Inscription Inscription { get; set; }
    
    // ✨ NOUVEAU : Informations du compte utilisateur créé
    public UtilisateurInfo? CompteUtilisateur { get; set; }
}

public class UtilisateurInfo
{
    public int IdUtilisateur { get; set; }
    public string Email { get; set; }
    public string Telephone { get; set; }
    public string MotDePasseParDefaut { get; set; }
    public string NomComplet { get; set; }
    public string Role { get; set; }
}
```

#### 2. Service `InscriptionService.cs`

**Méthode privée ajoutée :**

```csharp
private async Task<UtilisateurInfo?> CreateDefaultEtudiantUserAsync(Etudiant etudiant, int idSite)
{
    // 1. Récupérer ou créer le rôle "Etudiant"
    var etudiantRole = await _context.Roles.FirstOrDefaultAsync(r => r.Nom == "Etudiant");
    if (etudiantRole == null)
    {
        etudiantRole = new Role { Nom = "Etudiant", DateCreation = DateTime.Now };
        _context.Roles.Add(etudiantRole);
        await _context.SaveChangesAsync();
    }

    // 2. Récupérer l'IdUniversite via le Site
    var site = await _context.Sites
        .Include(s => s.Universite)
        .FirstOrDefaultAsync(s => s.IdSite == idSite);
    
    // 3. Générer l'email et le mot de passe
    string email = $"{etudiant.Matricule?.ToLower()}@akademia.cd";
    string motDePasseParDefaut = etudiant.Matricule ?? "Etudiant123";
    
    // 4. Créer l'utilisateur
    var etudiantUser = new Utilisateur
    {
        ReferenceUtilisateur = Guid.NewGuid(),
        NomUtilisateur = etudiant.Nom,
        PostNomUtilisateur = etudiant.Postnom,
        PrenomUtilisateur = etudiant.Prenom,
        Email = email,
        Telephone = etudiant.TelephoneTuteur ?? "",
        MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(motDePasseParDefaut),
        Statut = true,
        IdRole = etudiantRole.IdRole,
        IdUniversite = site.IdUniversite.Value,
        // ... autres champs (adresse, photo, etc.)
    };

    _context.Utilisateurs.Add(etudiantUser);
    await _context.SaveChangesAsync();
    
    // 5. Retourner les informations
    return new UtilisateurInfo { ... };
}
```

**Appel dans `CreateInscriptionAsync()` :**

```csharp
// Après la création de l'étudiant
_context.Etudiants.Add(nouvelEtudiant);
await _context.SaveChangesAsync();
newIdEtudiant = nouvelEtudiant.IdEtudiant;

// ✨ NOUVEAU : Créer automatiquement le compte utilisateur
var utilisateurInfo = await CreateDefaultEtudiantUserAsync(nouvelEtudiant, inscriptionDto.IdSite);
result.CompteUtilisateur = utilisateurInfo;
```

---

## 📨 Format de la réponse API

### Exemple de réponse réussie

```json
{
  "success": true,
  "message": "Inscription effectuée avec succès.",
  "idInscription": 12,
  "idEtudiant": 45,
  "inscription": {
    "idInscription": 12,
    "type": "Inscription",
    "idEtudiant": 45,
    "idSite": 1,
    "idPromotion": 3,
    "dateInscription": "2025-10-10T10:00:00",
    "statutInscription": "Confirmé",
    "etudiant": {
      "idEtudiant": 45,
      "matricule": "KAKMJ25GCV",
      "nomComplet": "Jean MUKENDI KABONGO",
      "genre": "M",
      "dateNaissance": "2005-03-15T00:00:00"
    }
  },
  "compteUtilisateur": {
    "idUtilisateur": 78,
    "email": "kakmj25gcv@akademia.cd",
    "telephone": "+243812345678",
    "motDePasseParDefaut": "KAKMJ25GCV",
    "nomComplet": "Jean MUKENDI KABONGO",
    "role": "Etudiant"
  }
}
```

### Champs du compte utilisateur

| Champ | Type | Description |
|-------|------|-------------|
| `idUtilisateur` | `int` | ID unique de l'utilisateur créé |
| `email` | `string` | Email généré : `{matricule}@akademia.cd` |
| `telephone` | `string` | Téléphone du tuteur |
| `motDePasseParDefaut` | `string` | Mot de passe par défaut (le matricule) |
| `nomComplet` | `string` | Nom complet formaté |
| `role` | `string` | "Etudiant" |

---

## 🔐 Authentification

### Première connexion

L'étudiant peut se connecter immédiatement après son inscription avec :

**Endpoint :** `POST /api/Utilisateur/authentifier`

```json
{
  "emailOuTelephone": "kakmj25gcv@akademia.cd",
  "motDePasse": "KAKMJ25GCV"
}
```

### Changement de mot de passe

L'étudiant **doit** changer son mot de passe après la première connexion :

**Endpoint :** `POST /api/Utilisateur/changer_mot_de_passe`

```json
{
  "idUtilisateur": 78,
  "ancienMotDePasse": "KAKMJ25GCV",
  "nouveauMotDePasse": "MonNouveauMotDePasse123",
  "confirmerNouveauMotDePasse": "MonNouveauMotDePasse123"
}
```

---

## ⚠️ Cas particuliers

### 1. Réinscription

Lors d'une **réinscription** (étudiant existant), **aucun nouveau compte n'est créé**.

```json
{
  "type": "Réinscription",
  "idEtudiantExistant": 45,
  // ... autres champs
}
```

**Réponse :**
```json
{
  "success": true,
  "message": "Réinscription effectuée avec succès.",
  "compteUtilisateur": null  // ← Pas de compte créé
}
```

### 2. Erreur lors de la création du compte

Si la création du compte utilisateur échoue, **l'inscription continue quand même**.

```json
{
  "success": true,
  "message": "Inscription effectuée avec succès.",
  "compteUtilisateur": null  // ← Compte non créé mais inscription OK
}
```

L'erreur est loguée dans la console mais n'affecte pas l'inscription.

### 3. Rôle "Etudiant" manquant

Si le rôle "Etudiant" n'existe pas dans la base de données, il est **créé automatiquement**.

### 4. Site sans université

Si le site n'est pas associé à une université, la création du compte échoue (silencieusement).

---

## 🔍 Validation et sécurité

### Mot de passe

- ✅ **Hashé avec BCrypt** (10 rounds)
- ✅ **Unique** par étudiant (basé sur le matricule)
- ⚠️ **Simple par défaut** → L'étudiant doit le changer

### Email

- ✅ **Unique** par étudiant (basé sur le matricule unique)
- ✅ **Format valide** : `{matricule}@akademia.cd`
- ✅ **Automatiquement en minuscules**

### Unicité

- ✅ Le matricule est **unique** par étudiant
- ✅ L'email est donc **unique** par étudiant
- ✅ Pas de risque de doublon

---

## 📊 Diagramme de flux

```
┌──────────────────────────────────────────────────────────────┐
│                   POST /api/Inscription                       │
└────────────────────────────┬─────────────────────────────────┘
                             │
                             ▼
           ┌─────────────────────────────────┐
           │ Validation des données          │
           └────────────────┬────────────────┘
                            │
                            ▼
           ┌────────────────────────────────────┐
           │ Type = "Inscription" ?              │
           │ (Nouvel étudiant)                   │
           └────────┬──────────────┬─────────────┘
                    │              │
                 OUI│              │NON (Réinscription)
                    │              │
                    ▼              ▼
    ┌──────────────────────┐   ┌──────────────────────┐
    │ Créer étudiant       │   │ Mettre à jour        │
    │ + Générer matricule  │   │ étudiant existant    │
    └──────┬───────────────┘   └──────┬───────────────┘
           │                          │
           ▼                          │
    ┌──────────────────────┐          │
    │ CreateDefaultEtudiant│          │
    │ UserAsync()          │          │
    └──────┬───────────────┘          │
           │                          │
           ├──────────────────────────┘
           │
           ▼
    ┌──────────────────────┐
    │ Créer inscription    │
    └──────┬───────────────┘
           │
           ▼
    ┌──────────────────────────────────────┐
    │ Retour InscriptionResult             │
    │ + CompteUtilisateur (si créé)        │
    └──────────────────────────────────────┘
```

---

## 🧪 Tests

### Fichier de test fourni

Un fichier complet de tests est disponible : **`test-inscription-avec-compte-etudiant.http`**

Ce fichier contient :
1. ✅ Création d'inscription (nouvel étudiant)
2. ✅ Test de connexion avec le compte créé
3. ✅ Vérification de l'utilisateur créé
4. ✅ Création d'un deuxième étudiant
5. ✅ Test de réinscription (pas de nouveau compte)
6. ✅ Changement de mot de passe
7. ✅ Reconnexion avec le nouveau mot de passe

### Commandes de test

```bash
# 1. Lancer l'API
cd AkademiaAPI
dotnet run

# 2. Exécuter les tests HTTP (dans VS Code avec REST Client)
# Ouvrir : test-inscription-avec-compte-etudiant.http
# Exécuter chaque requête une par une
```

---

## 🎓 Comparaison avec la création d'une Université

| Aspect | Université → Admin | Inscription → Etudiant |
|--------|-------------------|------------------------|
| **Déclencheur** | Création université | Nouvelle inscription |
| **Rôle créé** | Admin | Etudiant |
| **Email** | `{nomUniversite}{IdUniversite}@akademia.cd` | `{matricule}@akademia.cd` |
| **Mot de passe** | "Admin" | Le matricule |
| **Téléphone** | Téléphone université | Téléphone tuteur |
| **Association** | `IdUniversite` | `IdUniversite` (via site) |
| **Retour info** | Dans réponse POST | Dans réponse POST |

**Conclusion :** Les deux fonctionnalités suivent **exactement la même logique** ! 🎯

---

## 📈 Impact

### Avantages

✅ **Automatisation complète** - Aucune action manuelle requise  
✅ **Cohérence** - Même logique que pour les universités  
✅ **Sécurité** - Mot de passe hashé avec BCrypt  
✅ **Traçabilité** - Création loguée dans la console  
✅ **Robustesse** - Erreur de création n'affecte pas l'inscription  
✅ **Simplicité** - Email et mot de passe faciles à communiquer  

### Inconvénients potentiels

⚠️ **Mot de passe simple** - L'étudiant doit le changer (à enforcer)  
⚠️ **Email fictif** - Pas un vrai email de l'étudiant  
⚠️ **Pas de notification** - L'étudiant doit être informé manuellement  

### Améliorations futures suggérées

1. 🔒 **Forcer le changement de mot de passe** à la première connexion
2. 📧 **Envoyer un email de bienvenue** avec les identifiants
3. 📱 **SMS avec les identifiants** au téléphone du tuteur
4. 🔐 **Politique de mot de passe renforcée** (8+ caractères, complexité)
5. 📊 **Dashboard de suivi** des comptes créés

---

## 🛠️ Maintenance

### Logs

La création du compte est loguée dans la console :

```
Utilisateur Etudiant créé pour 'Jean MUKENDI KABONGO' - Email: kakmj25gcv@akademia.cd, Mot de passe: KAKMJ25GCV
```

### Erreurs possibles

| Erreur | Cause | Solution |
|--------|-------|----------|
| Rôle "Etudiant" non trouvé | Rôle absent en BDD | Créé automatiquement |
| Site sans université | `IdUniversite` null | Vérifier configuration site |
| Email dupliqué | Matricule dupliqué | Vérifier génération matricule |
| Erreur BCrypt | Problème librairie | Vérifier dépendances |

### Monitoring

```sql
-- Compter les étudiants avec compte utilisateur
SELECT 
    COUNT(DISTINCT e.IdEtudiant) as TotalEtudiants,
    COUNT(DISTINCT u.IdUtilisateur) as TotalComptes,
    COUNT(DISTINCT u.IdUtilisateur) * 100.0 / COUNT(DISTINCT e.IdEtudiant) as TauxCouverture
FROM Etudiants e
LEFT JOIN Utilisateurs u ON u.Email LIKE CONCAT(e.Matricule, '@akademia.cd')
WHERE e.Statut = 1;
```

---

## 📞 Support

Pour toute question concernant cette fonctionnalité :

1. Consulter ce document
2. Consulter `ANALYSE_COMPLETE_PROJET.md`
3. Examiner le code dans `InscriptionService.cs`
4. Tester avec `test-inscription-avec-compte-etudiant.http`

---

**Date de création :** 10 Octobre 2025  
**Version :** 1.0  
**Auteur :** Équipe de développement AkademiaAPI

---

*Cette fonctionnalité a été implémentée en suivant exactement la logique de création automatique d'un compte Admin lors de la création d'une Université.*

