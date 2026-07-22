# Script de débogage pour l'Eager Loading
# Ce script teste l'API et affiche des informations de débogage

Write-Host "🔍 Test de débogage de l'Eager Loading" -ForegroundColor Cyan
Write-Host "=======================================" -ForegroundColor Cyan

# URL de l'API
$apiUrl = "https://localhost:7104/api"

# Test 1: Vérifier si l'API est accessible
Write-Host "`n1. Test de connectivité à l'API..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/Utilisateur/19" -Method GET -SkipCertificateCheck
    Write-Host "✅ API accessible" -ForegroundColor Green
} catch {
    Write-Host "❌ API non accessible: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test 2: Vérifier la structure de la réponse
Write-Host "`n2. Analyse de la structure de la réponse..." -ForegroundColor Yellow
$jsonResponse = $response | ConvertTo-Json -Depth 10
Write-Host "Réponse JSON:" -ForegroundColor Cyan
Write-Host $jsonResponse

# Test 3: Vérifier si les propriétés de navigation existent
Write-Host "`n3. Vérification des propriétés de navigation..." -ForegroundColor Yellow

if ($response.PSObject.Properties.Name -contains "role") {
    Write-Host "✅ Propriété 'role' présente" -ForegroundColor Green
    if ($response.role -ne $null) {
        Write-Host "   - role.idRole: $($response.role.idRole)" -ForegroundColor Green
        Write-Host "   - role.nom: $($response.role.nom)" -ForegroundColor Green
    } else {
        Write-Host "   - role est null" -ForegroundColor Red
    }
} else {
    Write-Host "❌ Propriété 'role' manquante" -ForegroundColor Red
}

if ($response.PSObject.Properties.Name -contains "universite") {
    Write-Host "✅ Propriété 'universite' présente" -ForegroundColor Green
    if ($response.universite -ne $null) {
        Write-Host "   - universite.idUniversite: $($response.universite.idUniversite)" -ForegroundColor Green
        Write-Host "   - universite.nomUniversite: $($response.universite.nomUniversite)" -ForegroundColor Green
        if ($response.universite.PSObject.Properties.Name -contains "sites") {
            Write-Host "   - universite.sites: $($response.universite.sites.Count) sites" -ForegroundColor Green
        } else {
            Write-Host "   - universite.sites manquant" -ForegroundColor Red
        }
    } else {
        Write-Host "   - universite est null" -ForegroundColor Red
    }
} else {
    Write-Host "❌ Propriété 'universite' manquante" -ForegroundColor Red
}

# Test 4: Vérifier les IDs
Write-Host "`n4. Vérification des IDs..." -ForegroundColor Yellow
Write-Host "   - idRole: $($response.idRole)" -ForegroundColor Cyan
Write-Host "   - idUniversite: $($response.idUniversite)" -ForegroundColor Cyan

# Test 5: Test avec un autre utilisateur si possible
Write-Host "`n5. Test avec d'autres utilisateurs..." -ForegroundColor Yellow
try {
    $users = Invoke-RestMethod -Uri "$apiUrl/Utilisateur" -Method GET -SkipCertificateCheck
    Write-Host "   - Nombre total d'utilisateurs: $($users.Count)" -ForegroundColor Cyan
    
    # Tester avec les 3 premiers utilisateurs
    for ($i = 0; $i -lt [Math]::Min(3, $users.Count); $i++) {
        $userId = $users[$i].idUtilisateur
        Write-Host "   - Test utilisateur ID: $userId" -ForegroundColor Cyan
        
        $userResponse = Invoke-RestMethod -Uri "$apiUrl/Utilisateur/$userId" -Method GET -SkipCertificateCheck
        
        $hasRole = $userResponse.PSObject.Properties.Name -contains "role" -and $userResponse.role -ne $null
        $hasUniversite = $userResponse.PSObject.Properties.Name -contains "universite" -and $userResponse.universite -ne $null
        
        if ($hasRole -and $hasUniversite) {
            Write-Host "     ✅ Eager Loading fonctionne" -ForegroundColor Green
        } else {
            Write-Host "     ❌ Eager Loading ne fonctionne pas" -ForegroundColor Red
            Write-Host "       - Role: $hasRole" -ForegroundColor Red
            Write-Host "       - Universite: $hasUniversite" -ForegroundColor Red
        }
    }
} catch {
    Write-Host "❌ Erreur lors du test des utilisateurs: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`nTest de debogage termine" -ForegroundColor Cyan
