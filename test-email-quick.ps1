# 🧪 TEST RAPIDE : ENVOI D'EMAIL
# Ce script teste l'envoi d'email lors de la création d'un enseignant

Write-Host "🧪 TEST RAPIDE - ENVOI D'EMAIL" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan
Write-Host ""

# URL de l'API
$baseUrl = "https://localhost:7104"

# 1. Demander le token JWT
Write-Host "📝 Entrez votre token JWT (ou laissez vide pour ignorer l'auth):" -ForegroundColor Yellow
$token = Read-Host

# 2. Demander l'email de test
Write-Host ""
Write-Host "📧 Entrez l'email de test pour recevoir l'email de bienvenue:" -ForegroundColor Yellow
$emailTest = Read-Host

if ([string]::IsNullOrWhiteSpace($emailTest)) {
    Write-Host "❌ Email requis pour le test !" -ForegroundColor Red
    exit
}

# 3. Préparer les headers
$headers = @{
    "Content-Type" = "application/json"
}

if (-not [string]::IsNullOrWhiteSpace($token)) {
    $headers["Authorization"] = "Bearer $token"
}

# 4. Préparer le body
$body = @{
    matricule = "ENSTEST$(Get-Random -Minimum 1000 -Maximum 9999)"
    nom = "Test"
    postnom = "Email"
    prenom = "User"
    genre = "M"
    dateNaissance = "1990-01-01"
    telephoneEnseignant = "+243900000000"
    emailEnseignant = $emailTest
    etatCivil = "Célibataire"
    specialite = "Test"
    typeEngagement = "Visiteur"
    idUniversite = 1
    province = "Kinshasa"
    ville = "Kinshasa"
    commune = "Ngaliema"
    statut = $true
} | ConvertTo-Json

Write-Host ""
Write-Host "🚀 Envoi de la requête à l'API..." -ForegroundColor Cyan

try {
    # 5. Envoyer la requête
    $response = Invoke-RestMethod -Uri "$baseUrl/api/Enseignant" -Method Post -Headers $headers -Body $body -SkipCertificateCheck
    
    Write-Host ""
    Write-Host "✅ SUCCÈS !" -ForegroundColor Green
    Write-Host "================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "📧 Email programmé pour: $emailTest" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "🔍 Détails de l'enseignant créé:" -ForegroundColor Yellow
    Write-Host "   - ID: $($response.enseignant.idEnseignant)" -ForegroundColor White
    Write-Host "   - Matricule: $($response.enseignant.matricule)" -ForegroundColor White
    Write-Host "   - Nom: $($response.enseignant.prenom) $($response.enseignant.nom) $($response.enseignant.postnom)" -ForegroundColor White
    
    if ($response.compteUtilisateur) {
        Write-Host ""
        Write-Host "👤 Compte utilisateur créé:" -ForegroundColor Yellow
        Write-Host "   - ID Utilisateur: $($response.compteUtilisateur.idUtilisateur)" -ForegroundColor White
        Write-Host "   - Email: $($response.compteUtilisateur.email)" -ForegroundColor White
        Write-Host "   - Téléphone: $($response.compteUtilisateur.telephone)" -ForegroundColor White
        Write-Host "   - Mot de passe: $($response.compteUtilisateur.motDePasseParDefaut)" -ForegroundColor White
        Write-Host "   - Rôle: $($response.compteUtilisateur.role)" -ForegroundColor White
    }
    
    Write-Host ""
    Write-Host "📬 Vérifiez votre boîte de réception (ou le dossier spam) !" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "💡 Si l'email n'arrive pas:" -ForegroundColor Yellow
    Write-Host "   1. Vérifier le dossier spam" -ForegroundColor White
    Write-Host "   2. Vérifier les logs de l'application" -ForegroundColor White
    Write-Host "   3. Rechercher: '📧 Email de bienvenue programmé'" -ForegroundColor White
    Write-Host "   4. Vérifier la configuration Gmail dans appsettings.json" -ForegroundColor White
    
} catch {
    Write-Host ""
    Write-Host "❌ ERREUR !" -ForegroundColor Red
    Write-Host "================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Message d'erreur:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $reader.BaseStream.Position = 0
        $responseBody = $reader.ReadToEnd()
        Write-Host "Détails:" -ForegroundColor Yellow
        Write-Host $responseBody -ForegroundColor Red
    }
    
    Write-Host ""
    Write-Host "💡 Vérifications:" -ForegroundColor Yellow
    Write-Host "   1. L'application est-elle lancée ? (dotnet run)" -ForegroundColor White
    Write-Host "   2. Le token JWT est-il valide ?" -ForegroundColor White
    Write-Host "   3. L'université avec ID=1 existe-t-elle ?" -ForegroundColor White
}

Write-Host ""
Write-Host "🎯 Test terminé !" -ForegroundColor Cyan
Write-Host ""

