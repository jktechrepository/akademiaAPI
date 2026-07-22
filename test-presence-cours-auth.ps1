# Script PowerShell pour tester l'endpoint /api/Presence/cours/{idCours} avec authentification

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "Test de l'endpoint /api/Presence/cours/{idCours}" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Étape 1: Authentification
Write-Host "Étape 1: Authentification..." -ForegroundColor Yellow
$authBody = @{
    emailOuTelephone = "superadmin@akademia.cd"
    motDePasse = "Admin"
    fcmToken = "test-token"
    deviceType = "Web"
} | ConvertTo-Json

try {
    $authResponse = Invoke-RestMethod -Uri "https://localhost:7104/api/Utilisateur/authentifier" `
        -Method POST `
        -Body $authBody `
        -ContentType "application/json"
    
    $token = $authResponse.accessToken
    Write-Host "✅ Authentification réussie!" -ForegroundColor Green
    Write-Host "Token obtenu: $($token.Substring(0,50))..." -ForegroundColor Gray
    Write-Host ""
} catch {
    Write-Host "❌ Erreur d'authentification: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Étape 2: Test de l'endpoint /api/Presence/cours/1
Write-Host "Étape 2: Test de l'endpoint /api/Presence/cours/1..." -ForegroundColor Yellow
$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}

try {
    $presences = Invoke-RestMethod -Uri "https://localhost:7104/api/Presence/cours/1" `
        -Method GET `
        -Headers $headers
    
    Write-Host "✅ SUCCESS: Endpoint fonctionnel!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Résultats:" -ForegroundColor Cyan
    Write-Host "---------" -ForegroundColor Cyan
    Write-Host "Nombre total de présences: $($presences.Count)" -ForegroundColor White
    
    if ($presences.Count -gt 0) {
        Write-Host ""
        Write-Host "Exemple (1ère présence):" -ForegroundColor Cyan
        $presences[0] | Format-List idPresence, idEtudiant, idSeance, dateDuJour, heureArrivee, statutPresence, statut
    } else {
        Write-Host "Aucune présence trouvée pour le cours ID 1" -ForegroundColor Yellow
    }
    
    Write-Host ""
    Write-Host "=====================================" -ForegroundColor Cyan
    Write-Host "✅ Test terminé avec succès!" -ForegroundColor Green
    Write-Host "=====================================" -ForegroundColor Cyan
    
} catch {
    Write-Host "❌ ERREUR: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        Write-Host "Code de statut: $($_.Exception.Response.StatusCode.value__)" -ForegroundColor Red
    }
    exit 1
}

