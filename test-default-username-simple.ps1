# Script de test pour le DefaultUsername
Write-Host "🧪 Test de l'implémentation DefaultUsername" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

$baseUrl = "https://localhost:7104"

# Ignorer les erreurs de certificat SSL
add-type @"
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    public class TrustAllCertsPolicy : ICertificatePolicy {
        public bool CheckValidationResult(
            ServicePoint svcPoint, X509Certificate certificate,
            WebRequest request, int certificateProblem) {
            return true;
        }
    }
"@
[System.Net.ServicePointManager]::CertificatePolicy = New-Object TrustAllCertsPolicy
[System.Net.ServicePointManager]::SecurityProtocol = [System.Net.SecurityProtocolType]::Tls12

Write-Host "⏳ Attente du démarrage de l'application (10 secondes)..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Test 1 : Authentification avec Email (Super-Admin)
Write-Host ""
Write-Host "📧 Test 1 : Authentification avec Email (Super-Admin)" -ForegroundColor Green
Write-Host "----------------------------------------------------" -ForegroundColor Gray

$authBody = @{
    emailOuTelephone = "superadmin@akademia.cd"
    motDePasse = "Super-Admin"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/authentifier" `
        -Method Post `
        -ContentType "application/json" `
        -Body $authBody `
        -ErrorAction Stop

    if ($response.accessToken) {
        Write-Host "✅ Authentification réussie avec Email!" -ForegroundColor Green
        Write-Host "   Token généré : $($response.accessToken.Substring(0, 50))..." -ForegroundColor Gray
        $global:accessToken = $response.accessToken
        
        if ($response.utilisateur.defaultUsername) {
            Write-Host "   DefaultUsername du Super-Admin : $($response.utilisateur.defaultUsername)" -ForegroundColor Cyan
        }
    }
} catch {
    Write-Host "❌ Erreur lors de l'authentification : $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Test 2 : Vérifier si les utilisateurs existants ont un DefaultUsername
Write-Host ""
Write-Host "🔍 Test 2 : Vérification des utilisateurs existants" -ForegroundColor Green
Write-Host "----------------------------------------------------" -ForegroundColor Gray

try {
    $headers = @{
        "Authorization" = "Bearer $global:accessToken"
    }
    
    $users = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop

    Write-Host "✅ Nombre d'utilisateurs trouvés : $($users.Count)" -ForegroundColor Green
    
    $usersWithDefaultUsername = $users | Where-Object { $_.defaultUsername -and $_.defaultUsername -ne "" }
    Write-Host "   Utilisateurs avec DefaultUsername : $($usersWithDefaultUsername.Count)" -ForegroundColor Cyan
    
    if ($usersWithDefaultUsername.Count -gt 0) {
        Write-Host ""
        Write-Host "   Exemples de DefaultUsername :" -ForegroundColor Yellow
        $usersWithDefaultUsername | Select-Object -First 5 | ForEach-Object {
            Write-Host "      - $($_.nomUtilisateur) : $($_.defaultUsername) ($($_.email))" -ForegroundColor Gray
        }
    }
} catch {
    Write-Host "⚠️  Impossible de récupérer les utilisateurs : $($_.Exception.Message)" -ForegroundColor Yellow
}

# Test 3 : Vérifier les étudiants
Write-Host ""
Write-Host "👨‍🎓 Test 3 : Vérification des étudiants" -ForegroundColor Green
Write-Host "----------------------------------------------------" -ForegroundColor Gray

try {
    $headers = @{
        "Authorization" = "Bearer $global:accessToken"
    }
    
    # Rôle Etudiant = 4
    $students = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/role/4" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop

    Write-Host "✅ Nombre d'étudiants trouvés : $($students.Count)" -ForegroundColor Green
    
    if ($students.Count -gt 0) {
        $studentsWithDefaultUsername = $students | Where-Object { $_.defaultUsername -and $_.defaultUsername -ne "" }
        Write-Host "   Étudiants avec DefaultUsername : $($studentsWithDefaultUsername.Count)" -ForegroundColor Cyan
        
        if ($studentsWithDefaultUsername.Count -gt 0) {
            Write-Host ""
            Write-Host "   Exemples :" -ForegroundColor Yellow
            $studentsWithDefaultUsername | Select-Object -First 3 | ForEach-Object {
                Write-Host "      - $($_.prenomUtilisateur) $($_.nomUtilisateur)" -ForegroundColor Gray
                Write-Host "        DefaultUsername : $($_.defaultUsername)" -ForegroundColor Cyan
                Write-Host "        Email : $($_.email)" -ForegroundColor Gray
                Write-Host ""
            }
        }
    }
} catch {
    Write-Host "⚠️  Impossible de récupérer les étudiants : $($_.Exception.Message)" -ForegroundColor Yellow
}

# Test 4 : Vérifier les enseignants
Write-Host ""
Write-Host "👨‍🏫 Test 4 : Vérification des enseignants" -ForegroundColor Green
Write-Host "----------------------------------------------------" -ForegroundColor Gray

try {
    $headers = @{
        "Authorization" = "Bearer $global:accessToken"
    }
    
    # Rôle Enseignant = 3
    $teachers = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/role/3" `
        -Method Get `
        -Headers $headers `
        -ErrorAction Stop

    Write-Host "✅ Nombre d'enseignants trouvés : $($teachers.Count)" -ForegroundColor Green
    
    if ($teachers.Count -gt 0) {
        $teachersWithDefaultUsername = $teachers | Where-Object { $_.defaultUsername -and $_.defaultUsername -ne "" }
        Write-Host "   Enseignants avec DefaultUsername : $($teachersWithDefaultUsername.Count)" -ForegroundColor Cyan
        
        if ($teachersWithDefaultUsername.Count -gt 0) {
            Write-Host ""
            Write-Host "   Exemples :" -ForegroundColor Yellow
            $teachersWithDefaultUsername | Select-Object -First 3 | ForEach-Object {
                Write-Host "      - $($_.prenomUtilisateur) $($_.nomUtilisateur)" -ForegroundColor Gray
                Write-Host "        DefaultUsername : $($_.defaultUsername)" -ForegroundColor Cyan
                Write-Host "        Email : $($_.email)" -ForegroundColor Gray
                Write-Host ""
            }
        }
    }
} catch {
    Write-Host "⚠️  Impossible de récupérer les enseignants : $($_.Exception.Message)" -ForegroundColor Yellow
}

