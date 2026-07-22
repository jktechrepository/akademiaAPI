# Test d'authentification avec email
Write-Host "Test d'authentification avec EMAIL..." -ForegroundColor Yellow

$body = @{
    emailOuTelephone = "superadmin@akademia.cd"
    motDePasse = "Admin"
    fcmToken = "test"
    deviceType = "Web"
} | ConvertTo-Json

Write-Host "Body: $body" -ForegroundColor Cyan

try {
    $result = Invoke-RestMethod -Uri "https://localhost:7104/api/Utilisateur/authentifier" -Method POST -Body $body -ContentType "application/json"
    Write-Host "✅ SUCCESS: Authentification réussie avec EMAIL!" -ForegroundColor Green
    Write-Host "AccessToken: $($result.accessToken.Substring(0,50))..." -ForegroundColor Green
} catch {
    Write-Host "❌ ERROR: $($_.Exception.Message)" -ForegroundColor Red
    if ($_.Exception.Response) {
        $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $responseBody = $reader.ReadToEnd()
        Write-Host "Response Body: $responseBody" -ForegroundColor Red
    }
}
