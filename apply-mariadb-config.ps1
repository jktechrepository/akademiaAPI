# Script d'Application Automatique Configuration MariaDB
# AkademiaAPI - 20 Octobre 2025

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  Configuration MariaDB - AkademiaAPI" -ForegroundColor Cyan
Write-Host "  Modification automatique de Program.cs" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

$PROGRAM_CS = "Program.cs"

# Vérifier que Program.cs existe
if (-not (Test-Path $PROGRAM_CS)) {
    Write-Host "❌ Fichier Program.cs introuvable" -ForegroundColor Red
    Write-Host "   Assurez-vous d'être dans le dossier racine du projet" -ForegroundColor Yellow
    exit 1
}

# Créer une sauvegarde
$BACKUP_FILE = "Program.cs.backup.$(Get-Date -Format 'yyyyMMdd_HHmmss')"
Copy-Item $PROGRAM_CS $BACKUP_FILE
Write-Host "✅ Sauvegarde créée: $BACKUP_FILE" -ForegroundColor Green
Write-Host ""

# Lire le contenu
$content = Get-Content $PROGRAM_CS -Raw

# Détecter la configuration actuelle
if ($content -match 'MariaDbServerVersion') {
    Write-Host "⚠️  MariaDB semble déjà configuré dans Program.cs" -ForegroundColor Yellow
    Write-Host ""
    $continue = Read-Host "Voulez-vous quand même modifier la version? (o/n)"
    if ($continue -ne "o") {
        Write-Host "❌ Annulé" -ForegroundColor Red
        Remove-Item $BACKUP_FILE
        exit 0
    }
}

# Demander la version de MariaDB
Write-Host "🔍 Quelle version de MariaDB avez-vous installée?" -ForegroundColor Yellow
Write-Host ""
Write-Host "Versions courantes:" -ForegroundColor Cyan
Write-Host "   [1] MariaDB 10.6 LTS" -ForegroundColor White
Write-Host "   [2] MariaDB 10.11 LTS (Recommandé)" -ForegroundColor White
Write-Host "   [3] MariaDB 11.0" -ForegroundColor White
Write-Host "   [4] MariaDB 11.1" -ForegroundColor White
Write-Host "   [5] Autre (saisie manuelle)" -ForegroundColor White
Write-Host ""

$versionChoice = Read-Host "Votre choix (1-5)"

switch ($versionChoice) {
    "1" { $mariadbVersion = "10, 6, 0" }
    "2" { $mariadbVersion = "10, 11, 0" }
    "3" { $mariadbVersion = "11, 0, 0" }
    "4" { $mariadbVersion = "11, 1, 0" }
    "5" {
        Write-Host ""
        Write-Host "Pour connaître votre version, exécutez:" -ForegroundColor Yellow
        Write-Host "   mysql -V" -ForegroundColor Gray
        Write-Host "   ou: SELECT VERSION();" -ForegroundColor Gray
        Write-Host ""
        $major = Read-Host "Version majeure (ex: 10)"
        $minor = Read-Host "Version mineure (ex: 11)"
        $patch = Read-Host "Version patch (ex: 0)"
        $mariadbVersion = "$major, $minor, $patch"
    }
    default {
        Write-Host "❌ Choix invalide" -ForegroundColor Red
        Remove-Item $BACKUP_FILE
        exit 1
    }
}

Write-Host ""
Write-Host "📝 Configuration sélectionnée:" -ForegroundColor Cyan
Write-Host "   Version: $mariadbVersion" -ForegroundColor White
Write-Host ""

# Remplacer MySqlServerVersion par MariaDbServerVersion
$pattern = 'new MySqlServerVersion\(new Version\([^)]+\)\)'
$replacement = "new MariaDbServerVersion(new Version($mariadbVersion))"

if ($content -match $pattern) {
    $newContent = $content -replace $pattern, $replacement
    
    # Sauvegarder les modifications
    $newContent | Out-File -FilePath $PROGRAM_CS -Encoding UTF8 -NoNewline
    
    Write-Host "✅ Program.cs modifié avec succès!" -ForegroundColor Green
    Write-Host ""
    Write-Host "📋 Modifications appliquées:" -ForegroundColor Yellow
    Write-Host "   MySqlServerVersion → MariaDbServerVersion" -ForegroundColor Green
    Write-Host "   Version: $mariadbVersion" -ForegroundColor Green
} else {
    Write-Host "⚠️  Pattern MySqlServerVersion non trouvé" -ForegroundColor Yellow
    Write-Host "   Le fichier a peut-être déjà été modifié" -ForegroundColor Yellow
    
    # Essayer avec MariaDbServerVersion
    $mariadbPattern = 'new MariaDbServerVersion\(new Version\([^)]+\)\)'
    if ($content -match $mariadbPattern) {
        $newContent = $content -replace $mariadbPattern, $replacement
        $newContent | Out-File -FilePath $PROGRAM_CS -Encoding UTF8 -NoNewline
        
        Write-Host "✅ Version MariaDB mise à jour!" -ForegroundColor Green
        Write-Host "   Nouvelle version: $mariadbVersion" -ForegroundColor Green
    } else {
        Write-Host "❌ Impossible de trouver la configuration du serveur" -ForegroundColor Red
        Write-Host "   Modification manuelle requise" -ForegroundColor Yellow
        
        # Restaurer le backup
        Copy-Item $BACKUP_FILE $PROGRAM_CS -Force
        Write-Host "   Fichier restauré depuis le backup" -ForegroundColor Yellow
        exit 1
    }
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  VÉRIFICATION" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Compiler pour vérifier
Write-Host "🔨 Compilation de l'application..." -ForegroundColor Cyan
$buildOutput = dotnet build 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Compilation réussie!" -ForegroundColor Green
} else {
    Write-Host "❌ Erreur de compilation" -ForegroundColor Red
    Write-Host ""
    Write-Host "Sortie de la compilation:" -ForegroundColor Yellow
    $buildOutput | ForEach-Object { Write-Host "   $_" -ForegroundColor Gray }
    Write-Host ""
    Write-Host "⚠️  Voulez-vous restaurer le backup? (o/n)" -ForegroundColor Yellow
    $restore = Read-Host
    
    if ($restore -eq "o") {
        Copy-Item $BACKUP_FILE $PROGRAM_CS -Force
        Write-Host "✅ Fichier restauré depuis le backup" -ForegroundColor Green
    }
    
    exit 1
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  RÉSUMÉ" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "✅ Configuration MariaDB appliquée" -ForegroundColor Green
Write-Host "✅ Sauvegarde créée: $BACKUP_FILE" -ForegroundColor Green
Write-Host "✅ Compilation réussie" -ForegroundColor Green
Write-Host ""
Write-Host "🎯 Prochaines étapes:" -ForegroundColor Yellow
Write-Host "   1. Vérifier appsettings.json (port si nécessaire)" -ForegroundColor White
Write-Host "   2. Démarrer l'application: dotnet run" -ForegroundColor White
Write-Host "   3. Tester: .\test-after-migration.ps1" -ForegroundColor White
Write-Host ""
Write-Host "📖 Guide complet: MIGRATION_MYSQL_TO_MARIADB.md" -ForegroundColor Cyan
Write-Host ""
Write-Host "✨ Configuration terminée avec succès!" -ForegroundColor Green
Write-Host ""

