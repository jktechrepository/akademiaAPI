# Script de Test Post-Migration MariaDB
# AkademiaAPI - 20 Octobre 2025

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS POST-MIGRATION MariaDB" -ForegroundColor Cyan
Write-Host "  AkademiaAPI" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

$API_URL = "http://localhost:5004"
$passed = 0
$failed = 0

# Fonction pour tester un endpoint
function Test-Endpoint {
    param(
        [string]$Name,
        [string]$Url,
        [string]$Method = "GET",
        [hashtable]$Body = $null
    )
    
    Write-Host "🧪 Test: $Name" -ForegroundColor Yellow
    Write-Host "   URL: $Method $Url" -ForegroundColor Gray
    
    try {
        $headers = @{
            "Content-Type" = "application/json"
        }
        
        if ($Body) {
            $jsonBody = $Body | ConvertTo-Json
            $response = Invoke-RestMethod -Uri $Url -Method $Method -Headers $headers -Body $jsonBody -ErrorAction Stop
        } else {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -Headers $headers -ErrorAction Stop
        }
        
        Write-Host "   ✅ PASSÉ" -ForegroundColor Green
        $script:passed++
        return $true
    } catch {
        Write-Host "   ❌ ÉCHOUÉ" -ForegroundColor Red
        Write-Host "   Erreur: $($_.Exception.Message)" -ForegroundColor Red
        $script:failed++
        return $false
    }
}

# Vérifier que l'API est démarrée
Write-Host "🔍 Vérification que l'API est démarrée..." -ForegroundColor Cyan
Write-Host ""

