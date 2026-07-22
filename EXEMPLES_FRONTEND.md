# 💻 Exemples Pratiques Frontend - API Akademia

## 🚀 **Exemples Prêts à Utiliser**

### **1. Service API Complet (JavaScript/TypeScript)**

```javascript
// apiService.js
class AkademiaAPI {
  constructor(baseURL = 'http://localhost:5004/api') {
    this.baseURL = baseURL;
    this.token = localStorage.getItem('token');
  }

  // Headers par défaut
  getHeaders() {
    return {
      'Content-Type': 'application/json',
      ...(this.token && { 'Authorization': `Bearer ${this.token}` })
    };
  }

  // Méthode générique pour les appels API
  async request(endpoint, options = {}) {
    const url = `${this.baseURL}${endpoint}`;
    const config = {
      headers: this.getHeaders(),
      ...options
    };

    try {
      const response = await fetch(url, config);
      
      if (!response.ok) {
        const errorData = await response.json();
        throw new Error(errorData.message || `Erreur ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error('Erreur API:', error);
      throw error;
    }
  }

  // === AUTHENTIFICATION ===
  async authentifier(email, motDePasse) {
    const data = await this.request('/Utilisateur/authentifier', {
      method: 'POST',
      body: JSON.stringify({ emailOuTelephone: email, motDePasse })
    });
    
    if (data.utilisateur) {
      this.token = data.token; // Si vous implémentez JWT
      localStorage.setItem('user', JSON.stringify(data.utilisateur));
      localStorage.setItem('token', this.token);
    }
    
    return data;
  }

  async deconnecter() {
    localStorage.removeItem('user');
    localStorage.removeItem('token');
    this.token = null;
  }

  // === UTILISATEURS ===
  async getUtilisateurs() {
    return this.request('/Utilisateur');
  }

  async getUtilisateur(id) {
    return this.request(`/Utilisateur/${id}`);
  }

  async creerUtilisateur(utilisateur) {
    return this.request('/Utilisateur', {
      method: 'POST',
      body: JSON.stringify(utilisateur)
    });
  }

  async modifierUtilisateur(id, utilisateur) {
    return this.request(`/Utilisateur/${id}`, {
      method: 'PUT',
      body: JSON.stringify(utilisateur)
    });
  }

  async supprimerUtilisateur(id) {
    return this.request(`/Utilisateur/${id}`, {
      method: 'DELETE'
    });
  }

  // === RÔLES ===
  async getRoles() {
    return this.request('/Role');
  }

  async getRole(id) {
    return this.request(`/Role/${id}`);
  }

  // === UNIVERSITÉS ===
  async getUniversites() {
    return this.request('/Universite');
  }

  async getUniversite(id) {
    return this.request(`/Universite/${id}`);
  }

  // === SITES ===
  async getSites() {
    return this.request('/Site');
  }

  async getSite(id) {
    return this.request(`/Site/${id}`);
  }

  // === FACULTÉS ===
  async getFacultes() {
    return this.request('/Faculte');
  }

  async getFaculte(id) {
    return this.request(`/Faculte/${id}`);
  }

  // === PROMOTIONS ===
  async getPromotions() {
    return this.request('/Promotion');
  }

  async getPromotion(id) {
    return this.request(`/Promotion/${id}`);
  }

  // === COURS ===
  async getCours() {
    return this.request('/Cours');
  }

  async getCours(id) {
    return this.request(`/Cours/${id}`);
  }

  // === ÉTUDIANTS ===
  async getEtudiants() {
    return this.request('/Etudiant');
  }

  async getEtudiant(id) {
    return this.request(`/Etudiant/${id}`);
  }
}

// Instance globale
const api = new AkademiaAPI();
```

### **2. Composant React - Liste des Utilisateurs**

```jsx
// UserList.jsx
import React, { useState, useEffect } from 'react';
import { api } from './apiService';

