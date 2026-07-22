# Script de publication et creation de ZIP pour AkademiaAPI
# Ce script publie l'API en mode Release et cree un fichier ZIP pour faciliter le deploiement

Write-Host "=== Publication de AkademiaAPI ===" -ForegroundColor Cyan

# Definir les chemins
$projectPath = "akademiaAPI.csproj"
$publishFolder = "publish"
$zipFileName = "AkademiaAPI_$(Get-Date -Format 'yyyy-MM-dd_HH-mm-ss').zip"

# Nettoyer le dossier de publication s'il existe
if (Test-Path $publishFolder) {
    Write-Host "Nettoyage du dossier de publication existant..." -ForegroundColor Yellow
    Remove-Item -Path $publishFolder -Recurse -Force
}

# Publier l'API
Write-Host ""
Write-Host "Publication de l'API en mode Release..." -ForegroundColor Green
dotnet publish $projectPath --configuration Release --output $publishFolder --runtime win-x64 --self-contained false

if ($LASTEXITCODE -ne 0) {
    Write-Host "Erreur lors de la publication avec le code $LASTEXITCODE" -ForegroundColor Red
    exit 1
}

Write-Host "Publication reussie!" -ForegroundColor Green

# Copier les fichiers de configuration si necessaire
Write-Host ""
Write-Host "Verification des fichiers de configuration..." -ForegroundColor Yellow

# Copier firebase-credentials.json s'il existe
if (Test-Path "firebase-credentials.json") {
    Copy-Item "firebase-credentials.json" -Destination $publishFolder -Force
    Write-Host "firebase-credentials.json copie" -ForegroundColor Green
}

# Creer le fichier ZIP
Write-Host ""
Write-Host "Creation du fichier ZIP..." -ForegroundColor Green

# Supprimer l'ancien ZIP s'il existe
if (Test-Path $zipFileName) {
    Remove-Item $zipFileName -Force
}

# Creer le ZIP
Compress-Archive -Path "$publishFolder\*" -DestinationPath $zipFileName -Force

if (Test-Path $zipFileName) {
    Write-Host "Fichier ZIP cree: $zipFileName" -ForegroundColor Green
    
    # Afficher la taille du fichier
    $zipSize = (Get-Item $zipFileName).Length / 1MB
    Write-Host "Taille: $([math]::Round($zipSize, 2)) MB" -ForegroundColor Cyan
} else {
    Write-Host "Erreur lors de la creation du ZIP" -ForegroundColor Red
    exit 1
}

# Afficher le resume
Write-Host ""
Write-Host "=== Resume ===" -ForegroundColor Cyan
Write-Host "Dossier de publication: $publishFolder" -ForegroundColor White
Write-Host "Fichier ZIP: $zipFileName" -ForegroundColor White
Write-Host ""
Write-Host "Publication terminee avec succes!" -ForegroundColor Green

# Optionnel: Afficher le contenu du dossier de publication
Write-Host ""
Write-Host "Fichiers dans le dossier de publication:" -ForegroundColor Yellow
Get-ChildItem $publishFolder | Format-Table Name, Length, LastWriteTime -AutoSize
