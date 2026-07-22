# ⚡ Migration MariaDB - Démarrage Rapide

**Temps estimé : 15-30 minutes**

---

## 🎯 EN 4 ÉTAPES SIMPLES

### Étape 1️⃣ : Backup MySQL (5 min)

```powershell
.\backup-mysql.ps1
```

**Ce que fait ce script :**
- ✅ Crée un backup complet de `akademiaDb`
- ✅ Sauvegarde dans `backups/mysql_to_mariadb/`
- ✅ Vérifie l'intégrité du backup

---

### Étape 2️⃣ : Installer MariaDB (10 min)

#### Windows - Méthode simple

```powershell
# Option A: Winget
winget install MariaDB.Server

# Option B: Chocolatey
choco install mariadb

# Option C: Téléchargement manuel
# https://mariadb.org/download/?t=mariadb&p=mariadb&r=10.11
```

**Configuration lors de l'installation :**
- Port : `3306` (si MySQL désinstallé) ou `3307` (cohabitation)
- Root password : `kansa2025`
- Character set : `utf8mb4`

#### Linux (Ubuntu/Debian)

```bash
curl -LsS https://r.mariadb.com/downloads/mariadb_repo_setup | sudo bash -s -- --mariadb-server-version="mariadb-10.11"
sudo apt update && sudo apt install mariadb-server
```

#### Docker (Développement)

```bash
docker run -d \
  --name akademia-mariadb \
  -p 3306:3306 \
  -e MYSQL_ROOT_PASSWORD=kansa2025 \
  -e MYSQL_DATABASE=akademiaDb \
  -e MYSQL_USER=kansa \
  -e MYSQL_PASSWORD=kansa2025 \
  mariadb:10.11
```

---

### Étape 3️⃣ : Restaurer les données (5 min)

```powershell
.\restore-to-mariadb.ps1
```

**Ce que fait ce script :**
- ✅ Crée la base `akademiaDb`
- ✅ Crée l'utilisateur `kansa`
- ✅ Importe toutes les données
- ✅ Vérifie l'intégrité

---

### Étape 4️⃣ : Configurer l'application (2 min)

#### Option A : Automatique (Recommandé)

```powershell
.\apply-mariadb-config.ps1
```

**Ce script fait :**
- ✅ Backup automatique de `Program.cs`
- ✅ Modifie `MySqlServerVersion` → `MariaDbServerVersion`
- ✅ Compile pour vérifier
- ✅ Peut restaurer en cas d'erreur

#### Option B : Manuel

Ouvrir `Program.cs`, ligne 190-194 :

```csharp
// AVANT
new MySqlServerVersion(new Version(8, 0, 21))

// APRÈS
new MariaDbServerVersion(new Version(10, 11, 0))
```

**Si MariaDB sur port 3307** → Modifier `appsettings.json` :
```json
{
  "ConnectionStrings": {
    "AkademiaConnection": "Server=localhost;Port=3307;..."
  }
}
```

---

## ✅ VÉRIFICATION

### Test rapide

```powershell
# Démarrer l'application
dotnet run

# Dans un autre terminal
.\test-after-migration.ps1
```

**Résultat attendu :** Tous les tests passent ✅

---

## 🆘 EN CAS DE PROBLÈME

### Problème 1 : Connexion échoue

```powershell
# Vérifier que MariaDB est démarré
# Windows
net start MariaDB

# Linux
sudo systemctl start mariadb

# Vérifier la connexion
mysql -u kansa -p
```

### Problème 2 : Version incorrecte

```bash
# Trouver votre version exacte
mysql -V
# ou
mysql> SELECT VERSION();

# Mettre à jour Program.cs avec la bonne version
```

### Problème 3 : Compilation échoue

```powershell
# Restaurer depuis le backup
Copy-Item Program.cs.backup.* Program.cs -Force

# Ou réexécuter
.\apply-mariadb-config.ps1
```

---

## 🔄 ROLLBACK RAPIDE

Si quelque chose ne va pas :

```powershell
# 1. Arrêter l'app
# 2. Arrêter MariaDB
net stop MariaDB

# 3. Redémarrer MySQL
net start MySQL80

# 4. Restaurer Program.cs
Copy-Item Program.cs.backup.* Program.cs -Force

# 5. Relancer l'app
dotnet run
```

---

## 📊 CHECKLIST

- [ ] ✅ Backup MySQL effectué
- [ ] ✅ MariaDB 10.11+ installé
- [ ] ✅ Données restaurées
- [ ] ✅ Program.cs modifié
- [ ] ✅ Application compile
- [ ] ✅ Tests passent

---

## 🎉 SUCCÈS !

Si tous les tests passent, vous avez terminé !

**Avantages obtenus :**
- ✅ Open source véritable
- ✅ Performance égale ou meilleure
- ✅ Compatibilité totale
- ✅ Support communautaire actif

---

## 📚 DOCUMENTATION COMPLÈTE

Pour plus de détails : **MIGRATION_MYSQL_TO_MARIADB.md**

---

**Temps total : 15-30 minutes** ⏱️

*Guide de démarrage rapide - 20 Octobre 2025*