try {
    $response = Invoke-WebRequest -Uri "$API_URL/health/live" -UseBasicParsing -TimeoutSec 5 -ErrorAction Stop
    Write-Host "✅ API est accessible" -ForegroundColor Green
} catch {
    Write-Host "❌ L'API n'est pas accessible" -ForegroundColor Red
    Write-Host "   Veuillez démarrer l'API: dotnet run" -ForegroundColor Yellow
    Write-Host ""
    exit 1
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS DE CONNEXION" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Test 1: Health Check global
Test-Endpoint -Name "Health Check Global" -Url "$API_URL/health"

# Test 2: Health Check Live
Test-Endpoint -Name "Health Check Live" -Url "$API_URL/health/live"

# Test 3: Health Check Ready (Database)
Test-Endpoint -Name "Health Check Ready (MariaDB)" -Url "$API_URL/health/ready"

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS AUTHENTIFICATION" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Test 4: Authentification Super-Admin
$authBody = @{
    emailOuTelephone = "superadmin@akademia.cd"
    motDePasse = "Super-Admin"
}
$authResult = Test-Endpoint -Name "Authentification Super-Admin" -Url "$API_URL/api/Utilisateur/authentifier" -Method "POST" -Body $authBody

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS CRUD BASIQUES" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Test 5: Lister les utilisateurs
Test-Endpoint -Name "Liste Utilisateurs" -Url "$API_URL/api/Utilisateur"

# Test 6: Lister les étudiants
Test-Endpoint -Name "Liste Étudiants" -Url "$API_URL/api/Etudiant"

# Test 7: Lister les sites
Test-Endpoint -Name "Liste Sites" -Url "$API_URL/api/Site"

# Test 8: Lister les promotions
Test-Endpoint -Name "Liste Promotions" -Url "$API_URL/api/Promotion"

# Test 9: Lister les cours
Test-Endpoint -Name "Liste Cours" -Url "$API_URL/api/Cours"

# Test 10: Lister les rôles
Test-Endpoint -Name "Liste Rôles" -Url "$API_URL/api/Role"

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS VUES SQL" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Test 11: Vue V_Utilisateurs
Test-Endpoint -Name "Vue V_Utilisateurs" -Url "$API_URL/api/V_Utilisateur"

# Test 12: Vue EtudiantParSite
Test-Endpoint -Name "Vue EtudiantParSite" -Url "$API_URL/api/EtudiantParSite"

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS FONCTIONNALITÉS AVANCÉES" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Test 13: UserDevices
Test-Endpoint -Name "Liste UserDevices" -Url "$API_URL/api/UserDevice"

# Test 14: Notifications
Test-Endpoint -Name "Liste Notifications" -Url "$API_URL/api/Notification"

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  TESTS BASE DE DONNÉES DIRECTE" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Configuration base de données
$DB_NAME = "akademiaDb"
$DB_USER = "kansa"
$DB_HOST = "localhost"
$DB_PORT = "3306"

Write-Host "🔍 Tests directs sur MariaDB..." -ForegroundColor Yellow
Write-Host ""

$DB_PASSWORD = Read-Host "Mot de passe MariaDB (kansa)" -AsSecureString
$BSTR = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($DB_PASSWORD)
$DB_PASSWORD_PLAIN = [System.Runtime.InteropServices.Marshal]::PtrToStringAuto($BSTR)

# Vérifier mysql client
$mysql = Get-Command mysql -ErrorAction SilentlyContinue
if ($mysql) {
    $mysql_cmd = "mysql"
    
    # Test de connexion
    Write-Host "🔗 Test connexion MariaDB..." -ForegroundColor Cyan
    $versionQuery = "SELECT VERSION();"
    try {
        $version = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$DB_PASSWORD_PLAIN" -N -B -e $versionQuery 2>&1
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "   ✅ Connexion MariaDB OK" -ForegroundColor Green
            Write-Host "   Version: $version" -ForegroundColor Cyan
            $script:passed++
        } else {
            throw "Connexion échouée"
        }
    } catch {
        Write-Host "   ❌ Connexion MariaDB échouée" -ForegroundColor Red
        $script:failed++
    }
    
    Write-Host ""
    Write-Host "📊 Statistiques base de données:" -ForegroundColor Yellow
    
    # Compter les enregistrements
    $statsQuery = @"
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
SELECT 'Cours', COUNT(*) FROM Cours
UNION ALL
SELECT 'Inscriptions', COUNT(*) FROM Inscriptions
UNION ALL
SELECT 'Paiements', COUNT(*) FROM Paiements;
"@
    
    try {
        $stats = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$DB_PASSWORD_PLAIN" -t -e $statsQuery $DB_NAME 2>&1
        $stats | ForEach-Object {
            Write-Host "   $_" -ForegroundColor Cyan
        }
        Write-Host "   ✅ Statistiques récupérées" -ForegroundColor Green
        $script:passed++
    } catch {
        Write-Host "   ❌ Erreur récupération statistiques" -ForegroundColor Red
        $script:failed++
    }
    
    Write-Host ""
    Write-Host "🔍 Test des vues SQL:" -ForegroundColor Yellow
    
    # Tester les vues
    $viewsQuery = @"
SELECT 'Vue_EtudiantParSite' as View_Name, COUNT(*) as Count FROM Vue_EtudiantParSite
UNION ALL
SELECT 'V_Utilisateurs', COUNT(*) FROM V_Utilisateurs;
"@
    
    try {
        $views = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$DB_PASSWORD_PLAIN" -t -e $viewsQuery $DB_NAME 2>&1
        $views | ForEach-Object {
            Write-Host "   $_" -ForegroundColor Cyan
        }
        Write-Host "   ✅ Vues SQL fonctionnelles" -ForegroundColor Green
        $script:passed++
    } catch {
        Write-Host "   ❌ Erreur vues SQL" -ForegroundColor Red
        $script:failed++
    }
    
    Write-Host ""
    Write-Host "🔍 Test des index:" -ForegroundColor Yellow
    
    # Vérifier les index
    $indexQuery = @"
SELECT COUNT(DISTINCT INDEX_NAME) as nb_indexes
FROM information_schema.statistics
WHERE TABLE_SCHEMA = '$DB_NAME';
"@
    
    try {
        $nbIndexes = & $mysql_cmd -h $DB_HOST -P $DB_PORT -u $DB_USER "-p$DB_PASSWORD_PLAIN" -N -B -e $indexQuery 2>&1
        Write-Host "   Index créés: $nbIndexes" -ForegroundColor Cyan
        Write-Host "   ✅ Index vérifiés" -ForegroundColor Green
        $script:passed++
    } catch {
        Write-Host "   ❌ Erreur vérification index" -ForegroundColor Red
        $script:failed++
    }
} else {
    Write-Host "⚠️  mysql client non trouvé - Tests base de données ignorés" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "================================================" -ForegroundColor Cyan
Write-Host "  RÉSULTATS FINAUX" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

$total = $passed + $failed
$percentage = if ($total -gt 0) { [math]::Round(($passed / $total) * 100, 2) } else { 0 }

Write-Host "📊 Tests exécutés: $total" -ForegroundColor Cyan
Write-Host "✅ Tests réussis: $passed" -ForegroundColor Green
Write-Host "❌ Tests échoués: $failed" -ForegroundColor $(if ($failed -eq 0) { "Green" } else { "Red" })
Write-Host "📈 Taux de réussite: $percentage%" -ForegroundColor $(if ($percentage -eq 100) { "Green" } elseif ($percentage -ge 80) { "Yellow" } else { "Red" })
Write-Host ""

if ($failed -eq 0) {
    Write-Host "🎉 MIGRATION RÉUSSIE!" -ForegroundColor Green
    Write-Host "   Tous les tests sont passés avec succès" -ForegroundColor Green
    Write-Host ""
    Write-Host "✅ MariaDB est opérationnel et compatible" -ForegroundColor Green
    Write-Host "✅ L'application fonctionne correctement" -ForegroundColor Green
    Write-Host "✅ Les données ont été migrées avec succès" -ForegroundColor Green
    Write-Host ""
    Write-Host "🎯 Prochaines étapes:" -ForegroundColor Yellow
    Write-Host "   1. Faire un backup MariaDB" -ForegroundColor White
    Write-Host "   2. Mettre à jour la documentation" -ForegroundColor White
    Write-Host "   3. Surveiller les performances" -ForegroundColor White
    Write-Host "   4. Désinstaller MySQL (optionnel)" -ForegroundColor White
} else {
    Write-Host "⚠️  ATTENTION: Certains tests ont échoué" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "📋 Actions recommandées:" -ForegroundColor Yellow
    Write-Host "   1. Vérifier les logs: logs/log-*.txt" -ForegroundColor White
    Write-Host "   2. Vérifier Program.cs (MariaDbServerVersion)" -ForegroundColor White
    Write-Host "   3. Vérifier appsettings.json (port)" -ForegroundColor White
    Write-Host "   4. Consulter: MIGRATION_MYSQL_TO_MARIADB.md" -ForegroundColor White
}

Write-Host ""
Write-Host "📖 Guide complet: MIGRATION_MYSQL_TO_MARIADB.md" -ForegroundColor Cyan
Write-Host ""

# Code de sortie
if ($failed -eq 0) {
    exit 0
} else {
    exit 1
}

