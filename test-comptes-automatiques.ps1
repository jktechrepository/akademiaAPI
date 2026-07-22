# Script de test automatique - Création de comptes utilisateurs
# Date: 10 Octobre 2025

$baseUrl = "http://localhost:5004"
$global:emailEtudiant = ""
$global:emailEnseignant = ""

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "TEST CREATION AUTOMATIQUE DE COMPTES" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

# Fonction pour afficher les résultats
function Show-Result {
    param($title, $response, $status)
    
    Write-Host "`n$title" -ForegroundColor Yellow
    Write-Host "Status: $status" -ForegroundColor $(if($status -eq 200 -or $status -eq 201) { "Green" } else { "Red" })
    
    if ($response) {
        $response | ConvertTo-Json -Depth 5 | Write-Host
    }
}

# Fonction pour extraire l'email du compte créé
function Get-EmailFromResponse {
    param($response)
    
    if ($response.compteUtilisateur) {
        return $response.compteUtilisateur.email
    }
    elseif ($response.adminUser) {
        return $response.adminUser.email
    }
    return $null
}

Write-Host "🔍 Étape 1: Vérification de l'API..." -ForegroundColor Cyan
try {
    $health = Invoke-RestMethod -Uri "$baseUrl/swagger" -Method Get -ErrorAction Stop
    Write-Host "✅ API accessible sur $baseUrl" -ForegroundColor Green
}
catch {
    Write-Host "❌ API non accessible. Assurez-vous que l'API est lancée." -ForegroundColor Red
    Write-Host "Commande: dotnet run" -ForegroundColor Yellow
    exit
}

Write-Host "`n🎓 Étape 2: Test création ÉTUDIANT..." -ForegroundColor Cyan

$minuteActuelle = (Get-Date).Minute.ToString("00")
Write-Host "⏰ Minute actuelle: $minuteActuelle" -ForegroundColor Yellow

$inscriptionData = @{
    type = "Inscription"
    idSite = 1
    idPromotion = 1
    idAnneeAccademique = 1
    dateInscription = (Get-Date).ToString("yyyy-MM-ddTHH:mm:ss")
    statutInscription = "Confirmé"
    nomEtudiant = "TEST"
    postnomEtudiant = "ETUDIANT"
    prenomEtudiant = "Demo"
    genreEtudiant = "M"
    dateNaissanceEtudiant = "2005-01-01T00:00:00"
    lieuNaissanceEtudiant = "Kinshasa"
    nationaliteEtudiant = "Congolais"
    provinceEtudiant = "Kinshasa"
    villeEtudiant = "Kinshasa"
    communeEtudiant = "Gombe"
    quartierEtudiant = "Centre"
    avenueEtudiant = "Victoria"
    numeroEtudiant = "1"
    nomCompletTuteur = "Parent TEST"
    telephoneTuteur = "+243999999999"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/Inscription/Kansa%20Akademique" `
        -Method Post `
        -Body $inscriptionData `
        -ContentType "application/json"
    
    Show-Result "📝 Inscription créée" $response 201
    
    if ($response.compteUtilisateur) {
        $global:emailEtudiant = $response.compteUtilisateur.email
        Write-Host "`n✅ COMPTE ÉTUDIANT CRÉÉ:" -ForegroundColor Green
        Write-Host "   Email: $($response.compteUtilisateur.email)" -ForegroundColor White
        Write-Host "   Mot de passe: 123456" -ForegroundColor White
        Write-Host "   Nom: $($response.compteUtilisateur.nomComplet)" -ForegroundColor White
        Write-Host "   Rôle: $($response.compteUtilisateur.role)" -ForegroundColor White
    }
    else {
        Write-Host "⚠️ Compte utilisateur non créé (vérifier les logs)" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "❌ Erreur lors de la création de l'inscription" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
}

Write-Host "`n👨‍🏫 Étape 3: Test création ENSEIGNANT..." -ForegroundColor Cyan

$minuteActuelle = (Get-Date).Minute.ToString("00")
Write-Host "⏰ Minute actuelle: $minuteActuelle" -ForegroundColor Yellow

$enseignantData = @{
    matricule = "ENS2025TEST"
    nom = "DEMO"
    postnom = "ENSEIGNANT"
    prenom = "Test"
    genre = "M"
    dateNaissance = "1985-01-01T00:00:00"
    telephoneEnseignant = "+243888888888"
    emailEnseignant = "demo.enseignant@example.com"
    etatCivil = "Célibataire"
    specialite = "Test"
    typeEngagement = "Visiteur"
    idUniversite = 1
    province = "Kinshasa"
    ville = "Kinshasa"
    commune = "Gombe"
    quartier = "Test"
    avenue = "Test"
    numero = "1"
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/Enseignant" `
        -Method Post `
        -Body $enseignantData `
        -ContentType "application/json"
    
    Show-Result "📝 Enseignant créé" $response 201
    
    if ($response.compteUtilisateur) {
        $global:emailEnseignant = $response.compteUtilisateur.email
        Write-Host "`n✅ COMPTE ENSEIGNANT CRÉÉ:" -ForegroundColor Green
        Write-Host "   Email: $($response.compteUtilisateur.email)" -ForegroundColor White
        Write-Host "   Mot de passe: 123456" -ForegroundColor White
        Write-Host "   Nom: $($response.compteUtilisateur.nomComplet)" -ForegroundColor White
        Write-Host "   Rôle: $($response.compteUtilisateur.role)" -ForegroundColor White
    }
    else {
        Write-Host "⚠️ Compte utilisateur non créé (vérifier les logs)" -ForegroundColor Yellow
    }
}
catch {
    Write-Host "❌ Erreur lors de la création de l'enseignant" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
}

# Test de connexion pour l'étudiant
if ($global:emailEtudiant) {
    Write-Host "`n🔐 Étape 4: Test connexion ÉTUDIANT..." -ForegroundColor Cyan
    
    $authData = @{
        emailOuTelephone = $global:emailEtudiant
        motDePasse = "123456"
    } | ConvertTo-Json
    
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/authentifier" `
            -Method Post `
            -Body $authData `
            -ContentType "application/json"
        
        if ($response.doitChangerMotDePasse -eq $true) {
            Write-Host "✅ FLAG 'doitChangerMotDePasse' PRÉSENT (comme attendu)" -ForegroundColor Green
            Write-Host "   Message: $($response.message)" -ForegroundColor White
        }
        else {
            Write-Host "❌ FLAG 'doitChangerMotDePasse' ABSENT (problème !)" -ForegroundColor Red
        }
    }
    catch {
        Write-Host "❌ Erreur lors de la connexion" -ForegroundColor Red
        Write-Host $_.Exception.Message -ForegroundColor Red
    }
}