function UserList() {
  const [utilisateurs, setUtilisateurs] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    loadUtilisateurs();
  }, []);

  const loadUtilisateurs = async () => {
    try {
      setLoading(true);
      const data = await api.getUtilisateurs();
      setUtilisateurs(data);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm('Êtes-vous sûr de vouloir supprimer cet utilisateur ?')) {
      try {
        await api.supprimerUtilisateur(id);
        setUtilisateurs(utilisateurs.filter(u => u.idUtilisateur !== id));
      } catch (err) {
        setError(err.message);
      }
    }
  };

  if (loading) return <div className="loading">Chargement...</div>;
  if (error) return <div className="error">Erreur: {error}</div>;

  return (
    <div className="user-list">
      <h2>Liste des Utilisateurs</h2>
      <div className="users-grid">
        {utilisateurs.map(user => (
          <div key={user.idUtilisateur} className="user-card">
            <div className="user-info">
              <h3>{user.nomUtilisateur} {user.postNomUtilisateur}</h3>
              <p><strong>Email:</strong> {user.email}</p>
              <p><strong>Téléphone:</strong> {user.telephone}</p>
              <p><strong>Rôle:</strong> {user.nomRole}</p>
              <p><strong>Statut:</strong> {user.statut ? 'Actif' : 'Inactif'}</p>
            </div>
            <div className="user-actions">
              <button onClick={() => handleDelete(user.idUtilisateur)}>
                Supprimer
              </button>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

export default UserList;
```

### **3. Composant React - Authentification**

```jsx
// LoginForm.jsx
import React, { useState } from 'react';
import { api } from './apiService';

function LoginForm({ onLogin }) {
  const [formData, setFormData] = useState({
    email: '',
    motDePasse: ''
  });
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      const result = await api.authentifier(formData.email, formData.motDePasse);
      onLogin(result.utilisateur);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-form">
      <h2>Connexion</h2>
      <form onSubmit={handleSubmit}>
        <div className="form-group">
          <label>Email ou Téléphone:</label>
          <input
            type="text"
            name="email"
            value={formData.email}
            onChange={handleChange}
            required
          />
        </div>
        
        <div className="form-group">
          <label>Mot de passe:</label>
          <input
            type="password"
            name="motDePasse"
            value={formData.motDePasse}
            onChange={handleChange}
            required
          />
        </div>

        {error && <div className="error">{error}</div>}

        <button type="submit" disabled={loading}>
          {loading ? 'Connexion...' : 'Se connecter'}
        </button>
      </form>
    </div>
  );
}

export default LoginForm;
```

### **4. Composant Vue.js - Dashboard**

```vue
<!-- Dashboard.vue -->
<template>
  <div class="dashboard">
    <header class="dashboard-header">
      <h1>Dashboard Akademia</h1>
      <div class="user-info">
        <span>Bienvenue, {{ user.nomUtilisateur }}</span>
        <button @click="logout">Déconnexion</button>
      </div>
    </header>

    <div class="dashboard-content">
      <div class="stats-grid">
        <div class="stat-card">
          <h3>Utilisateurs</h3>
          <p class="stat-number">{{ stats.utilisateurs }}</p>
        </div>
        <div class="stat-card">
          <h3>Étudiants</h3>
          <p class="stat-number">{{ stats.etudiants }}</p>
        </div>
        <div class="stat-card">
          <h3>Cours</h3>
          <p class="stat-number">{{ stats.cours }}</p>
        </div>
        <div class="stat-card">
          <h3>Promotions</h3>
          <p class="stat-number">{{ stats.promotions }}</p>
        </div>
      </div>

      <div class="recent-activity">
        <h2>Activité Récente</h2>
        <div v-if="loading" class="loading">Chargement...</div>
        <div v-else class="activity-list">
          <div v-for="activity in activities" :key="activity.id" class="activity-item">
            <span class="activity-time">{{ formatDate(activity.date) }}</span>
            <span class="activity-description">{{ activity.description }}</span>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { api } from './apiService';

export default {
  name: 'Dashboard',
  data() {
    return {
      user: JSON.parse(localStorage.getItem('user') || '{}'),
      stats: {
        utilisateurs: 0,
        etudiants: 0,
        cours: 0,
        promotions: 0
      },
      activities: [],
      loading: true
    }
  },
  async mounted() {
    await this.loadStats();
    await this.loadActivities();
  },
  methods: {
    async loadStats() {
      try {
        const [utilisateurs, etudiants, cours, promotions] = await Promise.all([
          api.getUtilisateurs(),
          api.getEtudiants(),
          api.getCours(),
          api.getPromotions()
        ]);

        this.stats = {
          utilisateurs: utilisateurs.length,
          etudiants: etudiants.length,
          cours: cours.length,
          promotions: promotions.length
        };
      } catch (error) {
        console.error('Erreur lors du chargement des statistiques:', error);
      }
    },

    async loadActivities() {
      try {
        // Simuler des activités récentes
        this.activities = [
          { id: 1, date: new Date(), description: 'Nouvel utilisateur créé' },
          { id: 2, date: new Date(Date.now() - 3600000), description: 'Cours mis à jour' },
          { id: 3, date: new Date(Date.now() - 7200000), description: 'Étudiant inscrit' }
        ];
      } catch (error) {
        console.error('Erreur lors du chargement des activités:', error);
      } finally {
        this.loading = false;
      }
    },

    formatDate(date) {
      return new Intl.DateTimeFormat('fr-FR', {
        hour: '2-digit',
        minute: '2-digit'
      }).format(date);
    },

    logout() {
      api.deconnecter();
      this.$router.push('/login');
    }
  }
}
</script>

<style scoped>
.dashboard {
  padding: 20px;
}

.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
  padding-bottom: 20px;
  border-bottom: 1px solid #eee;
}

.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 20px;
  margin-bottom: 30px;
}

.stat-card {
  background: white;
  padding: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  text-align: center;
}

.stat-number {
  font-size: 2em;
  font-weight: bold;
  color: #007bff;
}

.activity-list {
  background: white;
  border-radius: 8px;
  padding: 20px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.activity-item {
  display: flex;
  justify-content: space-between;
  padding: 10px 0;
  border-bottom: 1px solid #eee;
}

.loading {
  text-align: center;
  padding: 20px;
  color: #666;
}
</style>
```

### **5. Service Angular - Gestion des Utilisateurs**

```typescript
// user.service.ts
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { map } from 'rxjs/operators';

export interface Utilisateur {
  idUtilisateur: number;
  nomUtilisateur: string;
  postNomUtilisateur: string;
  prenomUtilisateur: string;
  email: string;
  telephone: string;
  statut: boolean;
  idRole: number;
  nomRole: string;
}

export interface AuthResponse {
  message: string;
  utilisateur: Utilisateur;
}

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private baseURL = 'http://localhost:5004/api';
  private currentUserSubject = new BehaviorSubject<Utilisateur | null>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    // Charger l'utilisateur depuis le localStorage
    const savedUser = localStorage.getItem('user');
    if (savedUser) {
      this.currentUserSubject.next(JSON.parse(savedUser));
    }
  }

  get currentUser(): Utilisateur | null {
    return this.currentUserSubject.value;
  }

  get isAuthenticated(): boolean {
    return this.currentUser !== null;
  }

  // Authentification
  authentifier(email: string, motDePasse: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseURL}/Utilisateur/authentifier`, {
      emailOuTelephone: email,
      motDePasse: motDePasse
    }).pipe(
      map(response => {
        if (response.utilisateur) {
          localStorage.setItem('user', JSON.stringify(response.utilisateur));
          this.currentUserSubject.next(response.utilisateur);
        }
        return response;
      })
    );
  }

  deconnecter(): void {
    localStorage.removeItem('user');
    this.currentUserSubject.next(null);
  }

  // CRUD Utilisateurs
  getUtilisateurs(): Observable<Utilisateur[]> {
    return this.http.get<Utilisateur[]>(`${this.baseURL}/Utilisateur`);
  }

  getUtilisateur(id: number): Observable<Utilisateur> {
    return this.http.get<Utilisateur>(`${this.baseURL}/Utilisateur/${id}`);
  }

  creerUtilisateur(utilisateur: Partial<Utilisateur>): Observable<Utilisateur> {
    return this.http.post<Utilisateur>(`${this.baseURL}/Utilisateur`, utilisateur);
  }

  modifierUtilisateur(id: number, utilisateur: Partial<Utilisateur>): Observable<Utilisateur> {
    return this.http.put<Utilisateur>(`${this.baseURL}/Utilisateur/${id}`, utilisateur);
  }

  supprimerUtilisateur(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseURL}/Utilisateur/${id}`);
  }

  // Rôles
  getRoles(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseURL}/Role`);
  }

  // Vérification des permissions
  hasRole(roleId: number): boolean {
    return this.currentUser?.idRole === roleId;
  }

  hasPermission(requiredRole: number): boolean {
    if (!this.currentUser) return false;
    
    const roleHierarchy = {
      1: 5, // Super-Admin
      2: 4, // Admin
      3: 3, // Enseignant
      4: 2, // Étudiant
      5: 1  // Parent
    };
    
    return roleHierarchy[this.currentUser.idRole] >= roleHierarchy[requiredRole];
  }
}
```

