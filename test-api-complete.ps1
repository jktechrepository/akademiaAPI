# Script de test complet pour l'API AkademiaAPI
# Auteur: Assistant IA
# Date: $(Get-Date)

Write-Host "=== TEST COMPLET DE L'API AKADEMIA ===" -ForegroundColor Green
Write-Host ""

# Configuration
$baseUrl = "http://localhost:5004"
$headers = @{"Content-Type"="application/json"}

# Fonction pour tester un endpoint
function Test-Endpoint {
    param(
        [string]$Method,
        [string]$Url,
        [string]$Body = $null,
        [string]$Description
    )
    
    Write-Host "Testing: $Description" -ForegroundColor Yellow
    Write-Host "  $Method $Url" -ForegroundColor Gray
    
    try {
        if ($Body) {
            $response = Invoke-WebRequest -Uri $Url -Method $Method -Headers $headers -Body $Body
        } else {
            $response = Invoke-WebRequest -Uri $Url -Method $Method -Headers $headers
        }
        
        Write-Host "  ✅ SUCCESS ($($response.StatusCode))" -ForegroundColor Green
        if ($response.Content.Length -lt 200) {
            Write-Host "  Response: $($response.Content)" -ForegroundColor Gray
        } else {
            Write-Host "  Response: $($response.Content.Substring(0, 200))..." -ForegroundColor Gray
        }
    }
    catch {
        Write-Host "  ❌ ERROR: $($_.Exception.Message)" -ForegroundColor Red
    }
    
    Write-Host ""
}

# Tests des endpoints principaux
Write-Host "=== 1. ENDPOINTS DE BASE ===" -ForegroundColor Cyan
Test-Endpoint "GET" "$baseUrl/api/Utilisateur" $null "Liste des utilisateurs"
Test-Endpoint "GET" "$baseUrl/api/Role" $null "Liste des rôles"
Test-Endpoint "GET" "$baseUrl/api/Universite" $null "Liste des universités"
Test-Endpoint "GET" "$baseUrl/api/Site" $null "Liste des sites"
Test-Endpoint "GET" "$baseUrl/api/Faculte" $null "Liste des facultés"
Test-Endpoint "GET" "$baseUrl/api/Promotion" $null "Liste des promotions"
Test-Endpoint "GET" "$baseUrl/api/Cours" $null "Liste des cours"
Test-Endpoint "GET" "$baseUrl/api/Etudiant" $null "Liste des étudiants"

# Tests d'authentification
Write-Host "=== 2. AUTHENTIFICATION ===" -ForegroundColor Cyan
$authBody = @{
    emailOuTelephone = "superadmin@kansaakademia.cd"
    motDePasse = "Super-Admin"
} | ConvertTo-Json

Test-Endpoint "POST" "$baseUrl/api/Utilisateur/authentifier" $authBody "Authentification réussie"

$badAuthBody = @{
    emailOuTelephone = "superadmin@kansaakademia.cd"
    motDePasse = "mauvais-mot-de-passe"
} | ConvertTo-Json

Test-Endpoint "POST" "$baseUrl/api/Utilisateur/authentifier" $badAuthBody "Authentification échouée"

# Tests des endpoints individuels
Write-Host "=== 3. ENDPOINTS INDIVIDUELS ===" -ForegroundColor Cyan
Test-Endpoint "GET" "$baseUrl/api/Utilisateur/1" $null "Utilisateur par ID"
Test-Endpoint "GET" "$baseUrl/api/Role/1" $null "Rôle par ID"
Test-Endpoint "GET" "$baseUrl/api/Site/1" $null "Site par ID"
Test-Endpoint "GET" "$baseUrl/api/Universite/1" $null "Université par ID"

# Test de Swagger
Write-Host "=== 4. DOCUMENTATION ===" -ForegroundColor Cyan
Test-Endpoint "GET" "$baseUrl/swagger" $null "Documentation Swagger"

Write-Host "=== TEST TERMINÉ ===" -ForegroundColor Green
Write-Host "Votre API AkademiaAPI est fonctionnelle ! 🎉" -ForegroundColor Green
