# Script de Backup MySQL avant migration vers MariaDB
# AkademiaAPI - 20 Octobre 2025

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  BACKUP MySQL - AkademiaAPI" -ForegroundColor Cyan
Write-Host "  Avant migration vers MariaDB" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$DB_NAME = "akademiaDb"
$DB_USER = "kansa"
$DB_HOST = "localhost"
$DB_PORT = "3306"
$BACKUP_DIR = "backups\mysql_to_mariadb"
$TIMESTAMP = Get-Date -Format "yyyyMMdd_HHmmss"

# Créer le dossier de backup s'il n'existe pas
if (-not (Test-Path $BACKUP_DIR)) {
    New-Item -ItemType Directory -Path $BACKUP_DIR -Force | Out-Null
    Write-Host "✅ Dossier de backup créé: $BACKUP_DIR" -ForegroundColor Green
}

# Demander le mot de passe
Write-Host "📋 Base de données: $DB_NAME" -ForegroundColor Yellow
Write-Host "👤 Utilisateur: $DB_USER" -ForegroundColor Yellow
Write-Host ""
$DB_PASSWORD = Read-Host "Mot de passe MySQL" -AsSecureString
$BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($DB_PASSWORD)
$DB_PASSWORD_PLAIN = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)

Write-Host ""
Write-Host "🔍 Vérification de mysqldump..." -ForegroundColor Yellow

# Vérifier si mysqldump est disponible
$mysqldump = Get-Command mysqldump -ErrorAction SilentlyContinue
if (-not $mysqldump) {
    Write-Host "❌ mysqldump n'est pas trouvé dans le PATH" -ForegroundColor Red
    Write-Host ""
    Write-Host "Solutions possibles:" -ForegroundColor Yellow
    Write-Host "1. Ajouter MySQL\bin au PATH système" -ForegroundColor White
    Write-Host "2. Utiliser le chemin complet: 'C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe'" -ForegroundColor White
    Write-Host ""
    $customPath = Read-Host "Entrez le chemin complet vers mysqldump (ou 'quit' pour annuler)"
    
    if ($customPath -eq "quit") {
        Write-Host "❌ Backup annulé" -ForegroundColor Red
        exit 1
    }
    
    if (-not (Test-Path $customPath)) {
        Write-Host "❌ Le chemin spécifié n'existe pas" -ForegroundColor Red
        exit 1
    }
    
    $mysqldump_cmd = $customPath
} else {
    $mysqldump_cmd = "mysqldump"
}

Write-Host "✅ mysqldump trouvé" -ForegroundColor Green
Write-Host ""

# Fichiers de backup
$BACKUP_FULL = "$BACKUP_DIR\${DB_NAME}_backup_${TIMESTAMP}.sql"
$BACKUP_STRUCTURE = "$BACKUP_DIR\${DB_NAME}_structure_${TIMESTAMP}.sql"
$BACKUP_LOG = "$BACKUP_DIR\backup_${TIMESTAMP}.log"

# Backup complet
Write-Host "📦 Backup complet en cours..." -ForegroundColor Cyan
Write-Host "   Fichier: $BACKUP_FULL" -ForegroundColor Gray

$startTime = Get-Date

try {
    $process = Start-Process -FilePath $mysqldump_cmd -ArgumentList @(
        "-h", $DB_HOST,
        "-P", $DB_PORT,
        "-u", $DB_USER,
        "-p$DB_PASSWORD_PLAIN",
        "--databases", $DB_NAME,
        "--single-transaction",
        "--routines",
        "--triggers",
        "--events",
        "--hex-blob",
        "--default-character-set=utf8mb4",
        "--result-file=$BACKUP_FULL"
    ) -Wait -NoNewWindow -PassThru -RedirectStandardError $BACKUP_LOG
    
    if ($process.ExitCode -eq 0) {
        $endTime = Get-Date
        $duration = $endTime - $startTime
        $fileSize = (Get-Item $BACKUP_FULL).Length / 1MB
        
        Write-Host "✅ Backup complet réussi!" -ForegroundColor Green
        Write-Host "   Taille: $([math]::Round($fileSize, 2)) MB" -ForegroundColor Green
        Write-Host "   Durée: $([math]::Round($duration.TotalSeconds, 2)) secondes" -ForegroundColor Green
    } else {
        throw "Erreur lors du backup complet"
    }
} catch {
    Write-Host "❌ Erreur lors du backup complet" -ForegroundColor Red
    Write-Host "   Voir le log: $BACKUP_LOG" -ForegroundColor Yellow
    exit 1
}

Write-Host ""

# Backup de la structure seulement
Write-Host "📋 Backup de la structure en cours..." -ForegroundColor Cyan
Write-Host "   Fichier: $BACKUP_STRUCTURE" -ForegroundColor Gray

try {
    $process = Start-Process -FilePath $mysqldump_cmd -ArgumentList @(
        "-h", $DB_HOST,
        "-P", $DB_PORT,
        "-u", $DB_USER,
        "-p$DB_PASSWORD_PLAIN",
        "--databases", $DB_NAME,
        "--no-data",
        "--routines",
        "--result-file=$BACKUP_STRUCTURE"
    ) -Wait -NoNewWindow -PassThru
    
    if ($process.ExitCode -eq 0) {
        Write-Host "✅ Backup structure réussi!" -ForegroundColor Green
    } else {
        Write-Host "⚠️  Backup structure a échoué (non critique)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠️  Erreur lors du backup structure (non critique)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  VÉRIFICATIONS" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Compter les tables dans le backup
Write-Host "🔍 Analyse du backup..." -ForegroundColor Yellow
$tables = Select-String -Path $BACKUP_FULL -Pattern "CREATE TABLE" | Measure-Object
$views = Select-String -Path $BACKUP_FULL -Pattern "CREATE.*VIEW" | Measure-Object

Write-Host "   Tables trouvées: $($tables.Count)" -ForegroundColor Cyan
Write-Host "   Vues trouvées: $($views.Count)" -ForegroundColor Cyan

# Afficher quelques premières lignes
Write-Host ""
Write-Host "📄 Aperçu du backup (premières lignes):" -ForegroundColor Yellow
Get-Content $BACKUP_FULL -Head 20 | ForEach-Object {
    Write-Host "   $_" -ForegroundColor Gray
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  RÉSUMÉ" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✅ Backup complet: $BACKUP_FULL" -ForegroundColor Green
Write-Host "✅ Backup structure: $BACKUP_STRUCTURE" -ForegroundColor Green
Write-Host "📊 Tables: $($tables.Count)" -ForegroundColor Cyan
Write-Host "📊 Vues: $($views.Count)" -ForegroundColor Cyan
Write-Host ""
Write-Host "🎯 Prochaines étapes:" -ForegroundColor Yellow
Write-Host "   1. Installer MariaDB 10.6+" -ForegroundColor White
Write-Host "   2. Créer la base de données" -ForegroundColor White
Write-Host "   3. Exécuter: .\restore-to-mariadb.ps1" -ForegroundColor White
Write-Host "   4. Modifier Program.cs (MySqlServerVersion → MariaDbServerVersion)" -ForegroundColor White
Write-Host ""
Write-Host "📖 Guide complet: MIGRATION_MYSQL_TO_MARIADB.md" -ForegroundColor Cyan
Write-Host ""
Write-Host "✨ Backup terminé avec succès!" -ForegroundColor Green
Write-Host ""

