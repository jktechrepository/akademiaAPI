# 🧪 Guide de Test Complet - Création Automatique de Comptes

**Date:** 10 Octobre 2025  
**API URL:** http://localhost:5004  
**Status API:** 🟢 En cours d'exécution

---

## 📋 CHECKLIST DE PRÉ-TEST

Avant de commencer les tests, assurez-vous que :

- [x] ✅ API compilée sans erreur
- [x] ✅ API lancée (http://localhost:5004)
- [x] ✅ Migration appliquée (champ DoitChangerMotDePasse)
- [ ] 🔲 Base de données accessible
- [ ] 🔲 Au moins une université existe
- [ ] 🔲 Au moins un site existe
- [ ] 🔲 Au moins une promotion existe
- [ ] 🔲 Au moins une année académique existe

---

## 🔧 PRÉREQUIS - Vérifier les données de base

### Étape 1 : Vérifier qu'une université existe

```http
GET http://localhost:5004/api/Universite
```

**Si aucune université :**
```http
POST http://localhost:5004/api/Universite
Content-Type: application/json

{
  "nomUniversite": "Kansa Akademique",
  "description": "Université de test",
  "telephone": "+243999999999",
  "emailContact": "contact@kansa.cd"
}
```

✅ **Résultat attendu :** Université créée + Compte Admin créé automatiquement

### Étape 2 : Vérifier qu'un site existe

```http
GET http://localhost:5004/api/Site
```

**Si aucun site :**
```http
POST http://localhost:5004/api/Site
Content-Type: application/json

{
  "nom": "Campus Principal",
  "type": "Campus",
  "idUniversite": 1,
  "province": "Kinshasa",
  "ville": "Kinshasa",
  "commune": "Gombe"
}
```

### Étape 3 : Vérifier qu'une faculté existe

```http
GET http://localhost:5004/api/Faculte
```

**Si aucune faculté :**
```http
POST http://localhost:5004/api/Faculte
Content-Type: application/json

{
  "nomFaculte": "Faculté des Sciences",
  "idSite": 1
}
```

### Étape 4 : Vérifier qu'une promotion existe

```http
GET http://localhost:5004/api/Promotion
```

**Si aucune promotion :**
```http
POST http://localhost:5004/api/Promotion
Content-Type: application/json

{
  "nomPromotion": "L1 Informatique",
  "niveau": "Licence",
  "idFaculte": 1
}
```

### Étape 5 : Vérifier qu'une année académique existe

```http
GET http://localhost:5004/api/AnneeAccademique
```

**Si aucune année :**
```http
POST http://localhost:5004/api/AnneeAccademique
Content-Type: application/json

{
  "libelleAnneeAccademique": "2025-2026",
  "dateDebut": "2025-09-01T00:00:00",
  "dateFin": "2026-06-30T00:00:00",
  "idUniversite": 1
}
```

---

## 🎓 TEST 1 : CRÉATION ÉTUDIANT AVEC COMPTE

### Étape 1.1 : Noter la minute actuelle

**Minute actuelle :** _____ (ex: 42)

⚠️ **IMPORTANT :** Notez bien cette minute, vous en aurez besoin pour vous connecter !

### Étape 1.2 : Créer une inscription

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
  
  "nomEtudiant": "MUKENDI",
  "postnomEtudiant": "KABONGO",
  "prenomEtudiant": "Jean",
  "genreEtudiant": "M",
  "dateNaissanceEtudiant": "2005-03-15T00:00:00",
  "lieuNaissanceEtudiant": "Kinshasa",
  "nationaliteEtudiant": "Congolais",
  
  "provinceEtudiant": "Kinshasa",
  "villeEtudiant": "Kinshasa",
  "communeEtudiant": "Gombe",
  "quartierEtudiant": "Centre",
  "avenueEtudiant": "Victoria",
  "numeroEtudiant": "25",
  
  "nomCompletTuteur": "Pierre MUKENDI",
  "telephoneTuteur": "+243812345678"
}
```

### Étape 1.3 : Vérifier la réponse

**Cherchez dans la réponse :**
```json
{
  "compteUtilisateur": {
    "email": "kakmj25gcv__@akademia.cd",  // ← Noter l'email complet
    "motDePasseParDefaut": "123456",
    "nomComplet": "Jean MUKENDI KABONGO",
    "role": "Etudiant"
  }
}
```

✅ **NOTEZ L'EMAIL COMPLET** (avec la minute) : _______________________________

### Étape 1.4 : Première connexion de l'étudiant

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "kakmj25gcv__@akademia.cd",  // ← Remplacez __ par la minute
  "motDePasse": "123456"
}
```

### Étape 1.5 : Vérifier le flag de changement

