# 🚀 Guide de Test Rapide - 5 Minutes

**Temps estimé:** 5-10 minutes  
**Prérequis:** API lancée (`dotnet run`)  
**URL:** http://localhost:5004

---

## ⚡ TEST EN 5 ÉTAPES

### ✅ ÉTAPE 1 : Créer un étudiant (1 minute)

**IMPORTANT:** Notez la minute actuelle → **Minute: _____**

**Requête:**
```http
POST http://localhost:5004/api/Inscription/Kansa%20Akademique
Content-Type: application/json

{
  "type": "Inscription",
  "idSite": 1,
  "idPromotion": 1,
  "idAnneeAccademique": 1,
  "dateInscription": "2025-10-10T10:00:00",
  "statutInscription": "Confirmé",
  "nomEtudiant": "DEMO",
  "postnomEtudiant": "TEST",
  "prenomEtudiant": "Etudiant",
  "genreEtudiant": "M",
  "dateNaissanceEtudiant": "2005-01-01T00:00:00",
  "lieuNaissanceEtudiant": "Kinshasa",
  "nationaliteEtudiant": "Congolais",
  "provinceEtudiant": "Kinshasa",
  "villeEtudiant": "Kinshasa",
  "communeEtudiant": "Gombe",
  "quartierEtudiant": "Centre",
  "avenueEtudiant": "Test",
  "numeroEtudiant": "1",
  "nomCompletTuteur": "Parent Demo",
  "telephoneTuteur": "+243999999999"
}
```

**✅ CE QU'IL FAUT VÉRIFIER:**
```json
{
  "compteUtilisateur": {
    "email": "kakdte25gct__@akademia.cd",  // ← Noter cet email !
    "motDePasseParDefaut": "123456",
    "role": "Etudiant"
  }
}
```

📝 **EMAIL ÉTUDIANT CRÉÉ:** _______________________________

---

### ✅ ÉTAPE 2 : Se connecter avec le compte étudiant (30 secondes)

**Requête:**
```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "kakdte25gct__@akademia.cd",  // ← Votre email noté
  "motDePasse": "123456"
}
```

**✅ VÉRIFICATION CRITIQUE:**
```json
{
  "utilisateur": { ... },
  "doitChangerMotDePasse": true,  // ← CE FLAG DOIT ÊTRE LÀ !
  "message": "Vous devez changer votre mot de passe..."
}
```

✅ Flag présent ? ☐ **OUI** ☐ NON

---

### ✅ ÉTAPE 3 : Créer un enseignant (1 minute)

**IMPORTANT:** Notez à nouveau la minute → **Minute: _____**

**Requête:**
```http
POST http://localhost:5004/api/Enseignant
Content-Type: application/json

{
  "matricule": "ENSTEST01",
  "nom": "DEMO",
  "postnom": "PROF",
  "prenom": "Enseignant",
  "genre": "M",
  "dateNaissance": "1985-01-01T00:00:00",
  "telephoneEnseignant": "+243888888888",
  "specialite": "Test",
  "typeEngagement": "Visiteur",
  "idUniversite": 1,
  "province": "Kinshasa",
  "ville": "Kinshasa",
  "commune": "Gombe"
}
```

**✅ CE QU'IL FAUT VÉRIFIER:**
```json
{
  "compteUtilisateur": {
    "email": "enstest01__@akademia.cd",  // ← Noter cet email !
    "motDePasseParDefaut": "123456",
    "role": "Enseignant"
  }
}
```

📝 **EMAIL ENSEIGNANT CRÉÉ:** _______________________________

---

### ✅ ÉTAPE 4 : Se connecter avec le compte enseignant (30 secondes)

**Requête:**
```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "enstest01__@akademia.cd",  // ← Votre email noté
  "motDePasse": "123456"
}
```

**✅ VÉRIFICATION:**
```json
{
  "doitChangerMotDePasse": true  // ← FLAG PRÉSENT
}
```

✅ Flag présent ? ☐ **OUI** ☐ NON

---

### ✅ ÉTAPE 5 : Changer le mot de passe (1 minute)

**Pour l'étudiant:**
```http
POST http://localhost:5004/api/Utilisateur/changer_mot_de_passe
Content-Type: application/json

{
  "idUtilisateur": __,  // ← ID de votre utilisateur étudiant
  "ancienMotDePasse": "123456",
  "nouveauMotDePasse": "EtudiantSecure123",
  "confirmerNouveauMotDePasse": "EtudiantSecure123"
}
```

