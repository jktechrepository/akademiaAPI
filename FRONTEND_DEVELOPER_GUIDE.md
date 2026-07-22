# 🚀 Guide du Développeur Frontend - API Akademia

## 📋 **Vue d'ensemble**

L'API Akademia est une API REST complète pour la gestion d'un système scolaire/universitaire. Cette documentation vous guidera dans l'intégration de l'API dans vos applications frontend.

---

## 🔗 **Informations de Base**

### **URLs de l'API**
- **Base URL (Développement)** : `http://localhost:5004/api`
- **Base URL (Production)** : `https://votre-domaine.com/api`
- **Documentation Swagger** : `http://localhost:5004/swagger`

### **Format des Données**
- **Content-Type** : `application/json`
- **Accept** : `application/json`
- **Encodage** : UTF-8

---

## 🔐 **Authentification**

### **Endpoint d'Authentification**
```http
POST /api/Utilisateur/authentifier
```

### **Requête**
```json
{
  "emailOuTelephone": "superadmin@kansaakademia.cd",
  "motDePasse": "Super-Admin"
}
```

### **Réponse de Succès (200)**
```json
{
  "message": "Authentification réussie",
  "utilisateur": {
    "id": 1,
    "email": "superadmin@kansaakademia.cd",
    "nom": "Super",
    "prenom": "Admin",
    "role": 1,
    "statut": true
  }
}
```

### **Réponse d'Erreur (401)**
```json
{
  "message": "Email ou mot de passe incorrect"
}
```

### **Exemple d'Implémentation (JavaScript)**
```javascript
async function authentifier(email, motDePasse) {
  try {
    const response = await fetch('http://localhost:5004/api/Utilisateur/authentifier', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify({
        emailOuTelephone: email,
        motDePasse: motDePasse
      })
    });

    if (response.ok) {
      const data = await response.json();
      // Stocker les informations utilisateur
      localStorage.setItem('user', JSON.stringify(data.utilisateur));
      return data;
    } else {
      const error = await response.json();
      throw new Error(error.message);
    }
  } catch (error) {
    console.error('Erreur d\'authentification:', error);
    throw error;
  }
}
```

---

## 👥 **Gestion des Utilisateurs**

### **1. Lister tous les utilisateurs**
```http
GET /api/Utilisateur
```

**Réponse :**
```json
[
  {
    "idUtilisateur": 1,
    "referenceUtilisateur": "bad9ac94-caf4-475f-abd6-f266150b864c",
    "nomUtilisateur": "Super",
    "postNomUtilisateur": "Admin",
    "prenomUtilisateur": "Admin",
    "email": "superadmin@kansaakademia.cd",
    "telephone": "+243999999999",
    "statut": true,
    "idRole": 1,
    "nomRole": "Super-Admin"
  }
]
```

### **2. Obtenir un utilisateur par ID**
```http
GET /api/Utilisateur/{id}
```

### **3. Créer un utilisateur**
```http
POST /api/Utilisateur
```

**Requête :**
```json
{
  "nomUtilisateur": "John",
  "postNomUtilisateur": "Doe",
  "prenomUtilisateur": "John",
  "email": "john.doe@example.com",
  "telephone": "+243123456789",
  "motDePasseHash": "motdepasse123",
  "idRole": 4,
  "idUniversite": 1
}
```

### **4. Modifier un utilisateur**
```http
PUT /api/Utilisateur/{id}
```

### **5. Supprimer un utilisateur**
```http
DELETE /api/Utilisateur/{id}
```

---

## 🏛️ **Gestion Académique**

### **Universités**
```http
GET /api/Universite          # Liste des universités
GET /api/Universite/{id}     # Université par ID
```

### **Sites/Écoles**
```http
GET /api/Site               # Liste des sites
GET /api/Site/{id}          # Site par ID
```

### **Facultés**
```http
GET /api/Faculte            # Liste des facultés
GET /api/Faculte/{id}       # Faculté par ID
```

### **Promotions**
```http
GET /api/Promotion          # Liste des promotions
GET /api/Promotion/{id}     # Promotion par ID
```

### **Cours**
```http
GET /api/Cours              # Liste des cours
GET /api/Cours/{id}         # Cours par ID
```

### **Étudiants**
```http
GET /api/Etudiant           # Liste des étudiants
GET /api/Etudiant/{id}      # Étudiant par ID
```

