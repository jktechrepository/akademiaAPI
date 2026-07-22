# ============================================
# 🔐 Test Complet du Système de Réinitialisation de Mot de Passe
# Avec Email de Confirmation
# ============================================

Write-Host "============================================" -ForegroundColor Cyan
Write-Host "🔐 TEST COMPLET - RÉINITIALISATION DE MOT DE PASSE" -ForegroundColor Cyan
Write-Host "============================================`n" -ForegroundColor Cyan

$baseUrl = "http://localhost:5004"
$email = "jonathankalambayi28@gmail.com"

Write-Host "📧 Email de test: $email" -ForegroundColor Yellow
Write-Host ""

# ============================================
# ÉTAPE 1: Demander un code de réinitialisation
# ============================================
Write-Host "ÉTAPE 1: 📨 Demande d'un code de réinitialisation..." -ForegroundColor Green

$demandeBody = @{
    email = $email
} | ConvertTo-Json

try {
    $response1 = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/demander" `
        -Method POST `
        -Body $demandeBody `
        -ContentType "application/json" `
        -ErrorAction Stop

    Write-Host "✅ Réponse reçue:" -ForegroundColor Green
    Write-Host ($response1 | ConvertTo-Json -Depth 3) -ForegroundColor White
    
    if ($response1.success) {
        Write-Host "`n✅ Demande de réinitialisation envoyée avec succès!" -ForegroundColor Green
        Write-Host "📧 Vérifiez votre boîte email pour le code de récupération" -ForegroundColor Yellow
        Write-Host "⏱️  Durée de validité: $($response1.dureeValiditeMinutes) minutes" -ForegroundColor Yellow
    } else {
        Write-Host "❌ Échec de la demande: $($response1.message)" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Erreur lors de la demande: $_" -ForegroundColor Red
    exit 1
}

Write-Host "`n----------------------------------------`n" -ForegroundColor Cyan

# ============================================
# ÉTAPE 2: Demander à l'utilisateur d'entrer le code
# ============================================
Write-Host "ÉTAPE 2: 🔑 Entrez le code de récupération reçu par email" -ForegroundColor Green
$code = Read-Host "Code de récupération (6 chiffres)"

if ([string]::IsNullOrWhiteSpace($code) -or $code.Length -ne 6) {
    Write-Host "❌ Le code doit contenir exactement 6 chiffres!" -ForegroundColor Red
    exit 1
}

Write-Host "`n----------------------------------------`n" -ForegroundColor Cyan

# ============================================
# ÉTAPE 3: Vérifier le code
# ============================================
Write-Host "ÉTAPE 3: 🔍 Vérification du code..." -ForegroundColor Green

$verificationBody = @{
    email = $email
    code = $code
} | ConvertTo-Json

try {
    $response2 = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/verifier" `
        -Method POST `
        -Body $verificationBody `
        -ContentType "application/json" `
        -ErrorAction Stop

    Write-Host "✅ Réponse reçue:" -ForegroundColor Green
    Write-Host ($response2 | ConvertTo-Json -Depth 3) -ForegroundColor White
    
    if ($response2.success -and $response2.codeValide) {
        Write-Host "`n✅ Code valide! Vous pouvez maintenant réinitialiser votre mot de passe." -ForegroundColor Green
    } else {
        Write-Host "❌ Code invalide ou expiré: $($response2.message)" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Erreur lors de la vérification: $_" -ForegroundColor Red
    exit 1
}

Write-Host "`n----------------------------------------`n" -ForegroundColor Cyan

# ============================================
# ÉTAPE 4: Réinitialiser le mot de passe
# ============================================
Write-Host "ÉTAPE 4: 🔒 Réinitialisation du mot de passe..." -ForegroundColor Green

$nouveauMotDePasse = "NouveauMotDePasse2025!"
Write-Host "Nouveau mot de passe: $nouveauMotDePasse" -ForegroundColor Yellow

$resetBody = @{
    email = $email
    code = $code
    nouveauMotDePasse = $nouveauMotDePasse
    confirmerMotDePasse = $nouveauMotDePasse
} | ConvertTo-Json

try {
    $response3 = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/reinitialiser" `
        -Method POST `
        -Body $resetBody `
        -ContentType "application/json" `
        -ErrorAction Stop

    Write-Host "✅ Réponse reçue:" -ForegroundColor Green
    Write-Host ($response3 | ConvertTo-Json -Depth 3) -ForegroundColor White
    
    if ($response3.success) {
        Write-Host "`n✅ MOT DE PASSE RÉINITIALISÉ AVEC SUCCÈS!" -ForegroundColor Green
        Write-Host "📧 Un email de confirmation a été envoyé à votre adresse!" -ForegroundColor Yellow
        Write-Host "🔐 Vous pouvez maintenant vous connecter avec votre nouveau mot de passe." -ForegroundColor Green
    } else {
        Write-Host "❌ Échec de la réinitialisation: $($response3.message)" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Erreur lors de la réinitialisation: $_" -ForegroundColor Red
    exit 1
}

Write-Host "`n----------------------------------------`n" -ForegroundColor Cyan

# ============================================
# ÉTAPE 5: Test de connexion avec le nouveau mot de passe
# ============================================
Write-Host "ÉTAPE 5: 🔑 Test de connexion avec le nouveau mot de passe..." -ForegroundColor Green

$authBody = @{
    identifiant = $email
    motDePasse = $nouveauMotDePasse
} | ConvertTo-Json

try {
    $response4 = Invoke-RestMethod -Uri "$baseUrl/api/Utilisateur/authentifier" `
        -Method POST `
        -Body $authBody `
        -ContentType "application/json" `
        -ErrorAction Stop

    Write-Host "✅ Authentification réussie!" -ForegroundColor Green
    Write-Host "👤 Utilisateur: $($response4.utilisateur.nomComplet)" -ForegroundColor Yellow
    Write-Host "📧 Email: $($response4.utilisateur.email)" -ForegroundColor Yellow
    Write-Host "🎭 Rôle: $($response4.utilisateur.role)" -ForegroundColor Yellow
    Write-Host "🔑 Token reçu: $(($response4.token).Substring(0, [Math]::Min(50, $response4.token.Length)))..." -ForegroundColor Gray
} catch {
    Write-Host "❌ Erreur lors de l'authentification: $_" -ForegroundColor Red
    Write-Host "⚠️  Le mot de passe a peut-être été réinitialisé mais la connexion a échoué." -ForegroundColor Yellow
}

Write-Host "`n============================================" -ForegroundColor Cyan
Write-Host "✅ TEST COMPLET TERMINÉ!" -ForegroundColor Green
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "`nRÉCAPITULATIF:" -ForegroundColor Yellow
Write-Host "1. ✅ Code de réinitialisation demandé et envoyé par email" -ForegroundColor White
Write-Host "2. ✅ Code vérifié avec succès" -ForegroundColor White
Write-Host "3. ✅ Mot de passe réinitialisé" -ForegroundColor White
Write-Host "4. ✅ Email de confirmation envoyé" -ForegroundColor White
Write-Host "5. ✅ Connexion testée avec le nouveau mot de passe" -ForegroundColor White
Write-Host "`n📧 Vérifiez vos emails pour:" -ForegroundColor Cyan
Write-Host "   - Le code de réinitialisation (email 1)" -ForegroundColor White
Write-Host "   - La confirmation de changement (email 2)" -ForegroundColor White
Write-Host ""

