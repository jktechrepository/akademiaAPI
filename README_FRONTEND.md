# 🎨 Guide d'Intégration Frontend - API Akademia

## 🚀 **Démarrage Rapide**

### **1. Prérequis**
- Votre API Akademia doit être démarrée (`dotnet run`)
- Node.js installé (pour les frameworks JavaScript)
- Connaissances de base en JavaScript/TypeScript

### **2. URLs de l'API**
```
Base URL: http://localhost:5004/api
Swagger: http://localhost:5004/swagger
```

### **3. Authentification de Test**
```
Email: superadmin@kansaakademia.cd
Mot de passe: Super-Admin
```

---

## 📁 **Fichiers Disponibles**

| Fichier | Description |
|---------|-------------|
| `FRONTEND_DEVELOPER_GUIDE.md` | Guide complet d'intégration |
| `EXEMPLES_FRONTEND.md` | Exemples de code prêts à utiliser |
| `config-frontend.js` | Configuration pour votre projet |
| `test-api-complete.ps1` | Script de test de l'API |

---

## 🛠️ **Intégration par Framework**

### **React.js**
```bash
# Installation
npm install axios

# Utilisation
import { api } from './apiService';
const utilisateurs = await api.getUtilisateurs();
```

### **Vue.js**
```bash
# Installation
npm install axios

# Utilisation
import { api } from './apiService';
const utilisateurs = await api.getUtilisateurs();
```

### **Angular**
```bash
# Installation
ng add @angular/common

# Utilisation
import { UserService } from './user.service';
```

### **Vanilla JavaScript**
```html
<!-- Utilisation directe -->
<script src="config-frontend.js"></script>
<script>
  const api = new AkademiaAPI();
  const utilisateurs = await api.getUtilisateurs();
</script>
```

---

## 🔧 **Configuration**

### **1. Copier la configuration**
```bash
cp config-frontend.js votre-projet/src/
```

### **2. Adapter les URLs**
```javascript
// Dans config-frontend.js
const AkademiaConfig = {
  api: {
    development: {
      baseURL: 'http://localhost:5004/api' // Votre URL
    }
  }
};
```

### **3. Importer dans votre projet**
```javascript
import { AkademiaConfig } from './config-frontend.js';
```

---

## 📚 **Exemples d'Usage**

### **Authentification**
```javascript
// Se connecter
const result = await api.authentifier('superadmin@kansaakademia.cd', 'Super-Admin');

// Vérifier si connecté
if (api.isAuthenticated()) {
  console.log('Utilisateur connecté');
}
```

### **CRUD Utilisateurs**
```javascript
// Lister
const utilisateurs = await api.getUtilisateurs();

// Obtenir un utilisateur
const user = await api.getUtilisateur(1);

// Créer
const nouveauUser = await api.creerUtilisateur({
  nomUtilisateur: 'John',
  email: 'john@example.com'
});
```

### **Gestion des Rôles**
```javascript
// Vérifier les permissions
if (api.hasPermission(userRole, requiredRole)) {
  // Action autorisée
}
```

---

## 🧪 **Tests**

### **1. Tester l'API**
```bash
# Exécuter le script de test
.\test-api-complete.ps1
```

### **2. Tester votre intégration**
```javascript
// Test simple
async function testAPI() {
  try {
    const utilisateurs = await api.getUtilisateurs();
    console.log('✅ API fonctionnelle');
    console.log(utilisateurs);
  } catch (error) {
    console.error('❌ Erreur API:', error);
  }
}
```

---

## 🎯 **Bonnes Pratiques**

### **1. Gestion des Erreurs**
```javascript
try {
  const data = await api.getUtilisateurs();
} catch (error) {
  if (error.status === 401) {
    // Rediriger vers la page de connexion
    router.push('/login');
  } else {
    // Afficher un message d'erreur
    showError(error.message);
  }
}
```

### **2. Cache des Données**
```javascript
// Utiliser le cache pour éviter les requêtes répétées
const utilisateurs = await api.getUtilisateurs(); // Premier appel
const utilisateurs2 = await api.getUtilisateurs(); // Utilise le cache
```

### **3. Loading States**
```javascript
const [loading, setLoading] = useState(false);

const loadData = async () => {
  setLoading(true);
  try {
    const data = await api.getUtilisateurs();
    setUtilisateurs(data);
  } finally {
    setLoading(false);
  }
};
```

---

## 🚨 **Dépannage**

### **Erreurs Courantes**

| Erreur | Cause | Solution |
|--------|-------|----------|
| `CORS error` | Configuration CORS | Vérifier la configuration CORS de l'API |
| `401 Unauthorized` | Non authentifié | Vérifier les credentials |
| `500 Internal Server Error` | Erreur serveur | Vérifier que l'API est démarrée |
| `Network Error` | API non accessible | Vérifier l'URL et la connexion |

### **Vérifications**
```javascript
// Vérifier que l'API est accessible
fetch('http://localhost:5004/api/Utilisateur')
  .then(response => {
    if (response.ok) {
      console.log('✅ API accessible');
    } else {
      console.log('❌ API non accessible');
    }
  })
  .catch(error => {
    console.log('❌ Erreur de connexion:', error);
  });
```

---

## 📞 **Support**

### **Ressources**
- **Documentation Swagger** : `http://localhost:5004/swagger`
- **Guide complet** : `FRONTEND_DEVELOPER_GUIDE.md`
- **Exemples** : `EXEMPLES_FRONTEND.md`

### **Problèmes Fréquents**
1. **L'API ne répond pas** → Vérifier que `dotnet run` est exécuté
2. **Erreur CORS** → Vérifier la configuration CORS
3. **Authentification échoue** → Vérifier les credentials
4. **Données manquantes** → Vérifier les endpoints

---

## 🎉 **Félicitations !**

Vous avez maintenant tout ce qu'il faut pour intégrer l'API Akademia dans votre application frontend !

**Prochaines étapes :**
1. Copiez les fichiers de configuration
2. Adaptez les exemples à votre framework
3. Testez votre intégration
4. Développez votre interface utilisateur

**Bon développement !** 🚀
