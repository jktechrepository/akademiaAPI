# 🧪 GUIDE COMPLET : Tests Unitaires et d'Intégration
## Pourquoi et comment tester Akademia API

**Date:** 11 Octobre 2025  
**Audience:** Développeurs Akademia  
**Objectif:** Comprendre l'importance des tests et apprendre à les implémenter

---

## 📑 TABLE DES MATIÈRES

1. [Introduction : Pourquoi tester ?](#introduction--pourquoi-tester-)
2. [Tests Unitaires vs Tests d'Intégration](#tests-unitaires-vs-tests-dintégration)
3. [Avantages concrets pour Akademia API](#avantages-concrets-pour-akademia-api)
4. [Exemples de bugs évités par les tests](#exemples-de-bugs-évités-par-les-tests)
5. [Coût de l'absence de tests](#coût-de-labsence-de-tests)
6. [ROI (Retour sur Investissement)](#roi-retour-sur-investissement)
7. [Plan d'action : Par où commencer](#plan-daction--par-où-commencer)
8. [Exemples de tests pour Akademia](#exemples-de-tests-pour-akademia)
9. [Conclusion](#conclusion)

---

## 🎯 INTRODUCTION : POURQUOI TESTER ?

### Analogie simple

Imaginez que vous construisez une maison :

**Sans tests :**
```
🏗️ Vous construisez
   ↓
✅ Vous terminez
   ↓
🏠 Vous habitez
   ↓
💥 PROBLÈME : Le toit s'effondre !
   ↓
🔨 Vous devez tout démonter et reconstruire
```

**Avec tests :**
```
🏗️ Vous construisez
   ↓
🧪 Vous testez chaque élément (fondations, murs, toit)
   ↓
❌ Test : Le toit n'est pas assez solide
   ↓
🔧 Vous corrigez AVANT que quelqu'un habite
   ↓
✅ Tous les tests passent
   ↓
🏠 Vous habitez EN SÉCURITÉ
```

### Application à votre code

C'est **exactement pareil** pour votre API :

**Sans tests :**
- Vous codez une fonctionnalité
- Vous la testez manuellement avec Postman/Swagger
- ✅ Ça marche !
- Vous déployez en production
- 3 mois plus tard, vous modifiez autre chose
- 💥 **L'ancienne fonctionnalité casse sans que vous le sachiez**
- Les utilisateurs découvrent le bug
- Perte de confiance, perte de données

**Avec tests :**
- Vous codez une fonctionnalité
- Vous écrivez des tests automatiques
- ✅ Tous les tests passent
- Vous déployez
- 3 mois plus tard, vous modifiez autre chose
- 🧪 Les tests s'exécutent automatiquement
- ❌ Un test échoue → **Vous êtes alerté IMMÉDIATEMENT**
- Vous corrigez AVANT que les utilisateurs ne voient le bug
- Déploiement serein

---

## 📚 TESTS UNITAIRES VS TESTS D'INTÉGRATION

### Tests Unitaires

**Définition :** Tester une **petite unité** de code de manière **isolée** (une méthode, une fonction).

**Caractéristiques :**
- ⚡ **Très rapides** (millisecondes)
- 🎯 **Précis** (testent UNE chose)
- 🔬 **Isolés** (pas de base de données, pas de réseau)
- 🤖 **Mock** des dépendances

**Exemple concret dans Akademia :**

Tester la méthode `GenerateMatriculeEtudiant` :

```csharp
[Fact]
public void GenerateMatriculeEtudiant_AvecNomComplet_RetourneMatriculeValide()
{
    // Arrange
    var service = new InscriptionService(null, null); // Pas besoin de DbContext
    var nomSite = "Kansa Akademia Mbanza";
    var dto = new CreateInscriptionDto
    {
        NomEtudiant = "Kabongo",
        PrenomEtudiant = "Jean",
        CommuneEtudiant = "Gombe",
        QuartierEtudiant = "Centre",
        AvenueEtudiant = "Victoire"
    };

    // Act
    string matricule = service.GenerateMatriculeEtudiant(nomSite, dto);

    // Assert
    Assert.StartsWith("KAM", matricule); // Kansa Akademia Mbanza
    Assert.Contains("KJ", matricule); // Kabongo Jean
    Assert.Contains("25", matricule); // Année 2025
    Assert.EndsWith("GCV", matricule); // Gombe Centre Victoire
    Assert.Equal(11, matricule.Length); // Longueur exacte
}
```

**Avantages :**
- ✅ Détecte immédiatement si la logique de génération de matricule casse
- ✅ S'exécute en < 1ms
- ✅ Pas besoin de base de données
- ✅ Peut être exécuté 1000 fois par jour sans problème

### Tests d'Intégration

**Définition :** Tester que plusieurs **composants travaillent bien ensemble** (Controller + Service + Repository + Base de données).

**Caractéristiques :**
- 🐢 **Plus lents** (secondes)
- 🌐 **Complets** (testent tout le flux)
- 💾 **Utilisent une vraie base de données** (ou une base de test)
- 🔗 **Testent les interactions**

**Exemple concret dans Akademia :**

Tester tout le workflow d'inscription :

```csharp
[Fact]
public async Task CreateInscription_AvecDonneesValides_CreetudiantEtUtilisateur()
{
    // Arrange
    var factory = new WebApplicationFactory<Program>();
    var client = factory.CreateClient();
    
    var inscriptionDto = new
    {
        idSite = 1,
        idPromotion = 1,
        idAnneeAccademique = 1,
        nomEtudiant = "Kabongo",
        prenomEtudiant = "Jean",
        // ... autres champs
    };

    // Act
    var response = await client.PostAsJsonAsync(
        "/api/Inscription/Kansa%20Akademia", 
        inscriptionDto
    );

    // Assert
    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    
    var result = await response.Content.ReadFromJsonAsync<InscriptionResult>();
    
    Assert.NotNull(result);
    Assert.True(result.Success);
    Assert.NotNull(result.IdEtudiant);
    Assert.NotNull(result.IdInscription);
    Assert.NotNull(result.CompteUtilisateur); // Compte créé automatiquement
    Assert.Equal("123456", result.CompteUtilisateur.MotDePasseParDefaut);
    Assert.True(result.CompteUtilisateur.Email.Contains("@akademia.cd"));
}
```

**Avantages :**
- ✅ Teste le workflow complet
- ✅ Vérifie que tout fonctionne ensemble
- ✅ Détecte les problèmes de configuration
- ✅ Assure que les migrations de base de données sont correctes

### Tableau comparatif

| Critère | Tests Unitaires | Tests d'Intégration |
|---------|----------------|---------------------|
| **Vitesse** | ⚡⚡⚡ Très rapide (< 1ms) | 🐢 Plus lent (0.1-2s) |
| **Précision** | 🎯 Une seule méthode | 🌐 Flux complet |
| **Dépendances** | 🔬 Mockées | 💾 Réelles (BDD, etc.) |
| **Complexité** | ✅ Simple à écrire | ⚠️ Plus complexe |
| **Détection bugs** | 🐛 Bugs dans la logique | 🐞 Bugs d'intégration |
| **Quantité recommandée** | 🔢 70-80% des tests | 🔢 20-30% des tests |

---

## 💎 AVANTAGES CONCRETS POUR AKADEMIA API

### 1. 🛡️ Protection contre les régressions

**Scénario réel dans votre projet :**

Vous avez **33 contrôleurs** et **33 services**. Si vous modifiez le code de `UserDeviceService`, comment être sûr que vous n'avez pas cassé quelque chose dans `FirebaseNotificationService` qui dépend de lui ?

**Sans tests :**
```
❌ Vous ne le savez pas
❌ Vous testez manuellement quelques cas
❌ Les utilisateurs découvrent le bug en production
```

**Avec tests :**
```
✅ 500 tests s'exécutent automatiquement en 30 secondes
✅ 3 tests échouent → vous savez EXACTEMENT ce qui a cassé
✅ Vous corrigez AVANT de déployer
```

### 2. 📖 Documentation vivante

Les tests sont la **meilleure documentation** de votre code.

**Exemple :**

Quelqu'un rejoint votre projet et veut comprendre comment fonctionne l'inscription. Que préférez-vous ?

**Option A : Lire le code source**
```csharp
public async Task<InscriptionResult> CreateInscriptionAsync(CreateInscriptionDto dto)
{
    // 300 lignes de code complexe...
}
```
😰 Difficile à comprendre

**Option B : Lire les tests**
```csharp
[Fact]
public async Task CreateInscription_AvecNouvelEtudiant_CreeEtudiantEtCompteUtilisateur()
{
    // Arrange
    var dto = new CreateInscriptionDto { /* données */ };
    
    // Act
    var result = await service.CreateInscriptionAsync(dto);
    
    // Assert
    Assert.True(result.Success);
    Assert.NotNull(result.CompteUtilisateur);
    Assert.Equal("123456", result.CompteUtilisateur.MotDePasseParDefaut);
}
```
😊 **Clair et compréhensible !**

Le test montre :
- ✅ Quelles données en entrée
- ✅ Quel comportement attendu
- ✅ Quelles valeurs en sortie

### 3. 🚀 Refactoring en confiance

Vous voulez **améliorer** votre code (le rendre plus propre, plus rapide) ?

**Sans tests :**
```
😰 Peur de tout casser
😰 Refactoring minimal
😰 Dette technique qui s'accumule
```

**Avec tests :**
```
😊 Vous refactorisez
🧪 Les tests passent → le comportement est préservé
😊 Vous déployez sereinement
```

**Exemple concret :**

Vous voulez optimiser `GenerateMatriculeEtudiant` pour le rendre plus rapide. Avec des tests, vous :

1. Lancez les tests AVANT modification → ✅ Tous passent
2. Optimisez le code
3. Relancez les tests → ✅ Tous passent encore
4. **Vous êtes sûr que le matricule généré est toujours correct**

### 4. ⏱️ Gain de temps sur le long terme

**Temps de test manuel vs automatique :**

| Action | Manuel (vous) | Automatique (tests) |
|--------|---------------|---------------------|
| Tester une inscription | 2 minutes | 0.5 secondes |
| Tester 10 scénarios | 20 minutes | 5 secondes |
| Tester après chaque modif | 20 min × 100 modifs = **33 heures** | 5s × 100 modifs = **8 minutes** |

**Économie de temps sur 1 an :**
- Tests manuels : ~200 heures
- Tests automatiques : ~10 heures d'écriture + 1 heure d'exécution
- **Gain : 189 heures = 23 jours de travail ! 🎉**

### 5. 🐛 Détection précoce des bugs

**Coût d'un bug selon le moment de détection :**

| Moment | Coût de correction | Exemple |
|--------|-------------------|---------|
| **Pendant le dev** (tests unitaires) | 💰 1x | 30 minutes |
| **Avant déploiement** (tests intégration) | 💰💰 5x | 2.5 heures |
| **En production** (utilisateurs) | 💰💰💰💰💰 20x | 10 heures + perte de confiance |

**Scénario réel :**

Bug dans `GenerateMatriculeEtudiant` → deux étudiants ont le même matricule.

**Sans tests :**
- Découvert 6 mois après
- 200 étudiants concernés
- Doit corriger manuellement en base de données
- Risque de perte de données
- **Coût : 40 heures + stress**

**Avec tests :**
- Découvert immédiatement lors du commit
- 0 étudiant affecté
- Correction en 30 minutes
- **Coût : 30 minutes**

### 6. 🤝 Facilite le travail en équipe

**Scénario :**

Vous travaillez à 3 développeurs sur Akademia API.

**Sans tests :**
```
👨‍💻 Dev A modifie InscriptionService
👩‍💻 Dev B modifie UtilisateurService (qui dépend d'InscriptionService)
💥 Conflit et bugs lors du merge
😰 2 heures de debugging
```

**Avec tests :**
```
👨‍💻 Dev A modifie InscriptionService
🧪 Les tests de A passent → commit
👩‍💻 Dev B modifie UtilisateurService
🧪 Lors du merge, les tests de A échouent
😊 Dev B voit IMMÉDIATEMENT le problème et adapte son code
✅ Merge sans problème
```

### 7. 💼 Confiance lors des déploiements

**Sans tests :**
```
😰 Anxiété avant chaque déploiement
😰 "Est-ce que tout va marcher ?"
😰 Déploiement le vendredi soir = stress du week-end
```

**Avec tests :**
```
😊 1000 tests passent → confiance totale
😊 Déploiement serein
😊 Vous pouvez déployer le vendredi et partir en week-end tranquille
```

---

## 🐛 EXEMPLES DE BUGS ÉVITÉS PAR LES TESTS

Voici des **bugs réels** qui pourraient arriver dans votre Akademia API et comment les tests les auraient détectés.

### Bug 1 : Matricule en double

**Code actuel dans `GenerateMatriculeEtudiant` :**

```csharp
// C. Deux derniers chiffres de l'année en cours
matriculeEtudiant += DateTime.Now.Year.ToString().Substring(2);
```

**Problème potentiel :**

Si deux étudiants s'inscrivent à la même seconde avec les mêmes initiales et la même adresse, ils auront **le même matricule** !

**Exemple :**
- Étudiant 1 : KAKMJ25GCV
- Étudiant 2 : KAKMJ25GCV ❌ DOUBLON !

**Test qui aurait détecté ce bug :**

```csharp
[Fact]
public async Task GenerateMatriculeEtudiant_DeuxEtudiantsIdentiques_MatriculesUniques()
{
    // Arrange
    var service = new InscriptionService(mockContext, mockConfig);
    var nomSite = "Kansa Akademia";
    var dto1 = new CreateInscriptionDto { Nom = "Kabongo", Prenom = "Jean", ... };
    var dto2 = new CreateInscriptionDto { Nom = "Kabongo", Prenom = "Jean", ... };

    // Act
    string matricule1 = service.GenerateMatriculeEtudiant(nomSite, dto1);
    string matricule2 = service.GenerateMatriculeEtudiant(nomSite, dto2);

    // Assert
    Assert.NotEqual(matricule1, matricule2); // ❌ ÉCHOUE !
}
```

**Solution suggérée :**

Ajouter un compteur ou un GUID partiel au matricule pour garantir l'unicité.

### Bug 2 : DoitChangerMotDePasse non mis à jour

**Code actuel dans `ChangerMotDePasseAsync` :**

```csharp
utilisateur.MotDePasseHash = BCrypt.Net.BCrypt.HashPassword(nouveauMotDePasse);
utilisateur.DoitChangerMotDePasse = false; // Cette ligne
await _context.SaveChangesAsync();
```

**Problème potentiel :**

Si quelqu'un supprime accidentellement la ligne `DoitChangerMotDePasse = false`, l'utilisateur sera **bloqué indéfiniment**.

**Test qui détecte ce bug :**

```csharp
[Fact]
public async Task ChangerMotDePasse_Reussi_DoitChangerMotDePasseMisAFalse()
{
    // Arrange
    var utilisateur = new Utilisateur 
    { 
        IdUtilisateur = 1, 
        MotDePasseHash = BCrypt.HashPassword("123456"),
        DoitChangerMotDePasse = true 
    };
    mockContext.Setup(x => x.Utilisateurs.FindAsync(1)).ReturnsAsync(utilisateur);

    // Act
    await service.ChangerMotDePasseAsync(1, "123456", "NouveauMDP");

    // Assert
    Assert.False(utilisateur.DoitChangerMotDePasse); // ✅ Vérifie que le flag est bien mis à false
}
```

### Bug 3 : Envoi de notifications à des utilisateurs désactivés

**Code actuel dans `GetActiveTokensByRoleAsync` :**

```csharp
return await _context.UserDevices
    .Where(ud => ud.Utilisateur.IdRole == idRole)
    .Where(ud => ud.Statut == true)
    .Where(ud => ud.Utilisateur.Statut == true) // Cette ligne est critique
    .Select(ud => ud.FcmToken)
    .Distinct()
    .ToListAsync();
```

**Problème potentiel :**

Si quelqu'un oublie la vérification `ud.Utilisateur.Statut == true`, des notifications seront envoyées à des comptes **désactivés**.

**Test qui détecte ce bug :**

```csharp
[Fact]
public async Task GetActiveTokensByRole_UtilisateurDesactive_NePasRetournerSonToken()
{
    // Arrange
    var utilisateurActif = new Utilisateur { IdUtilisateur = 1, Statut = true, IdRole = 4 };
    var utilisateurDesactive = new Utilisateur { IdUtilisateur = 2, Statut = false, IdRole = 4 };
    
    var devices = new List<UserDevice>
    {
        new UserDevice { IdUtilisateur = 1, FcmToken = "token1", Statut = true, Utilisateur = utilisateurActif },
        new UserDevice { IdUtilisateur = 2, FcmToken = "token2", Statut = true, Utilisateur = utilisateurDesactive }
    };
    
    mockContext.Setup(x => x.UserDevices).ReturnsDbSet(devices);

    // Act
    var tokens = await service.GetActiveTokensByRoleAsync(4);

    // Assert
    Assert.Single(tokens); // Seulement 1 token (pas celui de l'utilisateur désactivé)
    Assert.Contains("token1", tokens);
    Assert.DoesNotContain("token2", tokens); // ✅ Vérifie qu'on n'envoie pas au compte désactivé
}
```

### Bug 4 : Inscription avec année académique inexistante

**Problème potentiel :**

L'API accepte une inscription avec un `IdAnneeAccademique = 999` qui n'existe pas dans la base.

**Test qui détecte ce bug :**

```csharp
[Fact]
public async Task CreateInscription_AnneeAccademiqueInexistante_RetourneErreur()
{
    // Arrange
    var dto = new CreateInscriptionDto
    {
        IdSite = 1,
        IdPromotion = 1,
        IdAnneeAccademique = 999, // N'existe pas !
        // ... autres champs
    };

    // Act
    var result = await service.CreateInscriptionAsync(dto);

    // Assert
    Assert.False(result.Success);
    Assert.Contains("année académique", result.Message.ToLower());
}
```

**Solution :**

Ajouter une validation dans `CreateInscriptionAsync` :

```csharp
var anneeExists = await _context.AnneeAccademiques.AnyAsync(a => a.IdAnneeAccademique == dto.IdAnneeAccademique);
if (!anneeExists)
{
    return new InscriptionResult 
    { 
        Success = false, 
        Message = "Année académique invalide" 
    };
}
```

---

## 💸 COÛT DE L'ABSENCE DE TESTS

### Cas réel : Startup sans tests

**Scénario :** Une startup similaire à Akademia sans tests.

**Chronologie :**

| Mois | Événement | Coût |
|------|-----------|------|
| **Mois 1-3** | Développement rapide, tout va bien | 😊 |
| **Mois 4** | Premier bug en production (inscriptions dupliquées) | 20h de debugging |
| **Mois 5** | Bug critique (paiements perdus) | 50h + perte client |
| **Mois 6** | Peur de toucher au code | Dette technique |
| **Mois 9** | Impossible d'ajouter de nouvelles fonctionnalités | Stagnation |
| **Mois 12** | Décision de tout réécrire | 6 mois de dev perdus |

**Coût total :** ~500 heures + perte de clients + stress

### Cas réel : Startup avec tests

**Chronologie :**

| Mois | Événement | Coût |
|------|-----------|------|
| **Mois 1-3** | Développement + écriture tests (20% de temps en plus) | Investissement initial |
| **Mois 4** | Ajout nouvelle fonctionnalité | Tests détectent 3 bugs AVANT production |
| **Mois 6** | Refactoring en confiance | 0 régression |
| **Mois 12** | Codebase propre et maintenable | Évolution continue |
| **Mois 24** | 5000 tests, déploiements quotidiens | 😊 Sérénité |

**Coût total :** Investissement initial de 40h récupéré en 3 mois

---

## 📈 ROI (RETOUR SUR INVESTISSEMENT)

### Investissement initial

Pour Akademia API (33 services, 33 contrôleurs) :

| Activité | Temps estimé |
|----------|-------------|
| Configuration projet de tests | 4 heures |
| Écriture de 100 tests unitaires de base | 20 heures |
| Écriture de 20 tests d'intégration | 10 heures |
| **TOTAL** | **34 heures** |

### Gains sur 1 an

| Gain | Temps économisé |
|------|-----------------|
| Tests manuels évités | 200 heures |
| Debugging bugs production évités | 100 heures |
| Refactoring sécurisé | 50 heures |
| Confiance équipe | Inestimable |
| **TOTAL** | **350 heures** |

### ROI

```
Investissement : 34 heures
Gain : 350 heures
ROI : 350/34 = 10.3x

Pour chaque heure investie dans les tests,
vous économisez 10 heures de travail !
```

---

## 🚀 PLAN D'ACTION : PAR OÙ COMMENCER

### Étape 1 : Configuration (2-4 heures)

#### 1.1 Créer le projet de tests

```bash
# Créer le projet de tests
dotnet new xunit -n AkademiaAPI.Tests

# Ajouter les références
cd AkademiaAPI.Tests
dotnet add reference ../AkademiaAPI/AkademiaAPI.csproj

# Ajouter les packages nécessaires
dotnet add package Moq
dotnet add package FluentAssertions
dotnet add package Microsoft.AspNetCore.Mvc.Testing
dotnet add package Microsoft.EntityFrameworkCore.InMemory
```

#### 1.2 Structure du projet

```
AkademiaAPI.Tests/
├── UnitTests/
│   ├── Services/
│   │   ├── InscriptionServiceTests.cs
│   │   ├── UtilisateurServiceTests.cs
│   │   ├── FirebaseNotificationServiceTests.cs
│   │   └── ...
│   ├── Controllers/
│   │   ├── InscriptionControllerTests.cs
│   │   └── ...
│   └── Helpers/
│       └── TestHelpers.cs
├── IntegrationTests/
│   ├── InscriptionWorkflowTests.cs
│   ├── AuthentificationWorkflowTests.cs
│   └── ...
└── Fixtures/
    └── DatabaseFixture.cs
```

### Étape 2 : Tests prioritaires (10 heures)

**Commencer par les fonctionnalités critiques :**

#### 2.1 Tests de génération de matricule (2h)

✅ **Priorité HAUTE** - Si ça casse, les inscriptions sont impossibles

```csharp
public class InscriptionServiceTests
{
    [Fact]
    public void GenerateMatricule_NomSiteStandard_RetourneFormatCorrect()
    {
        // Test de base
    }
    
    [Fact]
    public void GenerateMatricule_NomSiteCourt_GereCorrectement()
    {
        // Cas limite
    }
    
    [Theory]
    [InlineData("A", "B", "Gombe", "Centre", "Avenue")]
    [InlineData("Très Long Nom", "Très Long Prenom", "C", "Q", "A")]
    public void GenerateMatricule_DiversCas_RetourneLongueurCorrecte(...)
    {
        // Tests paramétrés
    }
}
```

#### 2.2 Tests d'authentification (3h)

✅ **Priorité HAUTE** - Sécurité critique

```csharp
public class UtilisateurServiceTests
{
    [Fact]
    public async Task Authentifier_CredentialsValides_RetourneUtilisateur()
    [Fact]
    public async Task Authentifier_MauvaisMotDePasse_RetourneFalse()
    [Fact]
    public async Task Authentifier_UtilisateurDesactive_RetourneFalse()
    [Fact]
    public async Task ChangerMotDePasse_Success_DoitChangerMotDePasseMisAFalse()
}
```

#### 2.3 Tests de notifications Firebase (3h)

✅ **Priorité HAUTE** - Fonctionnalité récente à sécuriser

```csharp
public class FirebaseNotificationServiceTests
{
    [Fact]
    public async Task EnvoyerNotification_UtilisateurAvecTokens_RetourneTrue()
    [Fact]
    public async Task EnvoyerNotification_UtilisateurSansTokens_RetourneFalse()
    [Fact]
    public async Task EnvoyerNotification_TokenInvalide_SupprimeLaToken()
}
```

#### 2.4 Tests d'inscription (2h)

✅ **Priorité HAUTE** - Workflow complet important

```csharp
public class InscriptionWorkflowIntegrationTests
{
    [Fact]
    public async Task Inscription_Complete_CreeEtudiantEtCompteUtilisateur()
    [Fact]
    public async Task Reinscription_EtudiantExistant_ReutiliseMemeEtudiant()
}
```

### Étape 3 : Tests progressifs (suite)

Une fois les tests critiques en place, continuer avec :

**Semaine 2-3 :** 50 tests unitaires supplémentaires sur les services  
**Semaine 4 :** 10 tests d'intégration sur les workflows  
**Semaine 5 :** Ajout de tests sur les nouveaux développements  

**Objectif final :** 70% de couverture de code

### Étape 4 : Intégration CI/CD (1 heure)

**GitHub Actions / GitLab CI :**

```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v2
      - name: Setup .NET
        uses: actions/setup-dotnet@v2
        with:
          dotnet-version: 6.0.x
      - name: Run Tests
        run: dotnet test --logger "console;verbosity=detailed"
```

**Résultat :** Chaque commit lance automatiquement les tests !

---

## 💻 EXEMPLES DE TESTS POUR AKADEMIA

### Exemple 1 : Test unitaire simple

**Fichier :** `AkademiaAPI.Tests/UnitTests/Services/InscriptionServiceTests.cs`

```csharp
using Xunit;
using Moq;
using FluentAssertions;
using akademiaAPI.Services;
using akademiaAPI.Models.DTOs;

namespace AkademiaAPI.Tests.UnitTests.Services
{
    public class InscriptionServiceTests
    {
        [Fact]
        public void GenerateMatriculeEtudiant_AvecDonneesCompletes_RetourneMatriculeValide()
        {
            // Arrange
            var service = new InscriptionService(null, null);
            var nomSite = "Kansa Akademia Mbanza";
            var dto = new CreateInscriptionDto
            {
                NomEtudiant = "Kabongo",
                PrenomEtudiant = "Jean",
                CommuneEtudiant = "Gombe",
                QuartierEtudiant = "Centre",
                AvenueEtudiant = "Victoire"
            };

            // Act
            string matricule = service.GenerateMatriculeEtudiant(nomSite, dto);

            // Assert
            matricule.Should().NotBeNullOrEmpty();
            matricule.Should().HaveLength(11);
            matricule.Should().StartWith("KAM"); // Kansa Akademia Mbanza
            matricule.Should().Contain("KJ"); // Kabongo Jean
            matricule.Should().EndWith("GCV"); // Gombe Centre Victoire
        }

        [Theory]
        [InlineData("Kansa", "K")]
        [InlineData("Kansa Akademia", "KA")]
        [InlineData("Kansa Akademia Mbanza", "KAM")]
        public void GenerateMatriculeEtudiant_DifferentsNomsSites_PremiersCaracteresCorrects(
            string nomSite, 
            string expectedStart)
        {
            // Arrange
            var service = new InscriptionService(null, null);
            var dto = new CreateInscriptionDto
            {
                NomEtudiant = "Test",
                PrenomEtudiant = "User",
                CommuneEtudiant = "C",
                QuartierEtudiant = "Q",
                AvenueEtudiant = "A"
            };

            // Act
            string matricule = service.GenerateMatriculeEtudiant(nomSite, dto);

            // Assert
            matricule.Should().StartWith(expectedStart);
        }
    }
}
```

### Exemple 2 : Test avec Mock

**Fichier :** `AkademiaAPI.Tests/UnitTests/Services/UtilisateurServiceTests.cs`

```csharp
using Xunit;
using Moq;
using FluentAssertions;
using akademiaAPI.Services;
using akademiaAPI.Data;
using akademiaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AkademiaAPI.Tests.UnitTests.Services
{
    public class UtilisateurServiceTests
    {
        private readonly Mock<akademiaDbContext> _mockContext;
        private readonly UtilisateurService _service;

        public UtilisateurServiceTests()
        {
            var options = new DbContextOptionsBuilder<akademiaDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            
            _mockContext = new Mock<akademiaDbContext>(options);
            _service = new UtilisateurService(_mockContext.Object);
        }

        [Fact]
        public async Task ChangerMotDePasse_AvecBonAncienMotDePasse_RetourneTrue()
        {
            // Arrange
            var utilisateur = new Utilisateur
            {
                IdUtilisateur = 1,
                Email = "test@akademia.cd",
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("ancienMDP"),
                DoitChangerMotDePasse = true
            };

            _mockContext.Setup(x => x.Utilisateurs.FindAsync(1))
                .ReturnsAsync(utilisateur);

            // Act
            var result = await _service.ChangerMotDePasseAsync(1, "ancienMDP", "nouveauMDP");

            // Assert
            result.Should().BeTrue();
            utilisateur.DoitChangerMotDePasse.Should().BeFalse();
            BCrypt.Net.BCrypt.Verify("nouveauMDP", utilisateur.MotDePasseHash)
                .Should().BeTrue();
        }

        [Fact]
        public async Task ChangerMotDePasse_AvecMauvaisAncienMotDePasse_RetourneFalse()
        {
            // Arrange
            var utilisateur = new Utilisateur
            {
                IdUtilisateur = 1,
                MotDePasseHash = BCrypt.Net.BCrypt.HashPassword("ancienMDP")
            };

            _mockContext.Setup(x => x.Utilisateurs.FindAsync(1))
                .ReturnsAsync(utilisateur);

            // Act
            var result = await _service.ChangerMotDePasseAsync(1, "mauvaisMDP", "nouveauMDP");

            // Assert
            result.Should().BeFalse();
        }
    }
}
```

### Exemple 3 : Test d'intégration

**Fichier :** `AkademiaAPI.Tests/IntegrationTests/InscriptionWorkflowTests.cs`

```csharp
using System.Net;
using System.Net.Http.Json;
using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;

namespace AkademiaAPI.Tests.IntegrationTests
{
    public class InscriptionWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public InscriptionWorkflowTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Inscription_Complete_CreeEtudiantAvecCompteUtilisateur()
        {
            // Arrange
            var inscriptionDto = new CreateInscriptionDto
            {
                IdSite = 1,
                IdPromotion = 1,
                IdAnneeAccademique = 1,
                DateInscription = DateTime.Now,
                StatutInscription = "Confirmé",
                NomEtudiant = "Kabongo",
                PostnomEtudiant = "Mukendi",
                PrenomEtudiant = "Jean",
                GenreEtudiant = "M",
                DateNaissanceEtudiant = new DateTime(2005, 1, 15),
                LieuNaissanceEtudiant = "Kinshasa",
                NationaliteEtudiant = "Congolais",
                CommuneEtudiant = "Gombe",
                QuartierEtudiant = "Centre",
                AvenueEtudiant = "Victoire"
            };

            // Act
            var response = await _client.PostAsJsonAsync(
                "/api/Inscription/Kansa%20Akademia", 
                inscriptionDto
            );

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var result = await response.Content.ReadFromJsonAsync<InscriptionResult>();
            
            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
            result.IdEtudiant.Should().NotBeNull();
            result.IdInscription.Should().NotBeNull();
            
            // Vérifier que le compte utilisateur a été créé
            result.CompteUtilisateur.Should().NotBeNull();
            result.CompteUtilisateur.Email.Should().Contain("@akademia.cd");
            result.CompteUtilisateur.MotDePasseParDefaut.Should().Be("123456");
            result.CompteUtilisateur.Role.Should().Be("Etudiant");
        }

        [Fact]
        public async Task Inscription_PuisAuthentification_DoitChangerMotDePasseEstTrue()
        {
            // Arrange - Créer une inscription
            var inscriptionDto = new CreateInscriptionDto { /* ... */ };
            var inscriptionResponse = await _client.PostAsJsonAsync(
                "/api/Inscription/Kansa%20Akademia", 
                inscriptionDto
            );
            var inscriptionResult = await inscriptionResponse.Content
                .ReadFromJsonAsync<InscriptionResult>();

            // Act - Se connecter avec le compte créé
            var authRequest = new AuthentificationRequest
            {
                EmailOuTelephone = inscriptionResult.CompteUtilisateur.Email,
                MotDePasse = "123456"
            };
            
            var authResponse = await _client.PostAsJsonAsync(
                "/api/Utilisateur/authentifier", 
                authRequest
            );

            // Assert
            authResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            
            var authResult = await authResponse.Content.ReadAsStringAsync();
            authResult.Should().Contain("doitChangerMotDePasse");
            authResult.Should().Contain("true");
        }
    }
}
```

---

## 🎓 CONCLUSION

### Récapitulatif des avantages

✅ **Protection contre les régressions** - Détection immédiate des bugs  
✅ **Documentation vivante** - Les tests montrent comment utiliser le code  
✅ **Refactoring en confiance** - Amélioration continue sans peur  
✅ **Gain de temps** - 10x ROI sur le long terme  
✅ **Détection précoce** - Bugs corrigés avant production  
✅ **Travail en équipe** - Collaboration facilitée  
✅ **Déploiements sereins** - Confiance totale  

### Réponse à votre question

**"En quoi les tests me seront utiles ?"**

Les tests sont un **investissement**, pas un coût. Pour Akademia API :

1. **Court terme (1-3 mois) :**
   - Détection de bugs cachés
   - Documentation du code existant
   - Sécurisation des fonctionnalités critiques

2. **Moyen terme (3-12 mois) :**
   - Refactoring sécurisé
   - Ajout de fonctionnalités sans peur
   - Économie de temps sur les tests manuels

3. **Long terme (1 an+) :**
   - Codebase maintenable
   - Évolution continue
   - Équipe sereine et productive

### Recommandation

**Commencez petit, mais commencez maintenant !**

1. **Semaine 1 :** 10 tests sur les fonctions critiques (2-4h)
2. **Semaine 2 :** 20 tests supplémentaires (4h)
3. **Semaine 3 :** Premier test d'intégration (2h)
4. **Semaine 4 :** Automatisation CI/CD (1h)

**En 1 mois, vous aurez :**
- 30-50 tests fonctionnels
- Pipeline CI/CD automatisé
- Confiance pour évoluer le code
- Habitude de tester systématiquement

### Citation inspirante

> *"Si vous n'avez pas le temps d'écrire des tests maintenant, quand aurez-vous le temps de corriger les bugs en production ?"*

---

**Document créé le:** 11 Octobre 2025  
**Auteur:** Assistant IA  
**Version:** 1.0

---

🎯 **Les tests ne sont pas une option, c'est une nécessité pour un projet professionnel !**

