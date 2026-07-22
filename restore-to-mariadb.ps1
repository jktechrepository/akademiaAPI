# Script de Restauration vers MariaDB
# AkademiaAPI - 20 Octobre 2025

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  RESTAURATION vers MariaDB - AkademiaAPI" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$DB_NAME = "akademiaDb"
$DB_USER = "kansa"
$DB_HOST = "localhost"
$DB_PORT = "3306"  # Changer si MariaDB sur un autre port
$BACKUP_DIR = "backups\mysql_to_mariadb"

# Vérifier que le dossier de backup existe
if (-not (Test-Path $BACKUP_DIR)) {
    Write-Host "❌ Le dossier de backup n'existe pas: $BACKUP_DIR" -ForegroundColor Red
    Write-Host "   Exécutez d'abord: .\backup-mysql.ps1" -ForegroundColor Yellow
    exit 1
}

# Lister les fichiers de backup disponibles
Write-Host "📋 Fichiers de backup disponibles:" -ForegroundColor Yellow
Write-Host ""
$backups = Get-ChildItem -Path $BACKUP_DIR -Filter "*_backup_*.sql" | Sort-Object LastWriteTime -Descending

if ($backups.Count -eq 0) {
    Write-Host "❌ Aucun fichier de backup trouvé" -ForegroundColor Red
    Write-Host "   Exécutez d'abord: .\backup-mysql.ps1" -ForegroundColor Yellow
    exit 1
}

$index = 1
foreach ($backup in $backups) {
    $size = [math]::Round($backup.Length / 1MB, 2)
    Write-Host "   [$index] $($backup.Name) - $size MB - $($backup.LastWriteTime)" -ForegroundColor Cyan
    $index++
}

Write-Host ""
$selection = Read-Host "Sélectionnez un fichier de backup (1-$($backups.Count))"

try {
    $selectedIndex = [int]$selection - 1
    if ($selectedIndex -lt 0 -or $selectedIndex -ge $backups.Count) {
        throw "Sélection invalide"
    }
    $BACKUP_FILE = $backups[$selectedIndex].FullName
} catch {
    Write-Host "❌ Sélection invalide" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "✅ Fichier sélectionné: $($backups[$selectedIndex].Name)" -ForegroundColor Green
Write-Host ""

# Demander le port MariaDB
$portInput = Read-Host "Port MariaDB (défaut: 3306)"
if ($portInput) {
    $DB_PORT = $portInput
}

# Demander le mot de passe root MariaDB
Write-Host ""
Write-Host "📋 Serveur: $DB_HOST:$DB_PORT" -ForegroundColor Yellow
Write-Host "👤 Utilisateur: root (pour créer la base)" -ForegroundColor Yellow
Write-Host ""
$ROOT_PASSWORD = Read-Host "Mot de passe root MariaDB" -AsSecureString
$BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($ROOT_PASSWORD)
$ROOT_PASSWORD_PLAIN = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)

Write-Host ""
Write-Host "🔍 Vérification de mysql (client MariaDB)..." -ForegroundColor Yellow

# Vérifier si mysql est disponible
$mysql = Get-Command mysql -ErrorAction SilentlyContinue
if (-not $mysql) {
    Write-Host "❌ mysql client n'est pas trouvé dans le PATH" -ForegroundColor Red
    Write-Host ""
    Write-Host "Solutions possibles:" -ForegroundColor Yellow
    Write-Host "1. Ajouter MariaDB\bin au PATH système" -ForegroundColor White
    Write-Host "2. Utiliser le chemin complet: 'C:\Program Files\MariaDB 10.11\bin\mysql.exe'" -ForegroundColor White
    Write-Host ""
    $customPath = Read-Host "Entrez le chemin complet vers mysql (ou 'quit' pour annuler)"
    
    if ($customPath -eq "quit") {
        Write-Host "❌ Restauration annulée" -ForegroundColor Red
        exit 1
    }
    
    if (-not (Test-Path $customPath)) {
        Write-Host "❌ Le chemin spécifié n'existe pas" -ForegroundColor Red
        exit 1
    }
    
    $mysql_cmd = $customPath
} else {
    $mysql_cmd = "mysql"
}

Write-Host "✅ mysql client trouvé" -ForegroundColor Green
Write-Host ""

# Tester la connexion
Write-Host "🔗 Test de connexion à MariaDB..." -ForegroundColor Cyan