**Réponse attendue :**
```json
{
  "utilisateur": { ... },
  "doitChangerMotDePasse": true,  // ← Ce flag DOIT être présent
  "message": "Vous devez changer votre mot de passe avant de continuer..."
}
```

✅ **VÉRIFICATION :** Le flag `doitChangerMotDePasse` est-il présent ? ☐ OUI ☐ NON

### Étape 1.6 : Changer le mot de passe

```http
POST http://localhost:5004/api/Utilisateur/changer_mot_de_passe
Content-Type: application/json

{
  "idUtilisateur": __,  // ← ID de l'utilisateur (voir réponse précédente)
  "ancienMotDePasse": "123456",
  "nouveauMotDePasse": "MonMotDePasseSecurise123",
  "confirmerNouveauMotDePasse": "MonMotDePasseSecurise123"
}
```

**Réponse attendue :**
```json
{
  "message": "Mot de passe changé avec succès"
}
```

### Étape 1.7 : Reconnexion (normale)

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "kakmj25gcv__@akademia.cd",  // ← Même email
  "motDePasse": "MonMotDePasseSecurise123"  // ← Nouveau mot de passe
}
```

**Réponse attendue :**
```json
{
  "idUtilisateur": __,
  "email": "kakmj25gcv__@akademia.cd",
  "nomComplet": "Jean MUKENDI KABONGO"
  // ⚠️ Pas de flag "doitChangerMotDePasse"
}
```

✅ **VÉRIFICATION :** Le flag `doitChangerMotDePasse` est-il ABSENT ? ☐ OUI ☐ NON

---

## 👨‍🏫 TEST 2 : CRÉATION ENSEIGNANT AVEC COMPTE

### Étape 2.1 : Noter la minute actuelle

**Minute actuelle :** _____ (ex: 45)

### Étape 2.2 : Créer un enseignant

```http
POST http://localhost:5004/api/Enseignant
Content-Type: application/json

{
  "matricule": "ENS2025001",
  "nom": "KAMANDA",
  "postnom": "MWILA",
  "prenom": "Joseph",
  "genre": "M",
  "dateNaissance": "1985-05-20T00:00:00",
  "telephoneEnseignant": "+243821234567",
  "emailEnseignant": "joseph.kamanda@gmail.com",
  "etatCivil": "Marié",
  "specialite": "Mathématiques",
  "typeEngagement": "Permanent",
  "idUniversite": 1,
  
  "province": "Kinshasa",
  "ville": "Kinshasa",
  "commune": "Limete",
  "quartier": "Industriel",
  "avenue": "Lumumba",
  "numero": "50"
}
```

### Étape 2.3 : Vérifier la réponse

**Cherchez dans la réponse :**
```json
{
  "enseignant": { ... },
  "compteUtilisateur": {
    "email": "ens2025001__@akademia.cd",  // ← Noter l'email complet
    "motDePasseParDefaut": "123456",
    "nomComplet": "Joseph KAMANDA MWILA",
    "role": "Enseignant"
  }
}
```

✅ **NOTEZ L'EMAIL COMPLET** : _______________________________

### Étape 2.4 : Première connexion de l'enseignant

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "ens2025001__@akademia.cd",  // ← Remplacez __ par la minute
  "motDePasse": "123456"
}
```

### Étape 2.5 : Vérifier le flag

**Réponse attendue :**
```json
{
  "utilisateur": { ... },
  "doitChangerMotDePasse": true,  // ← Ce flag DOIT être présent
  "message": "Vous devez changer votre mot de passe..."
}
```

✅ **VÉRIFICATION :** Le flag est présent ? ☐ OUI ☐ NON

### Étape 2.6 : Changer le mot de passe

```http
POST http://localhost:5004/api/Utilisateur/changer_mot_de_passe
Content-Type: application/json

{
  "idUtilisateur": __,  // ← ID de l'utilisateur
  "ancienMotDePasse": "123456",
  "nouveauMotDePasse": "ProfSecure456",
  "confirmerNouveauMotDePasse": "ProfSecure456"
}
```

### Étape 2.7 : Reconnexion normale

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "ens2025001__@akademia.cd",
  "motDePasse": "ProfSecure456"
}
```

✅ **VÉRIFICATION :** Connexion réussie sans flag ? ☐ OUI ☐ NON

---

## 🏛️ TEST 3 : CRÉATION UNIVERSITÉ (Référence)

### Étape 3.1 : Créer une deuxième université

```http
POST http://localhost:5004/api/Universite
Content-Type: application/json