### **6. Composant Angular - Liste des Utilisateurs**

```typescript
// user-list.component.ts
import { Component, OnInit } from '@angular/core';
import { UserService, Utilisateur } from './user.service';

@Component({
  selector: 'app-user-list',
  template: `
    <div class="user-list">
      <h2>Liste des Utilisateurs</h2>
      
      <div *ngIf="loading" class="loading">
        Chargement...
      </div>
      
      <div *ngIf="error" class="error">
        {{ error }}
      </div>
      
      <div *ngIf="!loading && !error" class="users-grid">
        <div *ngFor="let user of utilisateurs" class="user-card">
          <div class="user-info">
            <h3>{{ user.nomUtilisateur }} {{ user.postNomUtilisateur }}</h3>
            <p><strong>Email:</strong> {{ user.email }}</p>
            <p><strong>Téléphone:</strong> {{ user.telephone }}</p>
            <p><strong>Rôle:</strong> {{ user.nomRole }}</p>
            <p><strong>Statut:</strong> {{ user.statut ? 'Actif' : 'Inactif' }}</p>
          </div>
          <div class="user-actions">
            <button (click)="supprimerUtilisateur(user.idUtilisateur)">
              Supprimer
            </button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .users-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
      gap: 20px;
      margin-top: 20px;
    }
    
    .user-card {
      background: white;
      border: 1px solid #ddd;
      border-radius: 8px;
      padding: 20px;
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    
    .user-info h3 {
      margin: 0 0 10px 0;
      color: #333;
    }
    
    .user-info p {
      margin: 5px 0;
      color: #666;
    }
    
    .user-actions {
      margin-top: 15px;
    }
    
    .user-actions button {
      background: #dc3545;
      color: white;
      border: none;
      padding: 8px 16px;
      border-radius: 4px;
      cursor: pointer;
    }
    
    .loading, .error {
      text-align: center;
      padding: 20px;
    }
    
    .error {
      color: #dc3545;
    }
  `]
})
export class UserListComponent implements OnInit {
  utilisateurs: Utilisateur[] = [];
  loading = true;
  error: string | null = null;

  constructor(private userService: UserService) {}

  ngOnInit() {
    this.loadUtilisateurs();
  }

  loadUtilisateurs() {
    this.userService.getUtilisateurs().subscribe({
      next: (data) => {
        this.utilisateurs = data;
        this.loading = false;
      },
      error: (error) => {
        this.error = error.message;
        this.loading = false;
      }
    });
  }

  supprimerUtilisateur(id: number) {
    if (confirm('Êtes-vous sûr de vouloir supprimer cet utilisateur ?')) {
      this.userService.supprimerUtilisateur(id).subscribe({
        next: () => {
          this.utilisateurs = this.utilisateurs.filter(u => u.idUtilisateur !== id);
        },
        error: (error) => {
          this.error = error.message;
        }
      });
    }
  }
}
```

### **7. CSS pour le Style**

```css
/* styles.css */
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
  background-color: #f5f5f5;
  color: #333;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 20px;
}

/* Header */
.header {
  background: white;
  padding: 20px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  margin-bottom: 30px;
}

.header h1 {
  color: #007bff;
  margin-bottom: 10px;
}

/* Forms */
.form-group {
  margin-bottom: 20px;
}

.form-group label {
  display: block;
  margin-bottom: 5px;
  font-weight: bold;
}

.form-group input,
.form-group select,
.form-group textarea {
  width: 100%;
  padding: 10px;
  border: 1px solid #ddd;
  border-radius: 4px;
  font-size: 16px;
}

.form-group input:focus,
.form-group select:focus,
.form-group textarea:focus {
  outline: none;
  border-color: #007bff;
  box-shadow: 0 0 0 2px rgba(0,123,255,0.25);
}

/* Buttons */
.btn {
  padding: 10px 20px;
  border: none;
  border-radius: 4px;
  cursor: pointer;
  font-size: 16px;
  transition: background-color 0.3s;
}

.btn-primary {
  background: #007bff;
  color: white;
}

.btn-primary:hover {
  background: #0056b3;
}

.btn-danger {
  background: #dc3545;
  color: white;
}

.btn-danger:hover {
  background: #c82333;
}

.btn-success {
  background: #28a745;
  color: white;
}

.btn-success:hover {
  background: #218838;
}

/* Cards */
.card {
  background: white;
  border-radius: 8px;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
  padding: 20px;
  margin-bottom: 20px;
}

.card h3 {
  margin-bottom: 15px;
  color: #333;
}

/* Grid */
.grid {
  display: grid;
  gap: 20px;
}

.grid-2 {
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
}

.grid-3 {
  grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
}

.grid-4 {
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
}

/* Loading and Error States */
.loading {
  text-align: center;
  padding: 40px;
  color: #666;
  font-size: 18px;
}

.error {
  background: #f8d7da;
  color: #721c24;
  padding: 15px;
  border-radius: 4px;
  margin-bottom: 20px;
}

.success {
  background: #d4edda;
  color: #155724;
  padding: 15px;
  border-radius: 4px;
  margin-bottom: 20px;
}

/* Responsive */
@media (max-width: 768px) {
  .container {
    padding: 10px;
  }
  
  .grid {
    grid-template-columns: 1fr;
  }
  
  .header h1 {
    font-size: 24px;
  }
}

/* Animations */
.fade-in {
  animation: fadeIn 0.3s ease-in;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(20px); }
  to { opacity: 1; transform: translateY(0); }
}

.slide-in {
  animation: slideIn 0.3s ease-out;
}

@keyframes slideIn {
  from { transform: translateX(-100%); }
  to { transform: translateX(0); }
}
```

---

## 🎯 **Utilisation des Exemples**

1. **Copiez le code** dans vos fichiers
2. **Adaptez les URLs** selon votre environnement
3. **Personnalisez le style** selon vos besoins
4. **Testez** avec votre API

Ces exemples sont prêts à être utilisés et peuvent être adaptés selon vos besoins spécifiques !
