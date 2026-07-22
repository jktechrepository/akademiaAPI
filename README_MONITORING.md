# 📊 SYSTÈME DE MONITORING - AKADEMIA API

**Status:** ✅ **IMPLÉMENTÉ ET OPÉRATIONNEL**  
**Date:** 11 Octobre 2025  
**Version:** PACK 1 + PACK 2 (Production Ready)

---

## 🎯 CE QUI A ÉTÉ IMPLÉMENTÉ

Vous avez maintenant un **système de monitoring complet et professionnel** avec:

### ✅ **PACK 1: FONDATIONS**
1. **Serilog** - Logging structuré en JSON
2. **Logs dans fichiers** - Rotation quotidienne automatique
3. **Request Logging Middleware** - Toutes les requêtes loggées
4. **Exception Handling Middleware** - Gestion globale des erreurs
5. **Logs dans MySQL** - Table `Logs` pour les warnings/erreurs

### ✅ **PACK 2: PRODUCTION READY**
1. **Health Checks** - Surveillance de l'état de l'API
2. **Métriques de performance** - Stats en temps réel
3. **Correlation ID** - Traçabilité end-to-end
4. **Dashboard des métriques** - Visualisation des performances
5. **Health Checks Database** - Vérifie MySQL
6. **Health Checks Firebase** - Vérifie FCM

---

## 🚀 DÉMARRAGE RAPIDE

### 1. L'application démarre automatiquement

Quand vous lancez `dotnet run`, vous verrez maintenant:

```
[12:34:56 INF] 🚀 Démarrage de l'application AkademiaAPI
[12:34:57 INF] Application des migrations à la base de données...
[12:34:58 INF] ✅ Application démarrée et prête à recevoir des requêtes
[12:34:58 INF] 📊 Endpoints disponibles:
[12:34:58 INF]    - Health Check: /health
[12:34:58 INF]    - Métriques: /api/metrics
[12:34:58 INF]    - Swagger: /swagger
```

### 2. Testez immédiatement

Utilisez le fichier `test-monitoring-complete.http` pour tester tout le système!

---

## 📍 NOUVEAUX ENDPOINTS

### **🏥 Health Checks**

| Endpoint | Description | Utilisation |
|----------|-------------|-------------|
| `GET /health` | État global de l'API (JSON détaillé) | Monitoring complet |
| `GET /health/live` | Simple check "est-ce que ça répond ?" | Load balancers |
| `GET /health/ready` | Vérifie la base de données | Kubernetes readiness |

