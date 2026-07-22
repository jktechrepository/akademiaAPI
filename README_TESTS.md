# 🎯 README - Comment Tester les Fonctionnalités

**Date:** 10 Octobre 2025  
**Version:** 2.0  
**API:** http://localhost:5004

---

## 🚀 DÉMARRAGE RAPIDE

### 1. Lancer l'API

```bash
cd AkademiaAPI
dotnet run
```

Attendez le message :
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://0.0.0.0:5004
      Now listening on: https://0.0.0.0:7104
```

### 2. Vérifier que l'API répond

Ouvrez votre navigateur : **http://localhost:5004/swagger**

✅ Si Swagger s'affiche → API opérationnelle !

---

## 📝 MÉTHODES DE TEST

### Méthode A : Extension VS Code (RECOMMANDÉE)

**Installation:**
1. Installer l'extension "REST Client" dans VS Code
2. Ouvrir un fichier `.http`
3. Cliquer sur "Send Request"

**Fichiers disponibles:**
- `test-inscription-avec-compte-etudiant.http` (Étudiants)
- `test-enseignant-avec-compte-utilisateur.http` (Enseignants)

**Avantages:**
- ✅ Simple et rapide
- ✅ Garde l'historique
- ✅ Syntaxe highlighting
- ✅ Variables d'environnement

### Méthode B : Script PowerShell automatique

```powershell
.\test-comptes-automatiques.ps1
```

**Ce script:**
- ✅ Teste automatiquement étudiant + enseignant
- ✅ Vérifie les flags
- ✅ Affiche les résultats en couleur
- ✅ Donne un résumé final

### Méthode C : Swagger UI

1. Ouvrir http://localhost:5004/swagger
2. Expand `/api/Inscription` → `POST`
3. Cliquer "Try it out"
4. Remplir les données
5. Execute

**Avantages:**
- ✅ Interface graphique
- ✅ Pas d'outil externe
- ✅ Documentation intégrée

### Méthode D : Postman/Insomnia

1. Créer une nouvelle requête POST
2. URL: `http://localhost:5004/api/Inscription/Kansa%20Akademique`
3. Body: Copier le JSON depuis les fichiers .http
4. Send

---

## ⚡ TEST ULTRA-RAPIDE (2 MINUTES)

### Test minimal pour vérifier que ça marche

**1. Créer un étudiant**
```http
POST http://localhost:5004/api/Inscription/Kansa%20Akademique
Content-Type: application/json

{
  "type": "Inscription", "idSite": 1, "idPromotion": 1, "idAnneeAccademique": 1,
  "dateInscription": "2025-10-10T10:00:00", "statutInscription": "Confirmé",
  "nomEtudiant": "TEST", "postnomEtudiant": "DEMO", "prenomEtudiant": "Quick",
  "genreEtudiant": "M", "dateNaissanceEtudiant": "2005-01-01",
  "lieuNaissanceEtudiant": "Kinshasa", "nationaliteEtudiant": "Congolais",
  "provinceEtudiant": "Kinshasa", "villeEtudiant": "Kinshasa",
  "communeEtudiant": "Gombe", "quartierEtudiant": "Test",
  "avenueEtudiant": "Test", "numeroEtudiant": "1",
  "nomCompletTuteur": "Parent", "telephoneTuteur": "+243999999999"
}
```

**2. Noter l'email dans la réponse**
```json
"compteUtilisateur": {
  "email": "kaktdq25gtt__@akademia.cd"  // ← NOTEZ CECI
}
```

**3. Se connecter**
```http
POST http://localhost:5004/api/Utilisateur/authentifier
Content-Type: application/json

{
  "emailOuTelephone": "kaktdq25gtt__@akademia.cd",
  "motDePasse": "123456"
}
```

**4. Vérifier le flag**
```json
"doitChangerMotDePasse": true  // ✅ SI PRÉSENT = SUCCÈS !
```

---

## 📋 CHECKLIST DE VALIDATION

### Fonctionnalités à valider

#### Pour les ÉTUDIANTS
- [ ] Inscription crée un étudiant
- [ ] Compte utilisateur créé automatiquement
- [ ] Email format: `{matricule}{minute}@akademia.cd`
- [ ] Mot de passe par défaut: `123456`
- [ ] Rôle: `Etudiant`
- [ ] Première connexion → Flag présent
- [ ] Changement de mot de passe fonctionne
- [ ] Flag retiré après changement
- [ ] Reconnexion normale sans flag

