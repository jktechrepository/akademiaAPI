# Script PowerShell pour corriger la vue VuePointagePresenceParSite
# Ce script recrée la vue avec les conversions de type correctes

Write-Host "Démarrage de la correction de la vue VuePointagePresenceParSite..." -ForegroundColor Green

try {
    # Charger l'assembly et la configuration
    Add-Type -Path "bin\Debug\net8.0\akademiaAPI.dll"
    
    # Créer une instance du DbContext
    $optionsBuilder = New-Object Microsoft.EntityFrameworkCore.DbContextOptionsBuilder[akademiaAPI.Data.akademiaDbContext]
    $optionsBuilder.UseSqlServer("Server=localhost;Database=akademiaDB;Trusted_Connection=true;TrustServerCertificate=true;")
    
    $context = New-Object akademiaAPI.Data.akademiaDbContext($optionsBuilder.Options)
    
    Write-Host "Connexion à la base de données établie." -ForegroundColor Yellow
    
    # Recréer la vue avec les corrections
    Write-Host "Recréation de la vue VuePointagePresenceParSite..." -ForegroundColor Yellow
    $context.CreateViewVuePointagePresenceParSite()
    
    Write-Host "Vue VuePointagePresenceParSite recréée avec succès!" -ForegroundColor Green
    
    # Tester la vue
    Write-Host "Test de la vue..." -ForegroundColor Yellow
    $count = $context.VuePointagePresenceParSite.Count()
    Write-Host "Nombre d'enregistrements dans la vue: $count" -ForegroundColor Green
    
    $context.Dispose()
    Write-Host "Correction terminée avec succès!" -ForegroundColor Green
}
catch {
    Write-Host "Erreur lors de la correction: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Stack trace: $($_.Exception.StackTrace)" -ForegroundColor Red
    exit 1
}
