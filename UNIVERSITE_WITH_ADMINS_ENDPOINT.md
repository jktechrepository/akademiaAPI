# Endpoint GET /api/Universite/{id} avec Utilisateurs Admin

## Description
L'endpoint `GET /api/Universite/{id}` a été amélioré pour inclure automatiquement la liste des utilisateurs ayant le rôle "Admin" associés à l'université demandée.

## URL
```
GET /api/Universite/{id}
```

## Paramètres
- `id` (int) : ID de l'université à récupérer

## Réponse
L'endpoint retourne maintenant un objet contenant :

### Structure de la réponse
```json
{
  "universite": {
    "idUniversite": 1,
    "nomUniversite": "Université de Kinshasa",
    "description": "Description de l'université",
    "emailContact": "contact@unikin.cd",
    "telephone": "+243123456789",
    "siteWeb": "https://www.unikin.cd",
    "logo": "url_du_logo",
    "statut": true,
    "dateCreation": "2025-01-01T00:00:00",
    "sites": [
      {
        "idSite": 1,
        "nomSite": "Campus Principal",
        "adresse": "Avenue des Universités",
        "telephone": "+243123456789",
        "email": "campus@unikin.cd",
        "statut": true,
        "dateCreation": "2025-01-01T00:00:00"
      }
    ]
  },
  "adminUsers": [
    {
      "idUtilisateur": 1,
      "nomUtilisateur": "Admin",
      "postNomUtilisateur": "Université",
      "prenomUtilisateur": "Principal",
      "email": "admin@unikin.cd",
      "telephone": "+243123456789",
      "defaultUsername": "admin2025",
      "statut": true,
      "dateCreation": "2025-01-01T00:00:00",
      "role": "Admin"
    }
  ]
}
```

## Fonctionnalités

### 1. Informations de l'Université
- Toutes les informations de base de l'université
- Liste des sites associés avec leurs détails complets

### 2. Utilisateurs Administrateurs
- **Filtrage automatique** : Seuls les utilisateurs avec le rôle "Admin" sont retournés
- **Tri** : Les administrateurs sont triés par nom, puis post-nom, puis prénom
- **Statut actif** : Seuls les utilisateurs avec `statut = true` sont inclus
- **Informations complètes** : Email, téléphone, DefaultUsername, etc.

### 3. Eager Loading
- Les relations `Role` et `Universite` sont chargées automatiquement
- Optimisation des performances avec un seul appel à la base de données

## Cas d'usage

### 1. Interface d'administration
```javascript
// Récupérer une université avec ses administrateurs
const response = await fetch('/api/Universite/1', {
  headers: { 'Authorization': 'Bearer ' + token }
});
const data = await response.json();

// Afficher les informations de l'université
console.log('Université:', data.universite.nomUniversite);
console.log('Sites:', data.universite.sites.length);

// Afficher les administrateurs
data.adminUsers.forEach(admin => {
  console.log(`Admin: ${admin.nomUtilisateur} ${admin.email}`);
});
```

### 2. Gestion des permissions
```javascript
// Vérifier si un utilisateur est admin de cette université
const isAdmin = data.adminUsers.some(admin => 
  admin.idUtilisateur === currentUserId
);
```

## Gestion des erreurs

### Université non trouvée
```json
{
  "message": "Université avec l'ID 999 non trouvée."
}
```

### Réponse HTTP : 404 Not Found

## Authentification
- **Optionnelle** : L'endpoint fonctionne sans authentification
- **Recommandée** : Utiliser un token JWT pour les applications frontend

## Performance
- **Optimisé** : Un seul appel à la base de données
- **Eager Loading** : Toutes les relations nécessaires sont chargées
- **Tri en base** : Le tri des administrateurs se fait au niveau SQL

## Exemple de test

### Avec curl
```bash
curl -X GET "https://localhost:7104/api/Universite/1" \
  -H "Authorization: Bearer YOUR_TOKEN" \
  -H "Content-Type: application/json"
```

### Avec PowerShell
```powershell
$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}
$response = Invoke-RestMethod -Uri "https://localhost:7104/api/Universite/1" -Method Get -Headers $headers
```

## Fichiers modifiés
1. `Controllers/UniversiteController.cs` - Méthode `GetUniversite` modifiée
2. `Services/Repositories/IUniversiteRepository.cs` - Interface étendue
3. `Services/UniversiteService.cs` - Nouvelle méthode `GetAdminUsersAsync`

## Tests
- Fichier de test : `test-universite-with-admins.http`
- Script PowerShell : `test-universite-admins.ps1`
