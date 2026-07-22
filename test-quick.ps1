# Test rapide avec logs
$baseUrl = "https://localhost:7104"
$email = "jonathankalambayi25@gmail.com"

[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "Test de reinitialisation pour: $email"

$body = @{ email = $email } | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/demander" `
                                  -Method POST `
                                  -ContentType "application/json" `
                                  -Body $body
    
    Write-Host "Reponse reçue:"
    $response | ConvertTo-Json
    
    if ($response.dateExpiration -eq $null) {
        Write-Host "`n❌ PROBLEME: dateExpiration est null!" -ForegroundColor Red
        Write-Host "Vérifiez les logs de l'application pour voir pourquoi l'utilisateur n'a pas été trouvé." -ForegroundColor Yellow
    } else {
        Write-Host "`n✅ Code généré avec succès!" -ForegroundColor Green
    }
} catch {
    Write-Host "Erreur: $($_.Exception.Message)" -ForegroundColor Red
}