try {
    $testQuery = "SELECT VERSION();"
    $version = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u root "-p$ROOT_PASSWORD_PLAIN" -N -B -e $testQuery 2>&1
    
    if ($LASTEXITCODE -ne 0) {
        throw "Connexion échouée"
    }
    
    Write-Host "✅ Connexion réussie!" -ForegroundColor Green
    Write-Host "   Version: $version" -ForegroundColor Cyan
    
    # Vérifier que c'est bien MariaDB
    if ($version -notlike "*MariaDB*") {
        Write-Host ""
        Write-Host "⚠️  ATTENTION: Le serveur ne semble pas être MariaDB!" -ForegroundColor Yellow
        Write-Host "   Version détectée: $version" -ForegroundColor Yellow
        $continue = Read-Host "Continuer quand même? (o/n)"
        if ($continue -ne "o") {
            Write-Host "❌ Restauration annulée" -ForegroundColor Red
            exit 1
        }
    }
} catch {
    Write-Host "❌ Impossible de se connecter à MariaDB" -ForegroundColor Red
    Write-Host "   Erreur: $_" -ForegroundColor Red
    Write-Host ""
    Write-Host "Vérifiez que:" -ForegroundColor Yellow
    Write-Host "   - MariaDB est démarré" -ForegroundColor White
    Write-Host "   - Le mot de passe root est correct" -ForegroundColor White
    Write-Host "   - Le port est correct ($DB_PORT)" -ForegroundColor White
    exit 1
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  CRÉATION DE LA BASE DE DONNÉES" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Demander le mot de passe pour l'utilisateur kansa
Write-Host "👤 Mot de passe pour l'utilisateur '$DB_USER'" -ForegroundColor Yellow
$USER_PASSWORD = Read-Host "Mot de passe (défaut: kansa2025)"
if (-not $USER_PASSWORD) {
    $USER_PASSWORD = "kansa2025"
}

# Créer la base de données et l'utilisateur
Write-Host ""
Write-Host "🗄️  Création de la base de données..." -ForegroundColor Cyan

$createDbSql = @"
-- Supprimer la base si elle existe (ATTENTION: PERTE DE DONNÉES)
DROP DATABASE IF EXISTS $DB_NAME;

-- Créer la base de données
CREATE DATABASE $DB_NAME
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

-- Créer/Mettre à jour l'utilisateur
CREATE USER IF NOT EXISTS '$DB_USER'@'localhost' IDENTIFIED BY '$USER_PASSWORD';
GRANT ALL PRIVILEGES ON ${DB_NAME}.* TO '$DB_USER'@'localhost';
FLUSH PRIVILEGES;

-- Afficher confirmation
SELECT 'Base de données créée avec succès' AS Status;
"@

$tempSqlFile = "$env:TEMP\create_db.sql"
$createDbSql | Out-File -FilePath $tempSqlFile -Encoding UTF8

try {
    $result = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u root "-p$ROOT_PASSWORD_PLAIN" < $tempSqlFile 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Base de données créée avec succès" -ForegroundColor Green
        Write-Host "✅ Utilisateur '$DB_USER' configuré" -ForegroundColor Green
    } else {
        throw "Erreur lors de la création de la base"
    }
} catch {
    Write-Host "❌ Erreur lors de la création de la base" -ForegroundColor Red
    Write-Host "   $_" -ForegroundColor Red
    Remove-Item $tempSqlFile -ErrorAction SilentlyContinue
    exit 1
} finally {
    Remove-Item $tempSqlFile -ErrorAction SilentlyContinue
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  IMPORT DES DONNÉES" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "📦 Import en cours (cela peut prendre quelques minutes)..." -ForegroundColor Cyan
Write-Host "   Source: $($backups[$selectedIndex].Name)" -ForegroundColor Gray
Write-Host "   Taille: $([math]::Round($backups[$selectedIndex].Length / 1MB, 2)) MB" -ForegroundColor Gray
Write-Host ""

$startTime = Get-Date

try {
    $result = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$USER_PASSWORD" $DB_NAME < $BACKUP_FILE 2>&1
    
    if ($LASTEXITCODE -eq 0) {
        $endTime = Get-Date
        $duration = $endTime - $startTime
        
        Write-Host "✅ Import terminé avec succès!" -ForegroundColor Green
        Write-Host "   Durée: $([math]::Round($duration.TotalSeconds, 2)) secondes" -ForegroundColor Green
    } else {
        throw "Erreur lors de l'import"
    }
} catch {
    Write-Host "❌ Erreur lors de l'import des données" -ForegroundColor Red
    Write-Host "   $_" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  VÉRIFICATIONS" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "🔍 Vérification de l'import..." -ForegroundColor Yellow

# Compter les tables
$countTablesQuery = @"
SELECT COUNT(*) as nb_tables 
FROM information_schema.tables 
WHERE table_schema = '$DB_NAME';
"@

$nbTables = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$USER_PASSWORD" -N -B -e $countTablesQuery $DB_NAME

Write-Host "   Tables importées: $nbTables" -ForegroundColor Cyan

# Compter quelques enregistrements
$countQuery = @"
SELECT 'Utilisateurs' as Table_Name, COUNT(*) as Count FROM Utilisateurs
UNION ALL
SELECT 'Etudiants', COUNT(*) FROM Etudiants
UNION ALL
SELECT 'Sites', COUNT(*) FROM Sites
UNION ALL
SELECT 'Promotions', COUNT(*) FROM Promotions;
"@

Write-Host ""
Write-Host "📊 Nombre d'enregistrements:" -ForegroundColor Yellow
$counts = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$USER_PASSWORD" -t -e $countQuery $DB_NAME
$counts | ForEach-Object {
    Write-Host "   $_" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  RÉSUMÉ" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✅ Base de données MariaDB créée" -ForegroundColor Green
Write-Host "✅ Données importées avec succès" -ForegroundColor Green
Write-Host "✅ Utilisateur '$DB_USER' configuré" -ForegroundColor Green
Write-Host "📊 Tables: $nbTables" -ForegroundColor Cyan
Write-Host ""
Write-Host "🎯 Prochaines étapes:" -ForegroundColor Yellow
Write-Host "   1. Modifier Program.cs:" -ForegroundColor White
Write-Host "      MySqlServerVersion → MariaDbServerVersion" -ForegroundColor Gray
Write-Host "   2. Mettre à jour appsettings.json si nécessaire (port)" -ForegroundColor White
Write-Host "   3. Tester l'application: dotnet run" -ForegroundColor White
Write-Host "   4. Exécuter les tests: .\test-after-migration.ps1" -ForegroundColor White
Write-Host ""
Write-Host "📖 Guide complet: MIGRATION_MYSQL_TO_MARIADB.md" -ForegroundColor Cyan
Write-Host ""
Write-Host "✨ Restauration terminée avec succès!" -ForegroundColor Green
Write-Host ""

