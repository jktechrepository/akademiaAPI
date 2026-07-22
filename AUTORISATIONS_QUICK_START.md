# 🔐 GUIDE RAPIDE DES AUTORISATIONS

**Date:** 11 Octobre 2025  
**Version:** Phase 2 - Autorisations Granulaires

---

## 🚀 **DÉMARRAGE RAPIDE**

### **1. Démarrer l'API**
```bash
cd G:\Akademia\AkademiaAPI
dotnet run
```

### **2. Tester l'authentification**
```bash
# Obtenir un token Super-Admin
curl -X POST https://localhost:7104/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{"email":"superadmin@kansaakademia.cd","motDePasse":"Super-Admin"}'
```

### **3. Utiliser le token dans Swagger**
1. Allez sur https://localhost:7104/swagger
2. Cliquez sur **"Authorize"** 🔒
3. Entrez: `Bearer YOUR_JWT_TOKEN_HERE`
4. Testez les endpoints protégés

---

## 📊 **MATRICE DES AUTORISATIONS**

| Rôle | Universite | Etudiant | Note | Cours | Action |
|------|------------|----------|------|-------|--------|
| **Super-Admin** | ✅ CRUD | ✅ CRUD | ✅ CRUD | ✅ CRUD | Accès total |
| **Admin** | ✅ Read | ✅ CRUD | ✅ CRUD | ✅ CRUD | Son université |
| **Personnel** | ❌ | ✅ Read | ✅ Read | ✅ Read | Son site |
| **Enseignant** | ❌ | ✅ Read | ✅ CRUD | ✅ Read | Ses cours |
| **CP** | ❌ | ✅ Read | ✅ Read | ✅ Read | Sa promotion |
| **Etudiant** | ❌ | ✅ Read | ✅ Read | ✅ Read | Lui-même |
| **Parent** | ❌ | ✅ Read | ✅ Read | ✅ Read | Ses enfants |

---

## 🧪 **TESTS RAPIDES**

### **Test 1: Super-Admin (Accès total)**
```bash
# Authentification
curl -X POST https://localhost:7104/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{"email":"superadmin@kansaakademia.cd","motDePasse":"Super-Admin"}'

# Test accès universités
curl -X GET https://localhost:7104/api/Universite \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### **Test 2: Admin (Université limitée)**
```bash
# Authentification
curl -X POST https://localhost:7104/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@kansaakademia.cd","motDePasse":"Admin"}'

# Test accès étudiants
curl -X GET https://localhost:7104/api/Etudiant \
  -H "Authorization: Bearer YOUR_TOKEN"
```

### **Test 3: Accès refusé (403)**
```bash
# Sans token
curl -X GET https://localhost:7104/api/Universite

# Avec token invalide
curl -X GET https://localhost:7104/api/Universite \
  -H "Authorization: Bearer invalid_token"
```

---

## 🔧 **CONFIGURATION**

### **Nouveaux Rôles Ajoutés**
- **Personnel** (ID: 6) - Accès limité au site
- **CP** (ID: 7) - Chef de promotion

### **Endpoints Publics (Pas de token requis)**
- `/swagger` - Documentation API
- `/health` - Health check
- `/api/Utilisateur/authentifier` - Authentification
- `/api/Metrics` - Métriques

### **Endpoints Protégés (Token requis)**
- Tous les autres endpoints nécessitent un token JWT valide

---

## 📝 **LOGS ET MONITORING**

### **Vérifier les logs d'autorisation**
```bash
# Les logs montrent les tentatives d'accès
[INFO] Accès autorisé: User 1 (Super-Admin) -> GET /api/Universite
[WARN] Accès refusé: User 2 (Etudiant) -> POST /api/Universite
```

### **Endpoints de monitoring**
- `/health` - État de l'application
- `/api/metrics` - Métriques de performance

---

## ⚠️ **DÉPANNAGE**

### **Erreur 401 (Non authentifié)**
- Vérifiez que le token JWT est présent
- Vérifiez que le token n'est pas expiré
- Format: `Authorization: Bearer YOUR_TOKEN`

### **Erreur 403 (Accès refusé)**
- Vérifiez les permissions du rôle
- Vérifiez le scope (université, site, promotion)

### **Erreur 500 (Erreur serveur)**
- Vérifiez les logs de l'application
- Vérifiez la configuration JWT

---

## 🎯 **PROCHAINES ÉTAPES**

### **Phase 3: Relations Utilisateur-Entités**
- Ajouter relation `Utilisateur -> Etudiant`
- Ajouter relation `Utilisateur -> Enseignant`
- Implémenter les scopes complets

### **Phase 4: Filtrage Automatique**
- Filtrage des données par scope
- Optimisation des requêtes
- Cache des permissions

---

## 📚 **DOCUMENTATION COMPLÈTE**

- **Plan détaillé:** `PLAN_IMPLEMENTATION_AUTORISATIONS.md`
- **Tests complets:** `test-authorization-complete.http`
- **Guide JWT:** `JWT_IMPLEMENTATION_GUIDE.md`

---

**🎉 Félicitations ! Votre système d'autorisations granulaires est maintenant opérationnel !**
