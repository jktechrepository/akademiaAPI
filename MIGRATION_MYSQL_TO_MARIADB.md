# 🔄 Guide de Migration MySQL vers MariaDB 10

**Date:** 20 Octobre 2025  
**Projet:** AkademiaAPI  
**De:** MySQL 8.0.21  
**Vers:** MariaDB 10.x

---

## 📋 TABLE DES MATIÈRES

1. [Prérequis](#prérequis)
2. [Compatibilité](#compatibilité)
3. [Plan de migration](#plan-de-migration)
4. [Sauvegarde des données](#sauvegarde-des-données)
5. [Installation MariaDB](#installation-mariadb)
6. [Migration des données](#migration-des-données)
7. [Configuration application](#configuration-application)
8. [Tests post-migration](#tests-post-migration)
9. [Rollback](#rollback)

---

## 1️⃣ PRÉREQUIS

### Avant de commencer

- ✅ **Sauvegarde complète** de la base de données MySQL
- ✅ **Arrêt de l'application** AkademiaAPI
- ✅ **Accès administrateur** au serveur
- ✅ **Espace disque suffisant** (au moins 2x la taille de la BD)
- ✅ **Version MariaDB cible** : 10.6+ recommandée

### Versions compatibles

| MySQL Version | MariaDB Compatible |
|--------------|-------------------|
| MySQL 5.7 | MariaDB 10.2+ |
| MySQL 8.0 | MariaDB 10.6+ |

**Votre config actuelle :** MySQL 8.0.21 → **MariaDB 10.6 ou supérieur**

---

## 2️⃣ COMPATIBILITÉ

### ✅ Ce qui fonctionne sans modification

- **Pomelo.EntityFrameworkCore.MySql** (v6.0.2) : ✅ Compatible MariaDB 10.2+
- **Chaîne de connexion** : ✅ Identique (protocole MySQL)
- **Health Checks** : ✅ Compatible
- **Serilog MySQL Sink** : ✅ Compatible
- **Syntaxe SQL** : ✅ 99% compatible

### ⚠️ Différences à noter

1. **Moteur de stockage par défaut** :
   - MySQL 8.0 : InnoDB
   - MariaDB 10.x : InnoDB (identique)

2. **Encodage par défaut** :
   - MySQL 8.0 : utf8mb4
   - MariaDB 10.6+ : utf8mb4 (identique)

3. **Fonctions JSON** :
   - Légères différences (non utilisées dans votre code)

---

## 3️⃣ PLAN DE MIGRATION

### Étapes détaillées

```
┌─────────────────────────────────────────────┐
│ 1. Sauvegarde MySQL                        │
│    - Dump complet avec mysqldump           │
│    - Backup fichiers de configuration      │
└─────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────┐
│ 2. Installation MariaDB 10.6+              │
│    - Sur un port différent (3307) OU       │
│    - Après désinstallation MySQL           │
└─────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────┐
│ 3. Migration des données                   │
│    - Import du dump dans MariaDB           │
│    - Vérification intégrité                │
└─────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────┐
│ 4. Configuration application               │
│    - Mise à jour Program.cs                │
│    - Tests de connexion                    │
└─────────────────────────────────────────────┘
              ↓
┌─────────────────────────────────────────────┐
│ 5. Tests complets                          │
│    - Tests unitaires                       │
│    - Tests d'intégration                   │
│    - Vérification fonctionnalités          │
└─────────────────────────────────────────────┘
```

---

## 4️⃣ SAUVEGARDE DES DONNÉES

### Option 1 : Avec mysqldump (Recommandé)

```bash
# Créer un dossier pour les backups
mkdir -p backups/mysql_to_mariadb
cd backups/mysql_to_mariadb

# Backup complet de la base de données
mysqldump -u kansa -p \
  --databases akademiaDb \
  --single-transaction \
  --routines \
  --triggers \
  --events \
  --hex-blob \
  --default-character-set=utf8mb4 \
  --result-file=akademiaDb_backup_$(date +%Y%m%d_%H%M%S).sql

# Backup de la structure seulement (rapide, pour tests)
mysqldump -u kansa -p \
  --databases akademiaDb \
  --no-data \
  --routines \
  --result-file=akademiaDb_structure_$(date +%Y%m%d_%H%M%S).sql

# Vérifier la taille du backup
ls -lh akademiaDb_backup_*.sql
```

### Option 2 : Avec script PowerShell (Windows)

```powershell
# Exécuter le script fourni
.\backup-mysql.ps1
```

### ✅ Vérification du backup

```bash
# Vérifier que le fichier n'est pas corrompu
head -n 50 akademiaDb_backup_*.sql
tail -n 20 akademiaDb_backup_*.sql

# Compter les tables
grep "CREATE TABLE" akademiaDb_backup_*.sql | wc -l
```

**Résultat attendu** : Environ 30+ tables

---

## 5️⃣ INSTALLATION MARIADB

### Windows

#### Méthode 1 : Avec installeur officiel

```powershell
# Télécharger MariaDB 10.11 (LTS)
# https://mariadb.org/download/?t=mariadb&p=mariadb&r=10.11

# Ou avec winget
winget install MariaDB.Server

# Ou avec Chocolatey
choco install mariadb
```

**Configuration lors de l'installation :**
- Port : `3306` (si MySQL désinstallé) ou `3307` (cohabitation)
- Root password : `kansa2025` (identique pour faciliter)
- Character set : `utf8mb4`
- Default engine : `InnoDB`

#### Méthode 2 : Cohabitation avec MySQL

```powershell
# Installer sur port différent
# Port : 3307
# Datadir : C:\Program Files\MariaDB 10.11\data_mariadb
```

### Linux (Ubuntu/Debian)

```bash
# Ajouter le dépôt MariaDB
curl -LsS https://r.mariadb.com/downloads/mariadb_repo_setup | sudo bash -s -- --mariadb-server-version="mariadb-10.11"

# Installer MariaDB
sudo apt update
sudo apt install mariadb-server

# Sécuriser l'installation
sudo mysql_secure_installation
```

### Linux (CentOS/RHEL)

```bash
# Ajouter le dépôt
sudo curl -LsS https://r.mariadb.com/downloads/mariadb_repo_setup | sudo bash

# Installer
sudo yum install MariaDB-server MariaDB-client

# Démarrer le service
sudo systemctl start mariadb
sudo systemctl enable mariadb
```

### Docker (Développement)

```bash
# Pull l'image MariaDB
docker pull mariadb:10.11

# Lancer le conteneur
docker run -d \
  --name akademia-mariadb \
  -p 3306:3306 \
  -e MYSQL_ROOT_PASSWORD=kansa2025 \
  -e MYSQL_DATABASE=akademiaDb \
  -e MYSQL_USER=kansa \
  -e MYSQL_PASSWORD=kansa2025 \
  -v mariadb_data:/var/lib/mysql \
  mariadb:10.11 \
  --character-set-server=utf8mb4 \
  --collation-server=utf8mb4_unicode_ci
```

---

## 6️⃣ MIGRATION DES DONNÉES

### Étape 1 : Créer la base de données

```sql
-- Se connecter à MariaDB
mysql -u root -p

-- Créer la base de données
CREATE DATABASE IF NOT EXISTS akademiaDb
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

-- Créer l'utilisateur
CREATE USER IF NOT EXISTS 'kansa'@'localhost' IDENTIFIED BY 'kansa2025';
GRANT ALL PRIVILEGES ON akademiaDb.* TO 'kansa'@'localhost';
FLUSH PRIVILEGES;

-- Vérifier
SHOW DATABASES;
SELECT User, Host FROM mysql.user WHERE User = 'kansa';
```

### Étape 2 : Importer le dump

```bash
# Méthode 1 : Import direct
mysql -u kansa -p akademiaDb < akademiaDb_backup_YYYYMMDD_HHMMSS.sql

# Méthode 2 : Import avec progression
pv akademiaDb_backup_YYYYMMDD_HHMMSS.sql | mysql -u kansa -p akademiaDb

# Méthode 3 : Import avec logs
mysql -u kansa -p akademiaDb < akademiaDb_backup_YYYYMMDD_HHMMSS.sql 2>&1 | tee import.log
```

### Étape 3 : Vérifier l'import

```sql
-- Se connecter
mysql -u kansa -p akademiaDb

-- Compter les tables
SELECT COUNT(*) as nb_tables 
FROM information_schema.tables 
WHERE table_schema = 'akademiaDb';

-- Vérifier les tables principales
SHOW TABLES;

-- Compter les enregistrements de quelques tables
SELECT 'Utilisateurs' as Table_Name, COUNT(*) as Count FROM Utilisateurs
UNION ALL
SELECT 'Etudiants', COUNT(*) FROM Etudiants
UNION ALL
SELECT 'Enseignants', COUNT(*) FROM Enseignants
UNION ALL
SELECT 'Sites', COUNT(*) FROM Sites
UNION ALL
SELECT 'Promotions', COUNT(*) FROM Promotions
UNION ALL
SELECT 'Cours', COUNT(*) FROM Cours;

-- Vérifier les index
SELECT TABLE_NAME, INDEX_NAME, COLUMN_NAME
FROM information_schema.statistics
WHERE TABLE_SCHEMA = 'akademiaDb'
ORDER BY TABLE_NAME, INDEX_NAME;

-- Vérifier les clés étrangères
SELECT 
    TABLE_NAME,
    COLUMN_NAME,
    CONSTRAINT_NAME,
    REFERENCED_TABLE_NAME,
    REFERENCED_COLUMN_NAME
FROM information_schema.KEY_COLUMN_USAGE
WHERE TABLE_SCHEMA = 'akademiaDb'
  AND REFERENCED_TABLE_NAME IS NOT NULL;
```

### ✅ Checklist de vérification

- [ ] Toutes les tables sont présentes
- [ ] Le nombre d'enregistrements correspond
- [ ] Les index sont créés
- [ ] Les clés étrangères sont en place
- [ ] Les vues SQL existent
- [ ] Les triggers (si présents) sont créés

---

## 7️⃣ CONFIGURATION APPLICATION

### Modification 1 : Program.cs

Mettre à jour la ligne de configuration DbContext :

```csharp
// ❌ AVANT (MySQL)
builder.Services.AddDbContext<akademiaDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("AkademiaConnection"),
        new MySqlServerVersion(new Version(8, 0, 21))
    ));

// ✅ APRÈS (MariaDB)
builder.Services.AddDbContext<akademiaDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("AkademiaConnection"),
        new MariaDbServerVersion(new Version(10, 11, 0))
    ));
```

**Note importante :** Changez `10, 11, 0` pour correspondre à votre version exacte de MariaDB.

### Modification 2 : appsettings.json

Si vous avez changé le port MariaDB (cohabitation) :

```json
{
  "ConnectionStrings": {
    "AkademiaConnection": "Server=localhost;Port=3307;Database=akademiaDb;User=kansa;Password=kansa2025;SslMode=none;"
  }
}
```

**Si port 3306 (remplacement)** : Aucun changement nécessaire !

### Modification 3 : Health Checks (Program.cs)

Health check reste identique (compatible) :

```csharp
builder.Services.AddHealthChecks()
    .AddMySql(
        connectionString: builder.Configuration.GetConnectionString("AkademiaConnection")!,
        name: "mariadb", // Optionnel : renommer "database" → "mariadb"
        failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
        tags: new[] { "db", "mariadb" }) // Optionnel : "mysql" → "mariadb"
```

### Modification 4 : Documentation

Mettre à jour les fichiers README :

- `README.md` : Mentionner MariaDB au lieu de MySQL
- `ARCHITECTURE.md` : Mettre à jour la section base de données
- `API_DOCUMENTATION.md` : Pas de changement nécessaire

---

## 8️⃣ TESTS POST-MIGRATION

### Test 1 : Connexion basique

```powershell
# Lancer l'application
dotnet run

# Vérifier les logs de démarrage
# Doit afficher : "✅ Application démarrée et prête à recevoir des requêtes"
```

### Test 2 : Health Check

```bash
# Tester le health check
curl http://localhost:5004/health

# Résultat attendu :
# {
#   "status": "Healthy",
#   "checks": {
#     "mariadb": { "status": "Healthy" }
#   }
# }
```

### Test 3 : Authentification

```bash
# Tester une authentification
curl -X POST http://localhost:5004/api/Utilisateur/authentifier \
  -H "Content-Type: application/json" \
  -d '{
    "emailOuTelephone": "superadmin@akademia.cd",
    "motDePasse": "Super-Admin"
  }'

# Doit retourner les infos utilisateur + token JWT
```

### Test 4 : CRUD complet

```bash
# Exécuter les tests HTTP
# Ouvrir : test-simple.http
# Exécuter toutes les requêtes
```

### Test 5 : Vues SQL

```sql
-- Tester les vues
SELECT COUNT(*) FROM Vue_EtudiantParSite;
SELECT COUNT(*) FROM Vue_PaiementsFraisParSite;
SELECT COUNT(*) FROM Vue_PointagePresenceParSite;
SELECT COUNT(*) FROM V_Utilisateurs;
```

### Test 6 : Notifications Firebase

```bash
# Tester l'envoi de notification
curl -X POST http://localhost:5004/api/NotificationPush/utilisateur/1 \
  -H "Content-Type: application/json" \
  -d '{
    "titre": "Test Migration MariaDB",
    "corps": "Migration réussie !",
    "donnees": {}
  }'
```

### Test 7 : SignalR

```html
<!-- Ouvrir : test-signalr-client.html -->
<!-- Vérifier la connexion WebSocket -->
```

### ✅ Checklist finale

- [ ] Application démarre sans erreur
- [ ] Health check retourne "Healthy"
- [ ] Authentification fonctionne
- [ ] CRUD utilisateurs fonctionne
- [ ] Vues SQL retournent des données
- [ ] Firebase notifications fonctionnent
- [ ] SignalR se connecte correctement
- [ ] Performance comparable ou meilleure

---

## 9️⃣ ROLLBACK

### En cas de problème

#### Option A : Revenir à MySQL rapidement

```powershell
# 1. Arrêter l'application
# 2. Arrêter MariaDB
sudo systemctl stop mariadb  # Linux
net stop MariaDB  # Windows

# 3. Redémarrer MySQL
sudo systemctl start mysql  # Linux
net start MySQL80  # Windows

# 4. Restaurer Program.cs
# Remettre MySqlServerVersion au lieu de MariaDbServerVersion

# 5. Relancer l'application
dotnet run
```

#### Option B : Restaurer le backup MySQL

```bash
# Si vous avez des problèmes avec MariaDB
# et que vous devez restaurer MySQL

# 1. Supprimer la base MariaDB
mysql -u root -p -e "DROP DATABASE akademiaDb;"

# 2. Créer une nouvelle base
mysql -u root -p -e "CREATE DATABASE akademiaDb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;"

# 3. Restaurer le backup
mysql -u kansa -p akademiaDb < backups/mysql_to_mariadb/akademiaDb_backup_YYYYMMDD_HHMMSS.sql
```

---

## 📊 AVANTAGES DE MARIADB

### Performance

- **Optimiseur de requêtes amélioré** : 10-30% plus rapide sur certaines requêtes
- **Thread pool** : Meilleure gestion des connexions concurrentes
- **Optimisations InnoDB** : Meilleures performances en écriture

### Fonctionnalités

- **Open Source véritable** : Pas de versions "Enterprise" payantes
- **Plus de moteurs de stockage** : Aria, ColumnStore, etc.
- **JSON plus performant** : Implémentation optimisée
- **Sequences** : Alternative aux AUTO_INCREMENT

### Support

- **Communauté active** : Développement rapide
- **Rétro-compatibilité** : Drop-in replacement de MySQL
- **Licences** : GPL v2 (plus permissive)

---

## 🎯 CHECKLIST COMPLÈTE

### Avant la migration

- [ ] Backup complet MySQL effectué
- [ ] Version MariaDB choisie (10.6+ recommandé)
- [ ] Espace disque vérifié
- [ ] Application arrêtée
- [ ] Documentation lue

### Pendant la migration

- [ ] MariaDB installé
- [ ] Base de données créée
- [ ] Utilisateur créé avec permissions
- [ ] Dump importé
- [ ] Données vérifiées
- [ ] Program.cs modifié
- [ ] appsettings.json vérifié

### Après la migration

- [ ] Application démarrée sans erreur
- [ ] Health checks OK
- [ ] Tests fonctionnels passés
- [ ] Performance vérifiée
- [ ] Documentation mise à jour
- [ ] Backup MariaDB créé

---

## 📞 SUPPORT

### En cas de problème

1. **Vérifier les logs** :
   ```bash
   # Application
   tail -f logs/log-YYYYMMDD.txt
   
   # MariaDB
   sudo tail -f /var/log/mysql/error.log  # Linux
   ```

2. **Vérifier la version** :
   ```sql
   SELECT VERSION();
   -- Doit afficher : 10.x.x-MariaDB
   ```

3. **Tester la connexion** :
   ```bash
   mysql -u kansa -p -e "SELECT 1;"
   ```

---

## 🎉 CONCLUSION

La migration de MySQL vers MariaDB est **simple et sûre** pour votre application :

✅ **Compatibilité totale** avec Pomelo.EntityFrameworkCore.MySql  
✅ **Aucun changement de code** nécessaire (juste Program.cs)  
✅ **Performances égales ou meilleures**  
✅ **Rollback facile** si besoin  

**Temps estimé de migration : 30-60 minutes**

---

*Guide créé le 20 Octobre 2025 pour AkademiaAPI*

