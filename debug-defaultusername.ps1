# Script de débogage pour DefaultUsername
Write-Host "🔍 Diagnostic de l'authentification DefaultUsername" -ForegroundColor Cyan

# Configuration de la base de données
$connectionString = "Server=localhost;Database=akademia_db;Uid=root;Pwd=root;"
$mysqlPath = "C:\Program Files\MySQL\MySQL Server 8.0\bin\mysql.exe"

Write-Host "`n1. Vérification de la structure de la table..." -ForegroundColor Yellow
$query1 = @"
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    IS_NULLABLE,
    COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_SCHEMA = DATABASE() 
AND TABLE_NAME = 'Utilisateurs' 
AND COLUMN_NAME = 'DefaultUsername';
"@

try {
    $result1 = & $mysqlPath -u root -proot -D akademia_db -e "$query1"
    Write-Host "Structure de la colonne DefaultUsername:" -ForegroundColor Green
    Write-Host $result1
} catch {
    Write-Host "❌ Erreur lors de la vérification de la structure: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n2. Recherche de l'utilisateur test..." -ForegroundColor Yellow
$query2 = @"
SELECT 
    IdUtilisateur,
    Email,
    DefaultUsername,
    Statut,
    IdRole,
    DateCreation
FROM Utilisateurs 
WHERE DefaultUsername = 'jk2025' 
   OR Email LIKE '%jk2025%'
   OR Email LIKE '%admin%';
"@

try {
    $result2 = & $mysqlPath -u root -proot -D akademia_db -e "$query2"
    Write-Host "Utilisateurs trouvés:" -ForegroundColor Green
    Write-Host $result2
} catch {
    Write-Host "❌ Erreur lors de la recherche de l'utilisateur: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n3. Liste des utilisateurs récents..." -ForegroundColor Yellow
$query3 = @"
SELECT 
    IdUtilisateur,
    Email,
    DefaultUsername,
    Statut,
    IdRole
FROM Utilisateurs 
ORDER BY DateCreation DESC
LIMIT 10;
"@

try {
    $result3 = & $mysqlPath -u root -proot -D akademia_db -e "$query3"
    Write-Host "Utilisateurs récents:" -ForegroundColor Green
    Write-Host $result3
} catch {
    Write-Host "❌ Erreur lors de la liste des utilisateurs: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n4. Vérification des index..." -ForegroundColor Yellow
$query4 = @"
SHOW INDEX FROM Utilisateurs WHERE Key_name LIKE '%DefaultUsername%';
"@

try {
    $result4 = & $mysqlPath -u root -proot -D akademia_db -e "$query4"
    Write-Host "Index sur DefaultUsername:" -ForegroundColor Green
    Write-Host $result4
} catch {
    Write-Host "❌ Erreur lors de la vérification des index: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host "`n✅ Diagnostic terminé!" -ForegroundColor Cyan