**Puis reconnectez-vous:**
```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "kakdte25gct__@akademia.cd",
  "motDePasse": "EtudiantSecure123"
}
```

**✅ VÉRIFICATION FINALE:**
- Connexion réussie ? ☐ OUI ☐ NON
- Flag `doitChangerMotDePasse` ABSENT ? ☐ **OUI** ☐ NON

---

## 📊 TABLEAU DE RÉSULTATS

Remplissez au fur et à mesure :

| Test | Email généré | Flag présent? | Changement OK? | Status |
|------|--------------|---------------|----------------|--------|
| Étudiant | _______________ | ☐ OUI ☐ NON | ☐ OUI ☐ NON | ☐ ✅ ☐ ❌ |
| Enseignant | _______________ | ☐ OUI ☐ NON | ☐ OUI ☐ NON | ☐ ✅ ☐ ❌ |

**Score:** _____ / 2 tests réussis

---

## 🎯 CE QUI DOIT FONCTIONNER

### ✅ Création étudiant
1. ✅ Inscription créée
2. ✅ `compteUtilisateur` présent dans la réponse
3. ✅ Email format: `{matricule}{minute}@akademia.cd`
4. ✅ Mot de passe: `123456`

### ✅ Première connexion
1. ✅ Authentification réussie
2. ✅ Flag `doitChangerMotDePasse: true` présent
3. ✅ Message d'avertissement présent

### ✅ Changement de mot de passe
1. ✅ Ancien mot de passe vérifié
2. ✅ Nouveau mot de passe accepté
3. ✅ Message de succès

### ✅ Reconnexion
1. ✅ Nouveau mot de passe fonctionne
2. ✅ Flag `doitChangerMotDePasse` ABSENT
3. ✅ Connexion normale

---

## 🛠️ OUTILS DE TEST

### Option 1 : Extension VS Code "REST Client"

1. Installer l'extension "REST Client"
2. Ouvrir `test-inscription-avec-compte-etudiant.http`
3. Cliquer sur "Send Request" au-dessus de chaque requête

### Option 2 : PowerShell automatique

```powershell
.\test-comptes-automatiques.ps1
```

### Option 3 : Postman/Insomnia

1. Importer les requêtes depuis les fichiers .http
2. Exécuter manuellement

### Option 4 : Swagger UI

1. Ouvrir http://localhost:5004/swagger
2. Tester via l'interface Swagger

---

## 📝 EXEMPLE COMPLET SIMPLIFIÉ

### 1️⃣ Créer un étudiant (MINUTE 42)

```
POST /api/Inscription/Kansa%20Akademique
→ Réponse: email = "kakdte25gct42@akademia.cd"
```

### 2️⃣ Se connecter

```
POST /api/Utilisateur/authentifier
Body: { "email": "kakdte25gct42@akademia.cd", "motDePasse": "123456" }
→ Réponse: { "doitChangerMotDePasse": true }
```

### 3️⃣ Changer le mot de passe

```
POST /api/Utilisateur/changer_mot_de_passe
Body: { "ancienMotDePasse": "123456", "nouveauMotDePasse": "Secure123" }
→ Réponse: { "message": "Mot de passe changé avec succès" }
```

### 4️⃣ Reconnecter

```
POST /api/Utilisateur/authentifier
Body: { "email": "kakdte25gct42@akademia.cd", "motDePasse": "Secure123" }
→ Réponse: { ... } (sans flag)
```

✅ **SUCCÈS !**

---

## ⚠️ EN CAS DE PROBLÈME

### L'API ne démarre pas

```bash
# Vérifier les erreurs
dotnet run

# Vérifier le port
netstat -ano | findstr :5004

# Relancer
dotnet build
dotnet run
```

### Erreur "Promotion non trouvée"

```http
# Créer une promotion
POST http://localhost:5004/api/Promotion
Content-Type: application/json

{
  "nomPromotion": "Test L1",
  "niveau": "Licence",
  "idFaculte": 1
}
```

### Erreur "Site non trouvé"

Créer les prérequis (voir GUIDE_TEST_COMPLET.md)

---

## 🎉 RÉSULTAT FINAL ATTENDU

Après tous les tests, vous devriez avoir :

✅ **2-3 utilisateurs** créés automatiquement  
✅ **Emails uniques** avec minute différente  
✅ **Flags** présents à la première connexion  
✅ **Flags retirés** après changement de mot de passe  
✅ **Authentification** normale après changement  

**Temps total:** ~5 minutes

---

**C'est parti pour les tests ! 🚀**

