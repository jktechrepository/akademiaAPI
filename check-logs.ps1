# Script pour vérifier les logs et diagnostiquer le problème
Write-Host "=== DIAGNOSTIC COMPLET ===" -ForegroundColor Yellow

# 1. Vérifier si l'application est en cours d'exécution
Write-Host "`n1. Vérification des processus dotnet..." -ForegroundColor Green
$processes = Get-Process -Name "dotnet" -ErrorAction SilentlyContinue
if ($processes) {
    Write-Host "✅ Application dotnet en cours d'exécution (PID: $($processes.Id))" -ForegroundColor Green
} else {
    Write-Host "❌ Aucune application dotnet en cours d'exécution" -ForegroundColor Red
    Write-Host "Lancez l'application avec: dotnet run" -ForegroundColor Yellow
    exit
}

# 2. Tester la connectivité
Write-Host "`n2. Test de connectivité..." -ForegroundColor Green
try {
    $response = Invoke-WebRequest -Uri "https://localhost:7104/api/PasswordReset/info" -UseBasicParsing -SkipCertificateCheck
    Write-Host "✅ Application accessible (Status: $($response.StatusCode))" -ForegroundColor Green
} catch {
    Write-Host "❌ Application non accessible: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Vérifiez que l'application est bien lancée et écoute sur le port 7104" -ForegroundColor Yellow
}

# 3. Test de l'endpoint de réinitialisation
Write-Host "`n3. Test de l'endpoint de réinitialisation..." -ForegroundColor Green
$email = "jonathankalambayi25@gmail.com"
$body = @{ email = $email } | ConvertTo-Json

try {
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
    $response = Invoke-RestMethod -Uri "https://localhost:7104/api/PasswordReset/demander" `
                                  -Method POST `
                                  -ContentType "application/json" `
                                  -Body $body
    
    Write-Host "✅ Réponse reçue:" -ForegroundColor Green
    $response | ConvertTo-Json | Write-Host
    
    if ($response.dateExpiration -eq $null) {
        Write-Host "`n❌ PROBLEME IDENTIFIÉ:" -ForegroundColor Red
        Write-Host "- L'endpoint fonctionne mais dateExpiration est null" -ForegroundColor Red
        Write-Host "- Cela signifie qu'aucun code n'a été généré" -ForegroundColor Red
        Write-Host "- L'utilisateur n'a probablement pas été trouvé dans la base de données" -ForegroundColor Red
        Write-Host "`n🔍 VÉRIFIEZ LES LOGS DE L'APPLICATION pour voir les messages de diagnostic ajoutés" -ForegroundColor Yellow
    } else {
        Write-Host "`n✅ Code généré avec succès!" -ForegroundColor Green
    }
} catch {
    Write-Host "❌ Erreur lors du test: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n=== FIN DIAGNOSTIC ===" -ForegroundColor Yellow
Write-Host "`n💡 CONSEILS:" -ForegroundColor Cyan
Write-Host "1. Vérifiez les logs de l'application dans la console où vous avez lancé 'dotnet run'" -ForegroundColor White
Write-Host "2. Recherchez les messages avec 🔍, ✅, ou ❌ pour diagnostiquer le problème" -ForegroundColor White
Write-Host "3. Si l'utilisateur n'est pas trouvé, vérifiez le champ 'Statut' dans la base de données" -ForegroundColor White
