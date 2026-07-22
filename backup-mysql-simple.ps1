# Script de backup MySQL simple pour migration vers MariaDB
# AkademiaAPI - Migration MySQL vers MariaDB

Write-Host "=== BACKUP MYSQL POUR MIGRATION MARIADB ===" -ForegroundColor Cyan
Write-Host ""

# Configuration
$BackupDir = "backup-mysql"
$BackupFile = "$BackupDir\akademia-mysql-backup-$(Get-Date -Format 'yyyyMMdd-HHmmss').sql"
$DatabaseName = "akademiaDb"
$MySQLUser = "kansa"
$MySQLPassword = "kansa2025"

Write-Host "Configuration:" -ForegroundColor Yellow
Write-Host "  Base de donnees: $DatabaseName" -ForegroundColor White
Write-Host "  Utilisateur: $MySQLUser" -ForegroundColor White
Write-Host "  Fichier de backup: $BackupFile" -ForegroundColor White
Write-Host ""

# Creer le dossier de backup
if (!(Test-Path $BackupDir)) {
    New-Item -ItemType Directory -Path $BackupDir -Force
    Write-Host "Dossier de backup cree: $BackupDir" -ForegroundColor Green
}

Write-Host "Demarrage du backup..." -ForegroundColor Yellow

# Commande mysqldump
$MysqlDumpCmd = "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysqldump.exe"
$MysqlDumpArgs = @(
    "--host=localhost",
    "--port=3306",
    "--user=$MySQLUser",
    "--password=$MySQLPassword",
    "--single-transaction",
    "--routines",
    "--triggers",
    "--events",
    "--add-drop-database",
    "--create-options",
    "--databases",
    $DatabaseName
)

try {
    Write-Host "Execution de mysqldump..." -ForegroundColor Yellow
    & $MysqlDumpCmd $MysqlDumpArgs | Out-File -FilePath $BackupFile -Encoding UTF8
    
    if (Test-Path $BackupFile) {
        $FileSize = (Get-Item $BackupFile).Length
        $FileSizeMB = [math]::Round($FileSize / 1MB, 2)
        
        Write-Host ""
        Write-Host "SUCCESS: Backup cree avec succes!" -ForegroundColor Green
        Write-Host "  Fichier: $BackupFile" -ForegroundColor White
        Write-Host "  Taille: $FileSizeMB MB" -ForegroundColor White
        Write-Host ""
        
        # Afficher les premieres lignes du backup
        Write-Host "Apercu du backup:" -ForegroundColor Yellow
        Get-Content $BackupFile -Head 10 | ForEach-Object { Write-Host "  $_" -ForegroundColor Gray }
        Write-Host "  ..." -ForegroundColor Gray
        Write-Host ""
        
    } else {
        throw "Le fichier de backup n'a pas ete cree"
    }
    
} catch {
    Write-Host ""
    Write-Host "ERREUR: Echec du backup MySQL" -ForegroundColor Red
    Write-Host "  Message: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Solutions possibles:" -ForegroundColor Yellow
    Write-Host "  1. Verifier que MySQL est demarre" -ForegroundColor White
    Write-Host "  2. Verifier les identifiants de connexion" -ForegroundColor White
    Write-Host "  3. Verifier que mysqldump est installe" -ForegroundColor White
    Write-Host ""
    exit 1
}

Write-Host "Prochaines etapes:" -ForegroundColor Yellow
Write-Host "  1. Installer MariaDB 10.11" -ForegroundColor White
Write-Host "  2. Executer: .\restore-to-mariadb.ps1" -ForegroundColor White
Write-Host "  3. Modifier Program.cs pour MariaDB" -ForegroundColor White
Write-Host ""
Write-Host "Guide complet: MIGRATION_MYSQL_TO_MARIADB.md" -ForegroundColor Cyan
Write-Host ""
Write-Host "Backup termine avec succes!" -ForegroundColor Green