{
  "nomUniversite": "Université de Lubumbashi",
  "description": "UNILU",
  "telephone": "+243997777777",
  "emailContact": "contact@unilu.cd"
}
```

### Étape 3.2 : Vérifier le compte Admin créé

**Réponse attendue :**
```json
{
  "universite": { ... },
  "adminUser": {
    "email": "universitedelubumbashi2__@akademia.cd",
    "motDePasseParDefaut": "123456",
    "nomComplet": "..."
  }
}
```

### Étape 3.3 : Tester la connexion

```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "universitedelubumbashi2__@akademia.cd",
  "motDePasse": "123456"
}
```

✅ **VÉRIFICATION :** Flag présent ? ☐ OUI ☐ NON

---

## 📊 TEST 4 : VÉRIFICATIONS GLOBALES

### Test 4.1 : Compter les utilisateurs par rôle

```http
# Admin (IdRole = 2)
GET http://localhost:5004/api/Utilisateur/role/2

# Enseignant (IdRole = 3)
GET http://localhost:5004/api/Utilisateur/role/3

# Etudiant (IdRole = 4)
GET http://localhost:5004/api/Utilisateur/role/4
```

### Test 4.2 : Vérifier les flags de changement

**Via SQL (si accès direct à MySQL) :**
```sql
SELECT 
    u.IdUtilisateur,
    u.Email,
    r.Nom as Role,
    u.DoitChangerMotDePasse,
    u.DateCreation
FROM Utilisateurs u
JOIN Roles r ON u.IdRole = r.IdRole
WHERE u.Email LIKE '%@akademia.cd'
ORDER BY u.DateCreation DESC;
```

**Résultat attendu :**
```
+---------------+---------------------------+------------+----------------------+
| IdUtilisateur | Email                     | Role       | DoitChangerMotDePasse|
+---------------+---------------------------+------------+----------------------+
| 10            | ens202500145@akademia.cd  | Enseignant | 1 (avant changement) |
| 5             | kakmj25gcv42@akademia.cd  | Etudiant   | 1 (avant changement) |
| 2             | kansa142@akademia.cd      | Admin      | 1 (avant changement) |
+---------------+---------------------------+------------+----------------------+
```

Après changement de mot de passe :
```
+---------------+---------------------------+------------+----------------------+
| IdUtilisateur | Email                     | Role       | DoitChangerMotDePasse|
+---------------+---------------------------+------------+----------------------+
| 10            | ens202500145@akademia.cd  | Enseignant | 0 (après changement) |
| 5             | kakmj25gcv42@akademia.cd  | Etudiant   | 0 (après changement) |
+---------------+---------------------------+------------+----------------------+
```

---

## ✅ CHECKLIST DE VALIDATION

### Pour chaque type d'entité

#### ✅ ÉTUDIANT
- [ ] Inscription créée avec succès
- [ ] Compte utilisateur retourné dans la réponse
- [ ] Email au format `{matricule}{minute}@akademia.cd`
- [ ] Mot de passe = "123456"
- [ ] Première connexion → Flag `doitChangerMotDePasse = true`
- [ ] Message d'avertissement présent
- [ ] Changement de mot de passe réussi
- [ ] Flag `doitChangerMotDePasse` mis à `false`
- [ ] Reconnexion normale sans flag

#### ✅ ENSEIGNANT
- [ ] Enseignant créé avec succès
- [ ] Compte utilisateur retourné dans la réponse
- [ ] Email au format `{matricule}{minute}@akademia.cd`
- [ ] Mot de passe = "123456"
- [ ] Première connexion → Flag `doitChangerMotDePasse = true`
- [ ] Message d'avertissement présent
- [ ] Changement de mot de passe réussi
- [ ] Flag mis à `false`
- [ ] Reconnexion normale sans flag

#### ✅ UNIVERSITÉ
- [ ] Université créée avec succès
- [ ] Compte Admin retourné dans la réponse
- [ ] Email au format `{nom}{id}{minute}@akademia.cd`
- [ ] Mot de passe = "123456"
- [ ] Même workflow de connexion

---

## 🚨 RÉSOLUTION DE PROBLÈMES

### Problème 1 : "Erreur 404 - Not Found"

**Causes possibles :**
- API non démarrée
- Mauvais port (vérifier 5004)
- Endpoint incorrect

**Solution :**
```bash
# Vérifier que l'API tourne
curl http://localhost:5004/swagger

# Si erreur, relancer
dotnet run
```

### Problème 2 : "Compte utilisateur non créé"

**Vérifications :**
1. Logs console : Rechercher "Utilisateur ... créé"
2. Rôle existe ? `SELECT * FROM Roles WHERE Nom = 'Etudiant'`
3. IdUniversite fourni/trouvé ?

**Solution :**
```sql
-- Vérifier les rôles
SELECT * FROM Roles;

