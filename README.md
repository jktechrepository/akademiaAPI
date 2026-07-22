# akademia API - Système de Gestion Scolaire

## Description
API REST pour la gestion d'un système scolaire complet, développée avec ASP.NET Core, Entity Framework Core et SQL Server.

## Structure du Projet

### 📁 Models
Contient tous les modèles de données avec leurs propriétés de navigation et attributs de validation :

- **Etudiant.cs** - Gestion des étudiants
- **Site.cs** - Gestion des écoles
- **Classe.cs** - Gestion des classes
- **Utilisateur.cs** - Gestion des utilisateurs
- **Tuteur.cs** - Gestion des tuteurs
- **Inscription.cs** - Gestion des inscriptions
- **Note.cs** - Gestion des notes
- **Cours.cs** - Gestion des cours
- **Message.cs** - Gestion des messages
- **Presence.cs** - Gestion des présences
- **Vacation.cs** - Gestion des Vacations
- **Enseignant.cs** - Gestion des enseignants
- **AnneeAccademique.cs** - Gestion des années scolaires
- **Frais.cs** - Gestion des frais
- **Paiement.cs** - Gestion des paiements
- **Role.cs** - Gestion des rôles
- **Section.cs** - Gestion des sections
- **Option.cs** - Gestion des options
- **GroupeMessage.cs** - Gestion des groupes de messages
- **Document.cs** - Gestion des documents
- **RessourcePedagogique.cs** - Gestion des ressources pédagogiques
- **Evaluation.cs** - Gestion des évaluations
- **Adresse.cs** - Classe abstraite pour les adresses

### 📁 Services/Repositories
Contient les interfaces et implémentations des repositories :

#### Interfaces
- **IEtudiantRepository.cs** - Interface pour la gestion des étudiants
- **ISiteRepository.cs** - Interface pour la gestion des écoles
- **IClasseRepository.cs** - Interface pour la gestion des classes
- **IUtilisateurRepository.cs** - Interface pour la gestion des utilisateurs

#### Services
- **EtudiantService.cs** - Implémentation du service des étudiants
- **SiteService.cs** - Implémentation du service des écoles
- **ClasseService.cs** - Implémentation du service des classes
- **UtilisateurService.cs** - Implémentation du service des utilisateurs

### 📁 Controllers
Contient les contrôleurs API REST :

- **EtudiantController.cs** - Endpoints pour la gestion des étudiants
- **SiteController.cs** - Endpoints pour la gestion des écoles
- **ClasseController.cs** - Endpoints pour la gestion des classes
- **UtilisateurController.cs** - Endpoints pour la gestion des utilisateurs

### 📁 Data
Contient le contexte de base de données :

- **akademiaDbContext.cs** - Contexte Entity Framework avec toutes les relations

## Fonctionnalités Principales

### 🔐 Authentification
- Gestion des utilisateurs avec rôles
- Authentification par email/mot de passe
- Hachage sécurisé des mots de passe

### 👥 Gestion des Utilisateurs
- CRUD complet pour les utilisateurs
- Gestion des rôles (Enseignant, Étudiant, Parent, etc.)
- Association aux écoles

### 🏫 Gestion des Écoles
- CRUD complet pour les écoles
- Gestion des classes par école
- Gestion des utilisateurs par école

### 📚 Gestion des Classes
- CRUD complet pour les classes
- Association aux sections et options
- Gestion des étudiants par classe
- Gestion des cours par classe

### 👨‍🎓 Gestion des Étudiants
- CRUD complet pour les étudiants
- Association aux classes et tuteurs
- Gestion des notes et présences
- Gestion des paiements

### 📊 Gestion Académique
- Gestion des notes et évaluations
- Gestion des présences
- Gestion des cours et ressources pédagogiques
- Gestion des Vacations

### 💰 Gestion Financière
- Gestion des frais par classe
- Gestion des paiements
- Suivi des transactions

### 💬 Messagerie
- Gestion des messages entre utilisateurs
- Gestion des groupes de messages
- Système de messagerie interne

## Configuration

### Base de Données
Le projet utilise SQL Server avec Entity Framework Core. La chaîne de connexion doit être configurée dans `appsettings.json` :

```json
{
  "ConnectionStrings": {
    "HotelConnection": "Server=your_server;Database=akademiaDB;Trusted_Connection=true;TrustServerCertificate=true;"
  }
}
```

