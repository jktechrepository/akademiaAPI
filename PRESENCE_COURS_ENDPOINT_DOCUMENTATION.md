# 📚 Documentation de l'endpoint GET /api/Presence/cours/{idCours}

## ✅ Implémentation Réussie

L'endpoint `GET /api/Presence/cours/{idCours}` a été ajouté avec succès à l'API Akademia.

## 🎯 Description

Cet endpoint permet de récupérer toutes les **présences** enregistrées pour un **cours spécifique** en passant l'identifiant du cours (`idCours`).

## 📋 Détails Techniques

### **URL**
```
GET https://localhost:7104/api/Presence/cours/{idCours}
```

### **Paramètres**
| Paramètre | Type | Obligatoire | Description |
|-----------|------|-------------|-------------|
| `idCours` | int | Oui | L'identifiant unique du cours |

### **Réponse**
- **Type** : `IEnumerable<Presence>`
- **Code HTTP** : `200 OK`
- **Format** : JSON

### **Exemple de Réponse**
```json
[
  {
    "idPresence": 1,
    "idEtudiant": 5,
    "idSeance": 12,
    "dateDuJour": "2025-10-12T00:00:00",
    "heureArrivee": "08:30:00",
    "statutPresence": "Présent",
    "latitude": "12.345678",
    "longitute": "23.456789",
    "statut": true,
    "etudiant": {
      "idEtudiant": 5,
      "nom": "Dupont",
      "prenom": "Jean",
      "matricule": "ETU20250001"
    },
    "seance": {
      "idSeance": 12,
      "dateSeance": "2025-10-12T00:00:00",
      "heureDebut": "08:00:00",
      "heureFin": "10:00:00",
      "idCours": 1
    }
  },
  ...
]
```

## 🔧 Implémentation

### **1. Interface (IPresenceRepository.cs)**
```csharp
Task<IEnumerable<Presence>> GetByCoursAsync(int idCours);
```

### **2. Service (PresenceService.cs)**
```csharp
public async Task<IEnumerable<Presence>> GetByCoursAsync(int idCours)
{
    return await _context.Presences
        .Include(p => p.Etudiant)
        .Include(p => p.Seance)
            .ThenInclude(s => s.Cours)
        .Where(p => p.Seance.IdCours == idCours)
        .Where(p => p.Statut == true)
        .OrderByDescending(p => p.DateDuJour)
        .ToListAsync();
}
```

### **3. Contrôleur (PresenceController.cs)**
```csharp
// GET: api/Presence/cours/5
[HttpGet("cours/{idCours}")]
public async Task<ActionResult<IEnumerable<Presence>>> GetPresencesByCours(int idCours)
{
    var presences = await _presenceRepository.GetByCoursAsync(idCours);
    return Ok(presences);
}
```

## 🔐 Authentification

⚠️ **Cet endpoint nécessite une authentification JWT**

Pour accéder à cet endpoint, vous devez :

1. **S'authentifier** d'abord via `/api/Utilisateur/authentifier`
2. **Récupérer le token** JWT dans la réponse
3. **Inclure le token** dans l'en-tête Authorization : `Bearer {token}`

### **Exemple avec curl**
```bash
# Étape 1: Authentification
curl -X POST https://localhost:7104/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{"emailOuTelephone":"jk2025","motDePasse":"Admin","fcmToken":"test","deviceType":"Web"}'

# Étape 2: Utiliser le token pour accéder à l'endpoint
curl -X GET https://localhost:7104/api/Presence/cours/1 \
  -H "Authorization: Bearer {VOTRE_TOKEN_ICI}"
```

## 🧪 Tests

### **Test avec Swagger UI** (Recommandé)
1. Ouvrez `https://localhost:7104/swagger`
2. Authentifiez-vous via `/api/Utilisateur/authentifier`
3. Cliquez sur le cadenas 🔒 en haut à droite
4. Entrez `Bearer {VOTRE_TOKEN}` et cliquez "Authorize"
5. Testez l'endpoint `/api/Presence/cours/{idCours}`

### **Test avec le fichier HTTP**
Utilisez le fichier `test-presence-cours.http` :
```http
GET https://localhost:7104/api/Presence/cours/1
Authorization: Bearer {VOTRE_TOKEN}
```

## 📊 Logique Métier

- **Filtrage par cours** : Seules les présences liées aux séances du cours spécifié sont retournées
- **Filtrage par statut** : Seules les présences actives (`Statut = true`) sont incluses
- **Tri** : Les résultats sont triés par date du jour décroissante (les plus récentes en premier)
- **Eager Loading** : Les données de l'étudiant, de la séance et du cours sont chargées automatiquement

## 🔗 Relations

```
Cours (1) --> (*) Seance (1) --> (*) Presence (*) <-- (1) Etudiant
```

Pour récupérer les présences d'un cours, le système :
1. Récupère toutes les **Seances** associées au cours via `IdCours`
2. Pour chaque séance, récupère les **Presences** via `IdSeance`
3. Inclut les informations de l'**Etudiant** pour chaque présence

## ✅ État Actuel

- ✅ Interface définie
- ✅ Service implémenté
- ✅ Endpoint ajouté au contrôleur
- ✅ Compilation réussie
- ✅ Authentification JWT activée
- ⏳ Tests en attente du redémarrage de l'application

## 🚀 Prochaines Étapes

Pour utiliser l'endpoint :
1. Démarrez l'application : `dotnet run`
2. Accédez à Swagger : `https://localhost:7104/swagger`
3. Authentifiez-vous
4. Testez l'endpoint avec différents IDs de cours

L'endpoint est **prêt à l'emploi** ! 🎉

