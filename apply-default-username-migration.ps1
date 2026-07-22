# Script PowerShell pour appliquer la migration DefaultUsername

Write-Host "🔄 Application de la migration DefaultUsername..." -ForegroundColor Cyan

# Lire la chaîne de connexion depuis appsettings.json
$appsettings = Get-Content "appsettings.json" | ConvertFrom-Json
$connectionString = $appsettings.ConnectionStrings.DefaultConnection

# Extraire les informations de connexion
if ($connectionString -match "Server=([^;]+);.*Database=([^;]+);.*Uid=([^;]+);.*Pwd=([^;]+)") {
    $server = $matches[1]
    $database = $matches[2]
    $user = $matches[3]
    $password = $matches[4]
    
    Write-Host "📊 Base de données: $database" -ForegroundColor Yellow
    
    # Exécuter le script SQL
    $sqlScript = Get-Content "Scripts\AjouterDefaultUsername.sql" -Raw
    
    # Utiliser mysql.exe si disponible, sinon afficher les instructions
    $mysqlPath = "mysql"
    
    try {
        $env:MYSQL_PWD = $password
        $sqlScript | & $mysqlPath -h $server -u $user $database
        Remove-Item Env:\MYSQL_PWD
        
        Write-Host "✅ Migration appliquée avec succès!" -ForegroundColor Green
    }
    catch {
        Write-Host "⚠️ Impossible d'exécuter mysql.exe automatiquement" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Veuillez exécuter manuellement le script SQL:" -ForegroundColor Cyan
        Write-Host "Scripts\AjouterDefaultUsername.sql" -ForegroundColor White
        Write-Host ""
        Write-Host "Commande MySQL:" -ForegroundColor Cyan
        Write-Host "mysql -h $server -u $user -p$password $database < Scripts\AjouterDefaultUsername.sql" -ForegroundColor White
    }
}
else {
    Write-Host "❌ Impossible de lire la chaîne de connexion" -ForegroundColor Red
}