#### Pour les ENSEIGNANTS
- [ ] Création crée un enseignant
- [ ] Compte utilisateur créé automatiquement
- [ ] Email format: `{matricule}{minute}@akademia.cd`
- [ ] Mot de passe par défaut: `123456`
- [ ] Rôle: `Enseignant`
- [ ] Première connexion → Flag présent
- [ ] Changement de mot de passe fonctionne
- [ ] Flag retiré après changement
- [ ] Reconnexion normale sans flag

---

## 🔍 VÉRIFICATIONS EN BASE DE DONNÉES

### Requêtes SQL de vérification

```sql
-- 1. Voir tous les comptes créés automatiquement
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

-- 2. Compter par rôle
SELECT 
    r.Nom as Role,
    COUNT(*) as Total,
    SUM(CASE WHEN u.DoitChangerMotDePasse = 1 THEN 1 ELSE 0 END) as NonActives,
    SUM(CASE WHEN u.DoitChangerMotDePasse = 0 THEN 1 ELSE 0 END) as Actives
FROM Utilisateurs u
JOIN Roles r ON u.IdRole = r.IdRole
WHERE u.Email LIKE '%@akademia.cd'
GROUP BY r.Nom;

-- 3. Voir les étudiants avec leur compte
SELECT 
    e.Matricule,
    e.NomComplet as NomEtudiant,
    u.Email,
    u.DoitChangerMotDePasse
FROM Etudiants e
LEFT JOIN Utilisateurs u ON u.Email LIKE CONCAT(e.Matricule, '%@akademia.cd')
WHERE e.Statut = 1;

-- 4. Voir les enseignants avec leur compte
SELECT 
    ens.Matricule,
    CONCAT(ens.Prenom, ' ', ens.Nom) as NomEnseignant,
    u.Email,
    u.DoitChangerMotDePasse
FROM Enseignants ens
LEFT JOIN Utilisateurs u ON u.Email LIKE CONCAT(ens.Matricule, '%@akademia.cd')
WHERE ens.Statut = 1;
```

---

## 📞 SUPPORT

### En cas de problème

**Consultez les documents:**
1. `GUIDE_TEST_COMPLET.md` - Guide détaillé pas à pas
2. `TEST_RAPIDE.md` - Guide simplifié 5 minutes
3. `SYSTEME_CREATION_COMPTES_AUTOMATIQUE.md` - Documentation technique
4. `CREATION_COMPTE_ENSEIGNANT.md` - Spécifique enseignants
5. `AMELIORATIONS_COMPTE_ETUDIANT.md` - Spécifique étudiants

**Vérifiez les logs:**
```bash
# Cherchez dans les logs de l'API
Utilisateur Etudiant créé pour '...' - Email: ..., Mot de passe: 123456
Utilisateur Enseignant créé pour '...' - Email: ..., Mot de passe: 123456
```

**Erreurs communes:**
- API non lancée → `dotnet run`
- Migration non appliquée → `dotnet ef database update`
- Rôles manquants → Créés automatiquement
- Données de base manquantes → Voir GUIDE_TEST_COMPLET.md

---

## ✨ RÉSUMÉ VISUEL

```
┌─────────────────────────────────────────────────────┐
│                 CRÉATION ENTITÉ                     │
│         (Université/Enseignant/Étudiant)            │
└────────────────────┬────────────────────────────────┘
                     │
                     ▼
        ┌────────────────────────┐
        │ COMPTE CRÉÉ AUTO       │
        │ Email: {mat}{min}@...  │
        │ MDP: 123456            │
        │ Flag: true             │
        └────────┬───────────────┘
                 │
                 ▼
┌────────────────────────────────────────────────────┐
│ PREMIÈRE CONNEXION                                 │
│ → Flag retourné                                    │
│ → Message "Changer MDP"                            │
└────────────────────┬───────────────────────────────┘
                     │
                     ▼
┌────────────────────────────────────────────────────┐
│ CHANGEMENT MDP                                     │
│ → Nouveau MDP hashé                                │
│ → Flag = false                                     │
└────────────────────┬───────────────────────────────┘
                     │
                     ▼
┌────────────────────────────────────────────────────┐
│ CONNEXIONS NORMALES                                │
│ → Pas de flag                                      │
│ → Accès complet                                    │
└────────────────────────────────────────────────────┘
```

---

**Bons tests ! 🎉**

