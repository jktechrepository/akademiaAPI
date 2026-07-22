# Test simple du systeme de reinitialisation
$baseUrl = "https://localhost:7104"
$email = Read-Host "Email a tester"

# Ignorer SSL pour test local
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "Test de demande de reinitialisation pour: $email"

$body = @{
    email = $email
} | ConvertTo-Json

try {
    $response = Invoke-RestMethod -Uri "$baseUrl/api/PasswordReset/demander" `
                                  -Method POST `
                                  -ContentType "application/json" `
                                  -Body $body
    
    Write-Host "Reponse:"
    $response | ConvertTo-Json
} catch {
    Write-Host "Erreur: $($_.Exception.Message)"
}