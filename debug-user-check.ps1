# Script de diagnostic pour verifier l'utilisateur dans la base
$baseUrl = "https://localhost:7104"
$email = "jonathankalambayi25@gmail.com"

[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "=== DIAGNOSTIC UTILISATEUR ===" -ForegroundColor Yellow
Write-Host "Email teste: $email" -ForegroundColor Cyan

# Test 1: Demande de reinitialisation
Write-Host "`n1. Test demande de reinitialisation..." -ForegroundColor Green
$body = @{ email = $email } | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/demander" `
                                  -Method POST `
                                  -ContentType "application/json" `
                                  -Body $body
    
    Write-Host "Reponse:" -ForegroundColor Green
    $response | ConvertTo-Json | Write-Host
    
    if ($response.dateExpiration -eq $null) {
        Write-Host "`n❌ PROBLEME: dateExpiration est null!" -ForegroundColor Red
        Write-Host "Cela signifie qu'aucun code n'a ete genere." -ForegroundColor Red
        Write-Host "L'utilisateur n'a probablement pas ete trouve dans la base." -ForegroundColor Red
    } else {
        Write-Host "`n✅ Code genere avec succes!" -ForegroundColor Green
    }
} catch {
    Write-Host "Erreur: $($_.Exception.Message)" -ForegroundColor Red
}

# Test 2: Authentification pour confirmer que l'email existe
Write-Host "`n2. Test d'authentification (pour confirmer l'existence)..." -ForegroundColor Green
$authBody = @{
    emailOuTelephone = $email
    motDePasse = "123456"
    fcmToken = "test"
    deviceType = "test"
    deviceModel = "test"
    osVersion = "test"
} | ConvertTo-Json

try {
    $authResponse = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/authentifier" `
                                      -Method POST `
                                      -ContentType "application/json" `
                                      -Body $authBody
    
    Write-Host "Authentification:" -ForegroundColor Green
    $authResponse | ConvertTo-Json | Write-Host
    
    if ($authResponse.success -eq $true) {
        Write-Host "`n✅ L'utilisateur EXISTE et peut s'authentifier!" -ForegroundColor Green
        Write-Host "Le probleme est donc dans la requete de recherche du PasswordResetService." -ForegroundColor Yellow
    } else {
        Write-Host "`n❌ L'utilisateur n'existe pas ou mot de passe incorrect." -ForegroundColor Red
    }
} catch {
    Write-Host "Erreur d'authentification: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== FIN DIAGNOSTIC ===" -ForegroundColor Yellow