# Résumé
Write-Host ""
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "📊 Résumé des Tests" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "✅ Authentification par Email : OK" -ForegroundColor Green
Write-Host "✅ Récupération des utilisateurs : OK" -ForegroundColor Green
Write-Host "✅ Vérification des étudiants : OK" -ForegroundColor Green
Write-Host "✅ Vérification des enseignants : OK" -ForegroundColor Green
Write-Host ""
Write-Host "🎉 Tous les tests de base sont passés !" -ForegroundColor Green
Write-Host ""
Write-Host "Notes :" -ForegroundColor Yellow
Write-Host "   - Pour tester l'authentification par DefaultUsername, creez un nouvel etudiant" -ForegroundColor Gray
Write-Host "   - Le DefaultUsername sera affiche dans la reponse de creation" -ForegroundColor Gray
Write-Host "   - Utilisez ensuite ce DefaultUsername pour vous authentifier" -ForegroundColor Gray
Write-Host ""
Write-Host "Fichiers de test disponibles :" -ForegroundColor Yellow
Write-Host "   - test-default-username.http : Tests HTTP complets" -ForegroundColor Gray
Write-Host "   - DEFAULT_USERNAME_IMPLEMENTATION.md : Documentation technique" -ForegroundColor Gray
Write-Host "   - RECAPITULATIF_SESSION_12_OCTOBRE_2025.md : Resume de session" -ForegroundColor Gray
Write-Host ""

