// Configuration pour l'intégration frontend de l'API Akademia
// Copiez ce fichier dans votre projet frontend et adaptez selon vos besoins

const AkademiaConfig = {
  // URLs de l'API
  api: {
    // Développement
    development: {
      baseURL: 'http://localhost:5004/api',
      swaggerURL: 'http://localhost:5004/swagger'
    },
    // Production (à adapter selon votre déploiement)
    production: {
      baseURL: 'https://votre-domaine.com/api',
      swaggerURL: 'https://votre-domaine.com/swagger'
    }
  },

  // Configuration de l'environnement
  environment: process.env.NODE_ENV || 'development',

  // Obtenir l'URL de base selon l'environnement
  getBaseURL() {
    return this.environment === 'production' 
      ? this.api.production.baseURL 
      : this.api.development.baseURL;
  },

  // Obtenir l'URL Swagger selon l'environnement
  getSwaggerURL() {
    return this.environment === 'production' 
      ? this.api.production.swaggerURL 
      : this.api.development.swaggerURL;
  },

  // Configuration des headers par défaut
  defaultHeaders: {
    'Content-Type': 'application/json',
    'Accept': 'application/json'
  },

  // Configuration des timeouts
  timeouts: {
    request: 30000, // 30 secondes
    upload: 60000   // 60 secondes pour les uploads
  },

  // Configuration de la pagination
  pagination: {
    defaultPageSize: 20,
    maxPageSize: 100
  },

  // Configuration des rôles
  roles: {
    SUPER_ADMIN: 1,
    ADMIN: 2,
    ENSEIGNANT: 3,
    ETUDIANT: 4,
    PARENT: 5
  },

  // Hiérarchie des rôles (pour les permissions)
  roleHierarchy: {
    1: 5, // Super-Admin (niveau 5)
    2: 4, // Admin (niveau 4)
    3: 3, // Enseignant (niveau 3)
    4: 2, // Étudiant (niveau 2)
    5: 1  // Parent (niveau 1)
  },

  // Vérifier si un utilisateur a une permission
  hasPermission(userRole, requiredRole) {
    return this.roleHierarchy[userRole] >= this.roleHierarchy[requiredRole];
  },

  // Configuration des messages d'erreur
  errorMessages: {
    NETWORK_ERROR: 'Erreur de connexion. Vérifiez votre connexion internet.',
    UNAUTHORIZED: 'Vous n\'êtes pas autorisé à effectuer cette action.',
    NOT_FOUND: 'Ressource non trouvée.',
    SERVER_ERROR: 'Erreur du serveur. Veuillez réessayer plus tard.',
    VALIDATION_ERROR: 'Les données fournies ne sont pas valides.'
  },

  // Configuration des endpoints
  endpoints: {
    // Authentification
    AUTH: {
      LOGIN: '/Utilisateur/authentifier',
      LOGOUT: '/Utilisateur/deconnecter'
    },
    
    // Utilisateurs
    USERS: {
      LIST: '/Utilisateur',
      GET: (id) => `/Utilisateur/${id}`,
      CREATE: '/Utilisateur',
      UPDATE: (id) => `/Utilisateur/${id}`,
      DELETE: (id) => `/Utilisateur/${id}`
    },
    
    // Rôles
    ROLES: {
      LIST: '/Role',
      GET: (id) => `/Role/${id}`
    },
    
    // Universités
    UNIVERSITIES: {
      LIST: '/Universite',
      GET: (id) => `/Universite/${id}`
    },
    
    // Sites
    SITES: {
      LIST: '/Site',
      GET: (id) => `/Site/${id}`
    },
    
    // Facultés
    FACULTIES: {
      LIST: '/Faculte',
      GET: (id) => `/Faculte/${id}`
    },
    
    // Promotions
    PROMOTIONS: {
      LIST: '/Promotion',
      GET: (id) => `/Promotion/${id}`
    },
    
    // Cours
    COURSES: {
      LIST: '/Cours',
      GET: (id) => `/Cours/${id}`
    },
    
    // Étudiants
    STUDENTS: {
      LIST: '/Etudiant',
      GET: (id) => `/Etudiant/${id}`
    }
  },

  // Configuration du cache
  cache: {
    enabled: true,
    ttl: 300000, // 5 minutes
    maxSize: 100 // Nombre maximum d'éléments en cache
  },

  // Configuration des logs
  logging: {
    enabled: process.env.NODE_ENV === 'development',
    level: 'info' // debug, info, warn, error
  }
};

// Export pour les modules ES6
if (typeof module !== 'undefined' && module.exports) {
  module.exports = AkademiaConfig;
}

// Export pour les modules CommonJS
if (typeof exports !== 'undefined') {
  exports.AkademiaConfig = AkademiaConfig;
}

// Export global pour le navigateur
if (typeof window !== 'undefined') {
  window.AkademiaConfig = AkademiaConfig;
}
