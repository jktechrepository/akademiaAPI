# 🧪 GUIDE DE TEST - NOUVEAUX TEMPLATES D'EMAIL

**Date :** 1 Décembre 2025  
**Objectif :** Tester les nouveaux templates d'email avec design AWS-like

---

## 🚀 DÉMARRAGE RAPIDE

### 1. Démarrer l'API

```bash
cd /Users/mac/Desktop/Projet\ Kansa/Akademia/AkademiaAPI
dotnet run
```

L'API sera accessible sur `https://localhost:7104`

### 2. Obtenir un token JWT

```bash
# Authentification
curl -k -X POST https://localhost:7104/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{
    "emailOuTelephone": "votre.email@example.com",
    "motDePasse": "votre.mot.de.passe"
  }'
```

Copiez le `accessToken` de la réponse.

---

## 📧 TEST 1 : EMAIL DE BIENVENUE

### Méthode A : Script Bash

```bash
./test-nouveaux-templates-email.sh
```

Le script vous demandera :
- Votre token JWT
- L'email de destination

### Méthode B : Fichier HTTP (VS Code REST Client)

Ouvrez `test-nouveaux-templates-email.http` dans VS Code et exécutez la requête **TEST 1**.

### Méthode C : cURL

```bash
curl -k -X POST https://localhost:7104/api/Utilisateur \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer VOTRE_TOKEN" \
  -d '{
    "nomUtilisateur": "Test",
    "postNomUtilisateur": "Email",
    "prenomUtilisateur": "Template",
    "email": "votre.email@example.com",
    "telephone": "+243900000000",
    "motDePasse": "TestPass1234",
    "genre": "M",
    "dateNaissance": "1990-01-01",
    "idRole": 2,
    "idUniversite": 1,
    "province": "Kinshasa",
    "ville": "Kinshasa",
    "commune": "Ngaliema",
    "statut": true
  }'
```

### ✅ Vérifications dans l'email reçu