# Test de connexion pour l'enseignant
if ($global:emailEnseignant) {
    Write-Host "`n🔐 Étape 5: Test connexion ENSEIGNANT..." -ForegroundColor Cyan
    
    $authData = @{
        emailOuTelephone = $global:emailEnseignant
        motDePasse = "123456"
    } | ConvertTo-Json
    
    try {
        $response = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/authentifier" `
            -Method Post `
            -Body $authData `
            -ContentType "application/json"
        
        if ($response.doitChangerMotDePasse -eq $true) {
            Write-Host "✅ FLAG 'doitChangerMotDePasse' PRÉSENT (comme attendu)" -ForegroundColor Green
            Write-Host "   Message: $($response.message)" -ForegroundColor White
        }
        else {
            Write-Host "❌ FLAG 'doitChangerMotDePasse' ABSENT (problème !)" -ForegroundColor Red
        }
    }
    catch {
        Write-Host "❌ Erreur lors de la connexion" -ForegroundColor Red
        Write-Host $_.Exception.Message -ForegroundColor Red
    }
}

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "RÉSUMÉ DES TESTS" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

if ($global:emailEtudiant) {
    Write-Host "`n✅ ÉTUDIANT:" -ForegroundColor Green
    Write-Host "   Email: $global:emailEtudiant" -ForegroundColor White
    Write-Host "   Mot de passe initial: 123456" -ForegroundColor White
    Write-Host "   Doit changer: OUI" -ForegroundColor Yellow
}
else {
    Write-Host "`n❌ ÉTUDIANT: Non testé" -ForegroundColor Red
}

if ($global:emailEnseignant) {
    Write-Host "`n✅ ENSEIGNANT:" -ForegroundColor Green
    Write-Host "   Email: $global:emailEnseignant" -ForegroundColor White
    Write-Host "   Mot de passe initial: 123456" -ForegroundColor White
    Write-Host "   Doit changer: OUI" -ForegroundColor Yellow
}
else {
    Write-Host "`n❌ ENSEIGNANT: Non testé" -ForegroundColor Red
}

Write-Host "`n📚 Documentation:" -ForegroundColor Cyan
Write-Host "   - GUIDE_TEST_COMPLET.md" -ForegroundColor White
Write-Host "   - test-inscription-avec-compte-etudiant.http" -ForegroundColor White
Write-Host "   - test-enseignant-avec-compte-utilisateur.http" -ForegroundColor White
Write-Host "   - SYSTEME_CREATION_COMPTES_AUTOMATIQUE.md" -ForegroundColor White

Write-Host "`n✨ Tests terminés !`n" -ForegroundColor Green

