# Test d'authentification JWT
Write-Host "Test d'authentification JWT..." -ForegroundColor Green

$uri = "https://localhost:7104/api/Utilisateur/authentifier"
$body = @{
    Email = "admin@akademia.cd"
    MotDePasse = "123456"
} | ConvertTo-Json

Write-Host "Envoi de la requête d'authentification..." -ForegroundColor Yellow

try {
    # Utiliser Invoke-WebRequest au lieu de Invoke-RestMethod pour éviter les problèmes de certificat
    $response = Invoke-WebRequest -Uri $uri -Method POST -ContentType "application/json" -Body $body -UseBasicParsing
    
    Write-Host "Succès! Status Code: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Réponse:" -ForegroundColor Cyan
    Write-Host $response.Content
    
} catch {
    Write-Host "Erreur lors de l'authentification:" -ForegroundColor Red
    Write-Host $_.Exception.Message -ForegroundColor Red
    
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Détails de l'erreur:" -ForegroundColor Red
        Write-Host $responseBody -ForegroundColor Red
    }
}
