# Test simple final
Write-Host "Test de l'endpoint de reinitialisation" -ForegroundColor Green

$email = "jonathankalambayi25@gmail.com"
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
        Write-Host "PROBLEME: dateExpiration est null" -ForegroundColor Red
        Write-Host "Verifiez les logs de l'application" -ForegroundColor Yellow
    } else {
        Write-Host "Code genere avec succes" -ForegroundColor Green
    }
} catch {
    Write-Host "Erreur: $($_.Exception.Message)" -ForegroundColor Red
}
