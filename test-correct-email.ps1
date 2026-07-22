# Test avec le bon email
Write-Host "Test avec le BON email: jonathankalambayi28@gmail.com" -ForegroundColor Green

$email = "jonathankalambayi28@gmail.com"
$body = @{ email = $email } | ConvertTo-Json

[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

try {
    $response = Invoke-RestMethod -Uri "https://localhost:7104/api/PasswordReset/demander" `
                                  -Method POST `
                                  -ContentType "application/json" `
                                  -Body $body
    
    Write-Host "Reponse:" -ForegroundColor Green
    $response | ConvertTo-Json
    
    if ($response.dateExpiration -eq $null) {
        Write-Host "PROBLEME: dateExpiration est encore null" -ForegroundColor Red
        Write-Host "Verifiez les logs de l'application" -ForegroundColor Yellow
    } else {
        Write-Host "SUCCES: Code genere avec succes!" -ForegroundColor Green
        Write-Host "Date d'expiration: $($response.dateExpiration)" -ForegroundColor Cyan
        Write-Host "Verifiez votre boite email pour le code de recuperation!" -ForegroundColor Yellow
    }
} catch {
    Write-Host "Erreur: $($_.Exception.Message)" -ForegroundColor Red
}