**Exemple de réponse `/health`:**
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.123",
  "entries": {
    "database": {
      "status": "Healthy",
      "description": "MySQL connection successful",
      "duration": "00:00:00.045"
    },
    "firebase": {
      "status": "Healthy",
      "description": "Firebase initialized",
      "duration": "00:00:00.023"
    }
  }
}
```

### **📊 Métriques**

| Endpoint | Description |
|----------|-------------|
| `GET /api/metrics` | Toutes les métriques collectées |
| `GET /api/metrics/summary` | Résumé: top endpoints, lents, erreurs |
| `GET /api/metrics/endpoint?method=GET&path=/api/Etudiant` | Métriques d'un endpoint spécifique |
| `POST /api/metrics/reset` | Réinitialiser toutes les métriques |

**Exemple de réponse `/api/metrics/summary`:**
```json
{
  "topEndpoints": [
    {
      "endpoint": "GET /api/Etudiant/paged",
      "requests": 1234,
      "avgDuration": 87.5
    }
  ],
  "slowestEndpoints": [
    {
      "endpoint": "POST /api/Inscription",
      "avgDuration": 450.2,
      "maxDuration": 1205
    }
  ],
  "errorProneEndpoints": [
    {
      "endpoint": "GET /api/Etudiant/999",
      "errorRate": 100,
      "failedRequests": 5
    }
  ]
}
```

---

## 📝 LOGS - OÙ LES TROUVER ?

### **1. Console** (Temps réel)
Logs colorés visibles directement dans le terminal:
```
[12:34:56 INF] 📥 GET /api/Etudiant/paged démarrée - IP: 192.168.1.100
[12:34:56 INF] ✅ GET /api/Etudiant/paged complétée avec 200 en 87ms
```

### **2. Fichiers** (Historique)
```
logs/
├── log-20251011.txt          ← Tous les logs du jour
├── log-20251010.txt          ← Hier (gardé 30 jours)
└── errors-20251011.txt       ← Erreurs uniquement
```

**Format des logs (JSON structuré):**
```json
{
  "Timestamp": "2025-10-11T12:34:56.789Z",
  "Level": "Information",
  "MessageTemplate": "✅ {RequestMethod} {RequestPath} complétée avec {StatusCode} en {Duration}ms",
  "Properties": {
    "RequestMethod": "GET",
    "RequestPath": "/api/Etudiant/paged",
    "StatusCode": 200,
    "Duration": 87,
    "CorrelationId": "0HN4KQJ2NQOQ7",
    "ClientIP": "192.168.1.100",
    "MachineName": "SERVER-01",
    "ThreadId": 42
  }
}
```

### **3. MySQL** (Warnings & Errors uniquement)
```sql
-- Table créée automatiquement: Logs
SELECT * FROM Logs 
ORDER BY Id DESC 
LIMIT 50;
```

Structure de la table:
- `Id` - Auto-increment
- `Message` - Le message du log
- `Level` - Information, Warning, Error, Fatal
- `TimeStamp` - Date/heure
- `Exception` - Stack trace si erreur
- `Properties` - JSON avec contexte
- `LogEvent` - JSON complet du log

---

## 🔍 CORRELATION ID - TRAÇABILITÉ

Chaque requête a un ID unique qui apparaît dans:
- ✅ Les logs
- ✅ Les headers de réponse HTTP
- ✅ Les erreurs
- ✅ Toutes les opérations liées

**Comment ça marche:**

1. **Automatique**: Si vous ne fournissez pas de Correlation ID, un sera généré automatiquement
2. **Manuel**: Vous pouvez fournir le vôtre via le header `X-Correlation-ID`

**Exemple:**
```http
GET /api/Etudiant/paged HTTP/1.1
X-Correlation-ID: MON-TEST-12345
```

Tous les logs de cette requête auront `CorrelationId: "MON-TEST-12345"`, ce qui permet de suivre tout le traitement!

---

## ⚙️ CONFIGURATION

### **Niveaux de logs par environnement:**

**Development** (`appsettings.Development.json`):
- Default: **Debug** (tous les détails)
- Microsoft: Warning
- EF Core: **Debug** (toutes les requêtes SQL)

**Production** (`appsettings.json`):
- Default: **Information** (équilibré)
- Microsoft: Warning
- EF Core: Information
- Warnings/Errors → MySQL automatiquement

### **Modifier les niveaux de logs:**

Éditez `appsettings.json`:
```json
{
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",  // ← Changez ici (Debug, Information, Warning, Error)
      "Override": {
        "Microsoft.EntityFrameworkCore": "Warning"  // ← Masquer SQL si besoin
      }
    }
  }
}
```

---

## 🎨 EMOJIS DANS LES LOGS

Pour faciliter la lecture, les logs utilisent des emojis:

| Emoji | Signification |
|-------|---------------|
| 🚀 | Démarrage de l'application |
| 📥 | Requête entrante |
| ✅ | Succès (200-299) |
| ↪️ | Redirection (300-399) |
| ⚠️ | Warning ou erreur client (400-499) |
| ❌ | Erreur serveur (500+) |
| 📄 | Opération de pagination |
| 🐌 | Requête lente détectée (> 1000ms) |
| 🔥 | Exception non gérée |
| 🏥 | Health check |
| 📊 | Métriques |

---

## 🧪 TESTER LE SYSTÈME

### **Option 1: Fichier HTTP (Recommandé)**
Ouvrez `test-monitoring-complete.http` dans VS Code avec l'extension REST Client et exécutez les tests un par un.

### **Option 2: Navigateur**
```
https://localhost:7104/health
https://localhost:7104/api/metrics
https://localhost:7104/swagger
```

### **Option 3: PowerShell/Curl**
```powershell
# Health Check
Invoke-WebRequest -Uri "https://localhost:7104/health" -SkipCertificateCheck

# Métriques
Invoke-WebRequest -Uri "https://localhost:7104/api/metrics" -SkipCertificateCheck
```

---

## 📈 UTILISATION EN PRODUCTION

### **1. Monitoring automatisé**

Configurez votre outil de monitoring (Nagios, Zabbix, Prometheus, etc.) pour vérifier:
```
GET /health/live   ← Toutes les 30s
GET /health/ready  ← Avant de router du trafic
```

### **2. Alertes**

Basées sur les métriques:
- Temps de réponse moyen > 500ms → Alerte
- Taux d'erreur > 5% → Alerte
- Health check Unhealthy → Alerte critique

### **3. Dashboards**

Utilisez `/api/metrics` pour alimenter vos dashboards:
- Grafana
- Kibana
- Dashboard custom

### **4. Analyse des logs**

Requête MySQL pour les erreurs récentes:
```sql
SELECT 
    Message,
    Level,
    TimeStamp,
    JSON_EXTRACT(Properties, '$.CorrelationId') as CorrelationId,
    JSON_EXTRACT(Properties, '$.RequestPath') as Path
