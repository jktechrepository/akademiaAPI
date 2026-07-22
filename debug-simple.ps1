# Script de débogage simple pour DefaultUsername
Write-Host "🔍 Diagnostic de l'authentification DefaultUsername" -ForegroundColor Cyan

# Vérifier si la colonne DefaultUsername existe
Write-Host "`n1. Vérification de la colonne DefaultUsername..." -ForegroundColor Yellow
$query1 = "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'Utilisateurs' AND COLUMN_NAME = 'DefaultUsername';"

try {
    $result1 = & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -proot -D akademia_db -e $query1
    if ($result1 -match "DefaultUsername") {
        Write-Host "✅ La colonne DefaultUsername existe" -ForegroundColor Green
    } else {
        Write-Host "❌ La colonne DefaultUsername n'existe pas" -ForegroundColor Red
    }
} catch {
    Write-Host "❌ Erreur: $($_.Exception.Message)" -ForegroundColor Red
}

# Rechercher l'utilisateur test
Write-Host "`n2. Recherche de l'utilisateur jk2025..." -ForegroundColor Yellow
$query2 = "SELECT IdUtilisateur, Email, DefaultUsername, Statut FROM Utilisateurs WHERE DefaultUsername = 'jk2025';"

try {
    $result2 = & "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe" -u root -proot -D akademia_db -e $query2
    Write-Host "Résultat de la recherche:" -ForegroundColor Green
    Write-Host $result2
} catch {
    Write-Host "❌ Erreur: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n✅ Diagnostic terminé!" -ForegroundColor Cyan
