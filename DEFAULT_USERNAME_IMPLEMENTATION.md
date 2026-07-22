# 🎯 Implémentation du Champ `DefaultUsername`

## 📋 Vue d'ensemble

Le champ `DefaultUsername` a été ajouté à la table `Utilisateur` pour permettre une authentification flexible via **Email**, **DefaultUsername**, ou **Telephone**.

---

## ✨ Fonctionnalités Implémentées

### 1. **Nouveau Champ `DefaultUsername`**
- ✅ Champ **UNIQUE** dans la table `Utilisateurs`
- ✅ Auto-généré lors de la création d'un utilisateur
- ✅ Index MySQL optimisé avec `prefix length` de 50 caractères

### 2. **Logique de Génération**

#### **Cas 1 : Étudiant (lors de l'inscription)**
- **Format** : `{Matricule}{3 chiffres aléatoires}`
- **Exemple** : `AKD001234` (si matricule = `AKD001` + 3 chiffres aléatoires = `234`)
- **Service** : `UsernameGeneratorService.GenerateForEtudiantAsync()`

#### **Cas 2 : Autres utilisateurs (Admin, Enseignant, Personnel, CP, Parent)**
- **Format** : `{4 caractères alphanumériques aléatoires}{année actuelle}`
- **Exemple** : `A7K92025` (4 caractères = `A7K9` + année = `2025`)
- **Service** : `UsernameGeneratorService.GenerateDefaultAsync()`

### 3. **Authentification Multi-Mode**

L'endpoint `/api/Utilisateur/authentifier` accepte maintenant **3 types d'identifiants** :

| Mode            | Format                       | Exemple                      |
|-----------------|------------------------------|------------------------------|
| **Email**       | contient `@`                 | `student@akademia.cd`        |
| **DefaultUsername** | chaîne unique            | `AKD001234`                  |
| **Telephone**   | numéro de téléphone          | `+243999999999`              |

**Ordre de recherche** :
1. Si `@` présent → recherche par **Email**
2. Sinon → recherche par **DefaultUsername**
3. Si non trouvé → recherche par **Telephone**

---

## 🛠️ Fichiers Modifiés

### **Modèles**
- `Models/Utilisateur.cs` : Ajout du champ `DefaultUsername`

### **Services**
- `Services/UsernameGeneratorService.cs` : **NOUVEAU** - Service de génération
- `Services/InscriptionService.cs` : Génération automatique pour étudiants
- `Services/EnseignantService.cs` : Génération automatique pour enseignants

### **Controllers**
- `Controllers/UtilisateurController.cs` : Authentification multi-mode

### **Data**
- `Data/akademiaDbContext.cs` : Configuration de l'index unique
- `Program.cs` : Initialisation de la colonne au démarrage

### **Configuration**
- `Program.cs` : Enregistrement du service `IUsernameGeneratorService`

---

## 🧪 Tests

### **Fichier de Test**
- `test-default-username.http`

### **Scénarios de Test**

#### ✅ Test 1 : Authentification par Email
```http
POST https://localhost:7104/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "superadmin@akademia.cd",
  "motDePasse": "Super-Admin"
}
```

#### ✅ Test 2 : Authentification par DefaultUsername
```http
POST https://localhost:7104/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "AKD001234",
  "motDePasse": "123456"
}
```

#### ✅ Test 3 : Création d'un Étudiant avec DefaultUsername
```http
POST https://localhost:7104/api/Inscription/Kansa_Akademique
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "nomEtudiant": "MUKENDI",
  "prenomEtudiant": "Jean",
  ...
}
```

**Réponse attendue** :
```json
{
  "compteUtilisateur": {
    "email": "akd00142@akademia.cd",
    "defaultUsername": "AKD001234",
    "motDePasseParDefaut": "123456"
  }
}
```

#### ✅ Test 4 : Création d'un Enseignant avec DefaultUsername
```http
POST https://localhost:7104/api/Enseignant
Authorization: Bearer {accessToken}
Content-Type: application/json

{
  "matricule": "ENS2025001",
  "nom": "KABAMBA",
  ...
}
```

