# Script de test pour le système de réinitialisation de mot de passe
# Utilisation: .\test-password-reset.ps1

Write-Host "🔐 Test du système de réinitialisation de mot de passe" -ForegroundColor Green
Write-Host "=================================================" -ForegroundColor Green

$baseUrl = "https://localhost:7104"
$email = Read-Host "Entrez l'email à tester"

# Ignorer les erreurs SSL pour les tests locaux
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

try {
    Write-Host "`n📧 1. Test de demande de réinitialisation..." -ForegroundColor Yellow
    
    $requestBody = @{
        email = $email
    } | ConvertTo-Json
    
    $response = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/demander" `
                                  -Method POST `
                                  -ContentType "application/json" `
                                  -Body $requestBody
    
    Write-Host "✅ Réponse reçue:" -ForegroundColor Green
    $response | ConvertTo-Json -Depth 3 | Write-Host
    
    if ($response.success -eq $true) {
        Write-Host "`n📧 Email envoyé ! Vérifiez votre boîte de réception." -ForegroundColor Green
        Write-Host "💡 Le code de récupération est valide pendant 15 minutes." -ForegroundColor Cyan
        
        $code = Read-Host "`nEntrez le code de récupération reçu"
        
        Write-Host "`n🔍 2. Test de vérification du code..." -ForegroundColor Yellow
        
        $verifyBody = @{
            email = $email
            codeRecuperation = $code
        } | ConvertTo-Json
        
        $verifyResponse = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/verifier-code" `
                                           -Method POST `
                                           -ContentType "application/json" `
                                           -Body $verifyBody
        
        Write-Host "✅ Réponse de vérification:" -ForegroundColor Green
        $verifyResponse | ConvertTo-Json -Depth 3 | Write-Host
        
        if ($verifyResponse.estValide -eq $true) {
            Write-Host "`n🔐 3. Test de réinitialisation du mot de passe..." -ForegroundColor Yellow
            
            $newPassword = Read-Host "Entrez le nouveau mot de passe" -AsSecureString
            $newPasswordPlain = [Runtime.InteropServices.Marshal]::PtrToStringAuto([Runtime.InteropServices.Marshal]::SecureStringToBSTR($newPassword))
            
            $resetBody = @{
                email = $email
                codeRecuperation = $code
                nouveauMotDePasse = $newPasswordPlain
                confirmationMotDePasse = $newPasswordPlain
            } | ConvertTo-Json
            
            $resetResponse = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/reinitialiser" `
                                              -Method POST `
                                              -ContentType "application/json" `
                                              -Body $resetBody
            
            Write-Host "✅ Réponse de réinitialisation:" -ForegroundColor Green
            $resetResponse | ConvertTo-Json -Depth 3 | Write-Host
            
            if ($resetResponse.success -eq $true) {
                Write-Host "`n🎉 MOT DE PASSE RÉINITIALISÉ AVEC SUCCÈS !" -ForegroundColor Green
                Write-Host "Vous pouvez maintenant vous connecter avec votre nouveau mot de passe." -ForegroundColor Cyan
            }
        }
    }
    
    Write-Host "`n📊 4. Informations système..." -ForegroundColor Yellow
    
    $infoResponse = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/info" -Method GET
    Write-Host "✅ Informations système:" -ForegroundColor Green
    $infoResponse | ConvertTo-Json -Depth 3 | Write-Host
    
} catch {
    Write-Host "❌ Erreur lors du test:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Réponse du serveur:" -ForegroundColor Red
        Write-Host $responseBody -ForegroundColor Red
    }
}

Write-Host "`n🏁 Test terminé." -ForegroundColor Green
