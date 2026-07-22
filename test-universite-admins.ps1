# Script de test pour l'endpoint GET /api/Universite/{id} avec les utilisateurs Admin

Write-Host "🧪 Test de l'endpoint GET /api/Universite/{id} avec les utilisateurs Admin" -ForegroundColor Cyan

# 1. Authentification
Write-Host "`n1️⃣ Authentification..." -ForegroundColor Yellow
$authBody = @{
    emailOuTelephone = "superadmin@akademia.cd"
    motDePasse = "Admin"
} | ConvertTo-Json

try {
    $authResponse = Invoke-RestMethod -Uri "https://localhost:7104/api/Utilisateur/authentifier" -Method Post -Body $authBody -ContentType "application/json" -SkipCertificateCheck
    $token = $authResponse.accessToken
    Write-Host "✅ Authentification réussie!" -ForegroundColor Green
} catch {
    Write-Host "❌ Échec de l'authentification: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# 2. Test avec université ID = 1
Write-Host "`n2️⃣ Test avec université ID = 1..." -ForegroundColor Yellow
try {
    $headers = @{
        "Authorization" = "Bearer $token"
        "Content-Type" = "application/json"
    }
    
    $response = Invoke-RestMethod -Uri "https://localhost:7104/api/Universite/1" -Method Get -Headers $headers -SkipCertificateCheck
    
    Write-Host "✅ Réponse reçue pour l'université ID = 1" -ForegroundColor Green
    Write-Host "📊 Université: $($response.universite.nomUniversite)" -ForegroundColor Cyan
    Write-Host "🏢 Nombre de sites: $($response.universite.sites.Count)" -ForegroundColor Cyan
    Write-Host "👥 Nombre d'admins: $($response.adminUsers.Count)" -ForegroundColor Cyan
    
    if ($response.adminUsers.Count -gt 0) {
        Write-Host "`n👤 Liste des administrateurs:" -ForegroundColor Yellow
        foreach ($admin in $response.adminUsers) {
            Write-Host "   - $($admin.nomUtilisateur) $($admin.postNomUtilisateur) $($admin.prenomUtilisateur) ($($admin.email))" -ForegroundColor White
        }
    } else {
        Write-Host "⚠️ Aucun administrateur trouvé pour cette université" -ForegroundColor Yellow
    }
    
} catch {
    Write-Host "❌ Erreur lors du test université ID = 1: $($_.Exception.Message)" -ForegroundColor Red
}

# 3. Test avec université ID = 2
Write-Host "`n3️⃣ Test avec université ID = 2..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "https://localhost:7104/api/Universite/2" -Method Get -Headers $headers -SkipCertificateCheck
    
    Write-Host "✅ Réponse reçue pour l'université ID = 2" -ForegroundColor Green
    Write-Host "📊 Université: $($response.universite.nomUniversite)" -ForegroundColor Cyan
    Write-Host "🏢 Nombre de sites: $($response.universite.sites.Count)" -ForegroundColor Cyan
    Write-Host "👥 Nombre d'admins: $($response.adminUsers.Count)" -ForegroundColor Cyan
    
} catch {
    Write-Host "❌ Erreur lors du test université ID = 2: $($_.Exception.Message)" -ForegroundColor Red
}

# 4. Test avec université inexistante
Write-Host "`n4️⃣ Test avec université inexistante (ID = 999)..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "https://localhost:7104/api/Universite/999" -Method Get -Headers $headers -SkipCertificateCheck
    Write-Host "❌ Erreur: L'université inexistante a retourné une réponse (ne devrait pas arriver)" -ForegroundColor Red
} catch {
    Write-Host "✅ Comportement attendu: Université inexistante retourne une erreur" -ForegroundColor Green
}

Write-Host "`n🎉 Tests terminés!" -ForegroundColor Green