---

## 🎭 **Rôles et Permissions**

### **Rôles Disponibles**
```http
GET /api/Role
```

**Réponse :**
```json
[
  {"idRole": 1, "nom": "Super-Admin"},
  {"idRole": 2, "nom": "Admin"},
  {"idRole": 3, "nom": "Enseignant"},
  {"idRole": 4, "nom": "Etudiant"},
  {"idRole": 5, "nom": "Parent"}
]
```

### **Gestion des Permissions**
```javascript
function hasPermission(userRole, requiredRole) {
  const roleHierarchy = {
    1: 5, // Super-Admin (niveau 5)
    2: 4, // Admin (niveau 4)
    3: 3, // Enseignant (niveau 3)
    4: 2, // Étudiant (niveau 2)
    5: 1  // Parent (niveau 1)
  };
  
  return roleHierarchy[userRole] >= roleHierarchy[requiredRole];
}
```

---

## 📚 **Exemples d'Intégration**

### **React.js**
```jsx
import React, { useState, useEffect } from 'react';

function UtilisateurList() {
  const [utilisateurs, setUtilisateurs] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchUtilisateurs();
  }, []);

  const fetchUtilisateurs = async () => {
    try {
      const response = await fetch('http://localhost:5004/api/Utilisateur');
        const data = await response.json();
      setUtilisateurs(data);
      } catch (error) {
      console.error('Erreur:', error);
      } finally {
        setLoading(false);
      }
    };

  if (loading) return <div>Chargement...</div>;

  return (
    <div>
      <h2>Liste des Utilisateurs</h2>
      {utilisateurs.map(user => (
        <div key={user.idUtilisateur}>
          <h3>{user.nomUtilisateur} {user.postNomUtilisateur}</h3>
          <p>Email: {user.email}</p>
          <p>Rôle: {user.nomRole}</p>
        </div>
      ))}
    </div>
  );
}

export default UtilisateurList;
```

### **Vue.js**
```vue
<template>
  <div>
    <h2>Liste des Utilisateurs</h2>
    <div v-if="loading">Chargement...</div>
    <div v-else>
      <div v-for="user in utilisateurs" :key="user.idUtilisateur">
        <h3>{{ user.nomUtilisateur }} {{ user.postNomUtilisateur }}</h3>
        <p>Email: {{ user.email }}</p>
        <p>Rôle: {{ user.nomRole }}</p>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  data() {
    return {
      utilisateurs: [],
      loading: true
    }
  },
  async mounted() {
    try {
      const response = await fetch('http://localhost:5004/api/Utilisateur');
      this.utilisateurs = await response.json();
    } catch (error) {
      console.error('Erreur:', error);
    } finally {
      this.loading = false;
    }
  }
}
</script>
```

### **Angular**
```typescript
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';

interface Utilisateur {
  idUtilisateur: number;
  nomUtilisateur: string;
  postNomUtilisateur: string;
  email: string;
  nomRole: string;
}

@Component({
  selector: 'app-utilisateur-list',
  template: `
    <div>
      <h2>Liste des Utilisateurs</h2>
      <div *ngIf="loading">Chargement...</div>
      <div *ngFor="let user of utilisateurs">
        <h3>{{ user.nomUtilisateur }} {{ user.postNomUtilisateur }}</h3>
        <p>Email: {{ user.email }}</p>
        <p>Rôle: {{ user.nomRole }}</p>
      </div>
    </div>
  `
})
export class UtilisateurListComponent implements OnInit {
  utilisateurs: Utilisateur[] = [];
  loading = true;

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.http.get<Utilisateur[]>('http://localhost:5004/api/Utilisateur')
      .subscribe(
        data => {
          this.utilisateurs = data;
          this.loading = false;
        },
        error => {
          console.error('Erreur:', error);
          this.loading = false;
        }
      );
  }
}
```

---

## 🛠️ **Gestion des Erreurs**

### **Codes de Statut HTTP**
- **200** : Succès
- **201** : Créé avec succès
- **400** : Requête invalide
- **401** : Non autorisé
- **404** : Non trouvé
- **500** : Erreur serveur