### Ports
L'API écoute sur :
- HTTP: `http://0.0.0.0:5500`
- HTTPS: `https://0.0.0.0:7155`

## Endpoints API

### Étudiants
- `GET /api/Etudiant` - Récupérer tous les étudiants
- `GET /api/Etudiant/{id}` - Récupérer un étudiant par ID
- `GET /api/Etudiant/reference/{reference}` - Récupérer un étudiant par référence
- `GET /api/Etudiant/classe/{idClasse}` - Récupérer les étudiants d'une classe
- `GET /api/Etudiant/tuteur/{idTuteur}` - Récupérer les étudiants d'un tuteur
- `POST /api/Etudiant` - Créer un nouvel étudiant
- `PUT /api/Etudiant/{id}` - Mettre à jour un étudiant
- `DELETE /api/Etudiant/{id}` - Supprimer un étudiant

### Écoles
- `GET /api/Site` - Récupérer toutes les écoles
- `GET /api/Site/{id}` - Récupérer une école par ID
- `GET /api/Site/{id}/classes` - Récupérer les classes d'une école
- `GET /api/Site/{id}/utilisateurs` - Récupérer les utilisateurs d'une école
- `POST /api/Site` - Créer une nouvelle école
- `PUT /api/Site/{id}` - Mettre à jour une école
- `DELETE /api/Site/{id}` - Supprimer une école

### Classes
- `GET /api/Classe` - Récupérer toutes les classes
- `GET /api/Classe/{id}` - Récupérer une classe par ID
- `GET /api/Classe/site/{idSite}` - Récupérer les classes d'un site
- `GET /api/Classe/section/{idSection}` - Récupérer les classes d'une section
- `GET /api/Classe/option/{idOption}` - Récupérer les classes d'une option
- `GET /api/Classe/{id}/etudiants` - Récupérer les étudiants d'une classe
- `GET /api/Classe/{id}/cours` - Récupérer les cours d'une classe
- `POST /api/Classe` - Créer une nouvelle classe
- `PUT /api/Classe/{id}` - Mettre à jour une classe
- `DELETE /api/Classe/{id}` - Supprimer une classe

### Utilisateurs
- `GET /api/Utilisateur` - Récupérer tous les utilisateurs
- `GET /api/Utilisateur/{id}` - Récupérer un utilisateur par ID
- `GET /api/Utilisateur/email/{email}` - Récupérer un utilisateur par email
- `GET /api/Utilisateur/reference/{reference}` - Récupérer un utilisateur par référence
- `GET /api/Utilisateur/role/{idRole}` - Récupérer les utilisateurs d'un rôle
- `GET /api/Utilisateur/site/{idSite}` - Récupérer les utilisateurs d'un site
- `POST /api/Utilisateur` - Créer un nouvel utilisateur
- `POST /api/Utilisateur/authenticate` - Authentifier un utilisateur
- `PUT /api/Utilisateur/{id}` - Mettre à jour un utilisateur
- `DELETE /api/Utilisateur/{id}` - Supprimer un utilisateur

## Attributs de Validation

Tous les modèles utilisent les attributs de validation suivants :
- `[Required]` - Champs obligatoires
- `[MaxLength]` - Longueur maximale
- `[EmailAddress]` - Validation d'email
- `[Phone]` - Validation de téléphone
- `[Range]` - Validation de plage de valeurs
- `[JsonIgnore]` - Exclusion de la sérialisation JSON
- `[ValidateNever]` - Exclusion de la validation

## Relations de Base de Données

Le contexte Entity Framework configure toutes les relations entre les entités avec les comportements de suppression appropriés :
- **Cascade** - Suppression en cascade pour les relations parent-enfant
- **SetNull** - Mise à null de la clé étrangère lors de la suppression

## Technologies Utilisées

- **ASP.NET Core 7.0+**
- **Entity Framework Core**
- **SQL Server**
- **AutoMapper** (pour les mappings)
- **Swagger/OpenAPI** (documentation API)

## Installation et Démarrage

1. Cloner le repository
2. Configurer la chaîne de connexion dans `appsettings.json`
3. Exécuter les migrations Entity Framework
4. Lancer l'application

```bash
dotnet restore
dotnet build
dotnet run
```

L'API sera accessible sur `http://192.168.43.139:5500` et la documentation Swagger sur `http://192.168.43.139:5500/swagger`.