- [ ] **Header** : Bannière gris foncé (#232f3e) avec logo "AKADEMIA" en blanc
- [ ] **Titre** : "Bienvenue sur Akademia" en grand (24px) et en gras
- [ ] **Salutation** : "Bonjour," en 16px
- [ ] **Mot de passe** : Affiché en TRÈS GRAND (32px) et en gras
- [ ] **Design** : Épuré et professionnel, style AWS
- [ ] **Footer** : Messages de sécurité et copyright

---

## 🔐 TEST 2 : EMAIL DE RÉINITIALISATION

### Demander une réinitialisation

```bash
curl -k -X POST https://localhost:7104/api/Utilisateur/password-reset/request \
  -H "Content-Type: application/json" \
  -d '{
    "email": "votre.email@example.com"
  }'
```

### ✅ Vérifications dans l'email reçu

- [ ] **Header** : Bannière gris foncé avec logo "AKADEMIA"
- [ ] **Titre** : "Vérifiez votre identité" en grand
- [ ] **Code** : Code de vérification en TRÈS GRAND (48px) et en gras
- [ ] **Expiration** : Message "(Ce code expirera 15 minutes après son envoi.)" en petit et italique
- [ ] **Design** : Inspiré de l'email AWS

---

## ✅ TEST 3 : EMAIL DE CONFIRMATION

### Changer le mot de passe

```bash
curl -k -X POST https://localhost:7104/api/Utilisateur/change-password \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer VOTRE_TOKEN" \
  -d '{
    "ancienMotDePasse": "ancien.mot.de.passe",
    "nouveauMotDePasse": "nouveau.mot.de.passe"
  }'
```

### ✅ Vérifications dans l'email reçu

- [ ] **Header** : Bannière gris foncé avec logo "AKADEMIA"
- [ ] **Titre** : "Confirmation de changement de mot de passe"
- [ ] **Message de succès** : Avec icône ✅
- [ ] **Informations** : Date/heure et IP (si disponible)
- [ ] **Avertissement** : Message de sécurité si non autorisé

---

## 🎨 ÉLÉMENTS DE DESIGN À VÉRIFIER

### Header
- ✅ Fond gris foncé (#232f3e)
- ✅ Logo "AKADEMIA" en blanc
- ✅ Police moderne et épurée
- ✅ Centré horizontalement

### Contenu
- ✅ Titre principal : 24px, gras, couleur #232f3e
- ✅ Salutation : 16px, couleur #232f3e
- ✅ Texte principal : 15px, couleur #545b64
- ✅ Codes/mots de passe : TRÈS GRANDS (32-48px), gras
- ✅ Messages d'expiration : 13px, italique, couleur #767676

### Footer
- ✅ Fond gris clair (#f8f9fa)
- ✅ Messages de sécurité
- ✅ Copyright et mentions légales
- ✅ Texte en petit (11-13px)

### Responsive
- ✅ Largeur maximale : 600px
- ✅ Padding cohérent : 30-40px
- ✅ Design adaptatif pour mobile

---

## 🐛 DÉPANNAGE

### Les emails ne sont pas reçus

1. **Vérifier les logs de l'application**
   ```bash
   tail -f logs/log-*.txt
   ```
   Rechercher :
   - `📧 Email de bienvenue programmé pour ...`
   - `✅ Email de bienvenue envoyé avec succès à ...`
   - `❌ Erreur lors de l'envoi de l'email ...`

2. **Vérifier le dossier spam**
   - Les emails peuvent être filtrés comme spam

3. **Vérifier la configuration SMTP**
   - Fichier : `appsettings.json`
   - Section : `EmailSettings`
   - Vérifier : `SmtpServer`, `Port`, `SenderEmail`, `Password`

4. **Vérifier Gmail**
   - Mot de passe d'application requis
   - Ou "Applications moins sécurisées" activé

### Le design n'est pas correct

1. **Vérifier que le code a été mis à jour**
   ```bash
   grep -A 5 "AKADEMIA" Services/EmailService.cs
   ```

2. **Vérifier que l'application a été recompilée**
   ```bash
   dotnet build
   ```

3. **Vérifier que l'application a été redémarrée**
   - Arrêter l'application (Ctrl+C)
   - Relancer avec `dotnet run`

4. **Vider le cache du client email**
   - Certains clients email mettent en cache les emails

---

## 📊 CHECKLIST COMPLÈTE

### Email de bienvenue
- [ ] Email reçu
- [ ] Header gris foncé visible
- [ ] Logo "AKADEMIA" en blanc
- [ ] Titre "Bienvenue sur Akademia" en grand
- [ ] Mot de passe affiché en grand (32px)
- [ ] Design épuré et professionnel
- [ ] Footer avec messages de sécurité

### Email de réinitialisation
- [ ] Email reçu
- [ ] Header gris foncé visible
- [ ] Titre "Vérifiez votre identité"
- [ ] Code en très grand (48px)
- [ ] Message d'expiration visible
- [ ] Design inspiré AWS

### Email de confirmation
- [ ] Email reçu
- [ ] Header gris foncé visible
- [ ] Titre "Confirmation de changement de mot de passe"
- [ ] Message de succès avec icône ✅
- [ ] Informations de date/heure
- [ ] Avertissement de sécurité

### Responsive
- [ ] Design adaptatif sur mobile
- [ ] Largeur maximale respectée (600px)
- [ ] Padding cohérent

---

## 🎯 RÉSULTATS ATTENDUS

### Avant (ancien design)
- Header avec dégradé coloré
- Mot de passe en petit
- Design chargé avec beaucoup de couleurs

### Après (nouveau design)
- Header gris foncé épuré
- Mot de passe en TRÈS GRAND
- Design minimaliste et professionnel
- Style inspiré de l'email AWS

---

## 📝 NOTES

- Les emails sont envoyés de manière asynchrone (non bloquant)
- Les erreurs d'envoi n'empêchent pas la création d'utilisateur
- Vérifiez toujours les logs pour confirmer l'envoi
- Les emails peuvent prendre quelques secondes à arriver

---

**✅ Test terminé !**  
Si tous les éléments sont vérifiés, les nouveaux templates d'email fonctionnent correctement.