### **Gestion d'Erreurs (JavaScript)**
```javascript
async function handleApiCall(url, options = {}) {
  try {
    const response = await fetch(url, {
      headers: {
        'Content-Type': 'application/json',
        ...options.headers
      },
      ...options
    });

    if (!response.ok) {
      const errorData = await response.json();
      throw new Error(`Erreur ${response.status}: ${errorData.message || 'Erreur inconnue'}`);
    }

    return await response.json();
  } catch (error) {
    console.error('Erreur API:', error);
    throw error;
  }
}
```

---

## 🔒 **Sécurité et Bonnes Pratiques**

### **1. Stockage des Tokens**
```javascript
// Stocker les informations utilisateur
localStorage.setItem('user', JSON.stringify(userData));

// Récupérer les informations utilisateur
const user = JSON.parse(localStorage.getItem('user'));

// Vérifier si l'utilisateur est connecté
function isAuthenticated() {
  return localStorage.getItem('user') !== null;
}
```

### **2. Gestion des Sessions**
```javascript
// Déconnexion
function logout() {
  localStorage.removeItem('user');
  window.location.href = '/login';
}

// Vérifier l'expiration de session
function checkSession() {
  const user = JSON.parse(localStorage.getItem('user'));
  if (!user) {
    logout();
    return false;
  }
  return true;
}
```

### **3. Validation des Données**
```javascript
function validateEmail(email) {
  const re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return re.test(email);
}

function validatePhone(phone) {
  const re = /^\+?[1-9]\d{1,14}$/;
  return re.test(phone);
}
```

---

## 📱 **Responsive Design**

### **Breakpoints Recommandés**
```css
/* Mobile */
@media (max-width: 768px) {
  .api-container {
    padding: 10px;
  }
}

/* Tablet */
@media (min-width: 769px) and (max-width: 1024px) {
  .api-container {
    padding: 20px;
  }
}

/* Desktop */
@media (min-width: 1025px) {
  .api-container {
    padding: 30px;
  }
}
```

---

## 🧪 **Tests et Débogage**

### **Test des Endpoints**
```javascript
// Fonction de test générique
async function testEndpoint(method, url, body = null) {
  console.log(`Testing ${method} ${url}`);
  
  try {
    const options = {
      method,
      headers: { 'Content-Type': 'application/json' }
    };
    
    if (body) {
      options.body = JSON.stringify(body);
    }
    
    const response = await fetch(url, options);
    const data = await response.json();
    
    console.log(`✅ ${method} ${url} - Status: ${response.status}`);
    console.log('Response:', data);
    
    return { success: true, data, status: response.status };
  } catch (error) {
    console.error(`❌ ${method} ${url} - Error:`, error);
    return { success: false, error };
  }
}

// Tests
testEndpoint('GET', 'http://localhost:5004/api/Utilisateur');
testEndpoint('GET', 'http://localhost:5004/api/Role');
testEndpoint('POST', 'http://localhost:5004/api/Utilisateur/authentifier', {
  emailOuTelephone: 'superadmin@kansaakademia.cd',
  motDePasse: 'Super-Admin'
});
```

---

## 📋 **Checklist d'Intégration**

### **Avant de Commencer**
- [ ] L'API est démarrée (`dotnet run`)
- [ ] L'URL de base est correcte
- [ ] Les CORS sont configurés
- [ ] La documentation Swagger est accessible

### **Intégration de Base**
- [ ] Authentification implémentée
- [ ] Gestion des erreurs
- [ ] Stockage des données utilisateur
- [ ] Navigation basée sur les rôles

### **Fonctionnalités Avancées**
- [ ] CRUD complet des entités
- [ ] Pagination des listes
- [ ] Recherche et filtres
- [ ] Upload de fichiers
- [ ] Notifications en temps réel

---

## 🆘 **Support et Aide**

### **Ressources Utiles**
- **Documentation Swagger** : `http://localhost:5004/swagger`
- **Tests automatisés** : `.\test-api-complete.ps1`
- **Rapport détaillé** : `RAPPORT_FINAL_API.md`

### **Problèmes Courants**
1. **Erreur CORS** : Vérifiez la configuration CORS dans l'API
2. **Erreur 500** : Vérifiez que l'API est démarrée
3. **Erreur 401** : Vérifiez les credentials d'authentification
4. **Erreur 404** : Vérifiez l'URL de l'endpoint

### **Contact**
Pour toute question ou problème, consultez la documentation Swagger ou les logs de l'API.

---

*Documentation générée pour l'API Akademia - Système de Gestion Scolaire*