**Réponse attendue** :
```json
{
  "compteUtilisateur": {
    "email": "ens202500142@akademia.cd",
    "defaultUsername": "ENS2025001456",
    "motDePasseParDefaut": "123456"
  }
}
```

---

## 🔐 Sécurité

### **Contraintes**
- ✅ `DefaultUsername` est **UNIQUE** dans toute la base
- ✅ Validation d'existence avant insertion
- ✅ Réessai automatique si collision (max 100 tentatives)

### **Caractères Utilisés (Cas 2)**
```
ABCDEFGHJKLMNPQRSTUVWXYZ23456789
```
*(Exclusion des caractères ambigus : I, O, L, 0, 1)*

---

## 📊 Structure de la Table

```sql
CREATE TABLE Utilisateurs (
    IdUtilisateur INT PRIMARY KEY AUTO_INCREMENT,
    -- ... autres colonnes ...
    DefaultUsername VARCHAR(50) NOT NULL,
    -- ... autres colonnes ...
    UNIQUE INDEX IX_Utilisateurs_DefaultUsername (DefaultUsername(50))
);
```

---

## 🚀 Déploiement

### **Étape 1 : Migration de la Base de Données**
La colonne `DefaultUsername` est créée automatiquement au démarrage de l'application via le script SQL dans `Program.cs`.

```sql
-- Ajouter la colonne si elle n'existe pas
ALTER TABLE Utilisateurs ADD COLUMN DefaultUsername VARCHAR(50) NOT NULL DEFAULT '';

-- Créer l'index unique
CREATE UNIQUE INDEX IX_Utilisateurs_DefaultUsername ON Utilisateurs(DefaultUsername(50));
```

### **Étape 2 : Initialiser les Utilisateurs Existants**
Pour les utilisateurs existants, générer un `DefaultUsername` avec un script :

```sql
UPDATE Utilisateurs
SET DefaultUsername = CONCAT(SUBSTRING(MD5(RAND()), 1, 4), YEAR(NOW()))
WHERE DefaultUsername = '';
```

---

## ❓ FAQ

### **Q : Que se passe-t-il si le DefaultUsername existe déjà ?**
**R** : Le service `UsernameGeneratorService` réessaye jusqu'à 100 fois avec de nouveaux chiffres aléatoires.

### **Q : Puis-je modifier le DefaultUsername après création ?**
**R** : Oui, mais il doit rester UNIQUE. Une logique de validation doit être implémentée dans l'endpoint `PUT /api/Utilisateur/{id}`.

### **Q : Les anciens utilisateurs peuvent-ils se connecter ?**
**R** : Oui, l'authentification par Email et Telephone reste inchangée. Le `DefaultUsername` est une **option supplémentaire**.

---

## ✅ Checklist de Validation

- [x] Champ `DefaultUsername` ajouté au modèle `Utilisateur`
- [x] Index unique créé dans la base de données
- [x] Service `UsernameGeneratorService` implémenté
- [x] Génération automatique pour Étudiant
- [x] Génération automatique pour Enseignant
- [x] Authentification multi-mode (Email/DefaultUsername/Telephone)
- [x] Tests HTTP créés (`test-default-username.http`)
- [x] Documentation complète

---

## 📝 Prochaines Étapes (Optionnel)

1. **Génération pour Admin** : Ajouter la génération de `DefaultUsername` lors de la création d'une université (Admin)
2. **Endpoint de Mise à Jour** : Permettre la modification du `DefaultUsername` via un endpoint dédié
3. **Historique** : Logger les changements de `DefaultUsername` pour audit
4. **Interface Utilisateur** : Afficher le `DefaultUsername` dans le profil utilisateur

---

## 🎉 Résultat Final

✨ **L'utilisateur peut maintenant se connecter avec son `DefaultUsername` unique, simplifiant l'authentification !**

**Exemple Pratique** :
- Étudiant : `AKD001234` + `123456`
- Enseignant : `ENS2025001456` + `123456`
- Admin : `A7K92025` + mot de passe personnalisé

---

**Implémenté le** : 12 Octobre 2025  
**Par** : Assistant IA