-- Si manquant, créer manuellement
INSERT INTO Roles (Nom, DateCreation, Statut) 
VALUES ('Etudiant', NOW(), 1);
```

### Problème 3 : "Flag non présent à la connexion"

**Causes :**
- Champ DoitChangerMotDePasse non créé
- Migration non appliquée

**Solution :**
```bash
# Vérifier les migrations
dotnet ef migrations list

# Appliquer si nécessaire
dotnet ef database update
```

### Problème 4 : "Email dupliqué"

**Cause :** Même matricule créé à la même minute

**Solution :**
- Attendre 1 minute
- OU changer le matricule
- OU changer les données pour générer un matricule différent

---

## 📈 RÉSULTATS ATTENDUS

### Tableau de bord final

Après avoir effectué tous les tests, vous devriez avoir :

| Type | Nombre créé | Email | Rôle | Flag avant | Flag après |
|------|-------------|-------|------|------------|------------|
| Université | 1-2 | kansa1__@... | Admin | ✅ | ❌ |
| Enseignant | 1+ | ens00142@... | Enseignant | ✅ | ❌ |
| Étudiant | 1+ | kakm42@... | Etudiant | ✅ | ❌ |

### Logs console

Recherchez dans les logs :
```
Utilisateur Admin créé pour l'université 'Kansa Akademique' - Email: kansa142@akademia.cd
Utilisateur Enseignant créé pour 'KAMANDA Joseph' - Email: ens202500145@akademia.cd
Utilisateur Etudiant créé pour 'Jean MUKENDI KABONGO' - Email: kakmj25gcv42@akademia.cd
```

---

## 📝 NOTES DE TEST

### Espace pour vos notes

**Test Étudiant :**
- Email généré : _______________________________
- Minute : _____
- ID Utilisateur : _____
- Connexion 1 : ☐ OK ☐ KO
- Flag présent : ☐ OUI ☐ NON
- Changement MDP : ☐ OK ☐ KO
- Connexion 2 : ☐ OK ☐ KO

**Test Enseignant :**
- Email généré : _______________________________
- Minute : _____
- ID Utilisateur : _____
- Connexion 1 : ☐ OK ☐ KO
- Flag présent : ☐ OUI ☐ NON
- Changement MDP : ☐ OK ☐ KO
- Connexion 2 : ☐ OK ☐ KO

**Test Université :**
- Email généré : _______________________________
- Minute : _____
- ID Utilisateur : _____
- Test effectué : ☐ OUI ☐ NON

---

## 🎯 COMMANDES RAPIDES

### Vérifier l'état de l'API

```bash
# Swagger
http://localhost:5004/swagger

# Health check (si implémenté)
curl http://localhost:5004/health
```

### Requêtes SQL utiles

```sql
-- Tous les comptes créés automatiquement
SELECT * FROM Utilisateurs WHERE Email LIKE '%@akademia.cd';

-- Comptes qui doivent changer leur mot de passe
SELECT Email, DoitChangerMotDePasse, DateCreation 
FROM Utilisateurs 
WHERE DoitChangerMotDePasse = 1;

-- Comptes par rôle
SELECT r.Nom, COUNT(*) as Total
FROM Utilisateurs u
JOIN Roles r ON u.IdRole = r.IdRole
WHERE u.Email LIKE '%@akademia.cd'
GROUP BY r.Nom;
```

---

## ✨ VALIDATION FINALE

### Critères de succès

Pour valider que tout fonctionne correctement :

- [x] ✅ API compilée et lancée
- [ ] ✅ Étudiant créé → Compte créé automatiquement
- [ ] ✅ Email format correct avec minute
- [ ] ✅ Mot de passe = 123456
- [ ] ✅ Flag DoitChangerMotDePasse présent à la connexion
- [ ] ✅ Changement de mot de passe réussi
- [ ] ✅ Flag retiré après changement
- [ ] ✅ Enseignant créé → Compte créé automatiquement
- [ ] ✅ Même workflow que pour étudiant
- [ ] ✅ Logs console affichent les créations
- [ ] ✅ Base de données cohérente

### Score final

**Nombre de tests réussis :** _____ / 10

**Status du système :**
- 10/10 : ✅ Parfait ! Système opérationnel
- 8-9/10 : ⚠️ Quelques ajustements nécessaires
- < 8/10 : ❌ Vérifier la configuration

---

## 🎉 CONCLUSION

Une fois tous les tests réussis, votre système de création automatique de comptes est **opérationnel et prêt pour la production** !

**Prochaines étapes suggérées :**
1. Tests avec plusieurs utilisateurs simultanément
2. Tests de charge
3. Formation des administrateurs
4. Communication aux utilisateurs finaux

---

**Bon test ! 🚀**