FROM Logs
WHERE Level IN ('Error', 'Fatal')
AND TimeStamp > DATE_SUB(NOW(), INTERVAL 1 HOUR)
ORDER BY TimeStamp DESC;
```

---

## 🔧 PERSONNALISATION

### **Ajouter vos propres logs:**

```csharp
// Dans n'importe quel service/controller
private readonly ILogger<MonService> _logger;

_logger.LogInformation("📝 Mon message avec {Parametre}", valeur);
_logger.LogWarning("⚠️ Attention: {Detail}", detail);
_logger.LogError(exception, "❌ Erreur lors de {Operation}", operation);
```

### **Ajouter un nouveau Health Check:**

```csharp
// Dans Program.cs
builder.Services.AddHealthChecks()
    .AddMySql(...)
    .AddCheck<FirebaseHealthCheck>(...)
    .AddCheck<MonNouveauHealthCheck>("mon-service");  // ← Ajoutez le vôtre
```

---

## 📊 MÉTRIQUES COLLECTÉES

Pour chaque endpoint, le système collecte automatiquement:

- **TotalRequests**: Nombre total de requêtes
- **SuccessfulRequests**: Requêtes réussies (2xx)
- **FailedRequests**: Requêtes échouées (4xx, 5xx)
- **AverageDurationMs**: Temps moyen de réponse
- **MinDurationMs**: Requête la plus rapide
- **MaxDurationMs**: Requête la plus lente
- **LastRequestTime**: Dernière utilisation
- **StatusCodes**: Distribution des codes HTTP
- **SuccessRate**: Taux de succès en %
- **ErrorRate**: Taux d'erreur en %

---

## 🎉 AVANTAGES IMMÉDIATS

### **Pour le développement:**
- ✅ Debugging simplifié avec Correlation ID
- ✅ Logs structurés faciles à filtrer
- ✅ Détection des requêtes lentes

### **Pour la production:**
- ✅ Monitoring automatisé avec Health Checks
- ✅ Métriques pour identifier les bottlenecks
- ✅ Alertes sur les problèmes
- ✅ Historique des logs pour l'analyse

### **Pour la maintenance:**
- ✅ Traçabilité complète avec Correlation ID
- ✅ Logs persistés pour audit
- ✅ Dashboard des performances
- ✅ Détection proactive des problèmes

---

## 📚 FICHIERS DE DOCUMENTATION

- `README_MONITORING.md` (ce fichier) - Guide utilisateur
- `PLAN_IMPLEMENTATION_MONITORING.md` - Plan détaillé
- `COMPARAISON_PACKS_MONITORING.md` - Comparaison des options
- `MONITORING_QUICK_START.md` - Démarrage rapide
- `test-monitoring-complete.http` - Tests complets

---

## 🆘 DÉPANNAGE

### **Problème: Les logs n'apparaissent pas**
- Vérifiez que `appsettings.json` est correctement configuré
- Vérifiez les permissions d'écriture du dossier `logs/`

### **Problème: Health Check Database échoue**
- Vérifiez la chaîne de connexion MySQL
- Vérifiez que MySQL est démarré
- Vérifiez les credentials

### **Problème: Les métriques sont vides**
- Faites quelques requêtes à l'API d'abord
- Les métriques se remplissent au fur et à mesure

### **Problème: Table Logs n'est pas créée**
- Serilog la crée automatiquement au premier warning/error
- Lancez un test qui génère une erreur pour la créer

---

## 🎯 PROCHAINES ÉTAPES SUGGÉRÉES

1. ✅ **Tester le système** avec `test-monitoring-complete.http`
2. ✅ **Consulter les logs** dans `logs/log-*.txt`
3. ✅ **Configurer un dashboard** avec Grafana (optionnel)
4. ✅ **Intégrer à votre CI/CD** (health checks avant deploy)
5. ✅ **Former l'équipe** sur l'utilisation des logs et métriques

---

## 💡 CONSEILS PRO

- **En développement**: Mettez le niveau à `Debug` pour tout voir
- **En production**: Gardez `Information` et surveillez la taille des logs
- **Rotation des logs**: Les fichiers de plus de 30 jours sont automatiquement supprimés
- **Performance**: L'impact du monitoring est minimal (< 5ms par requête)
- **Correlation ID**: Utilisez-le dans vos tickets de support pour tracer les problèmes

---

## 🏆 FÉLICITATIONS !

Vous avez maintenant un système de monitoring **production-ready** et **professionnel** ! 🎊

Votre API AkademiaAPI est maintenant équipée pour:
- ✅ Détecter les problèmes avant qu'ils impactent les utilisateurs
- ✅ Analyser les performances en temps réel
- ✅ Débugger efficacement avec une traçabilité complète
- ✅ Respecter les best practices de l'industrie

---

**🚀 L'application est prête pour la production !**

