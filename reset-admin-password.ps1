# Script pour réinitialiser le mot de passe de l'utilisateur Admin
$body = @{
    IdUtilisateur = 8  # ID de l'utilisateur Admin
    AncienMotDePasse = "Admin123"  # Ancien mot de passe possible
    NouveauMotDePasse = "Admin"    # Nouveau mot de passe
} | ConvertTo-Json

Write-Host "Tentative de changement de mot de passe avec Admin123..."
try {
    $response = Invoke-RestMethod -Uri "http://localhost:5004/api/Utilisateur/changer_mot_de_passe" -Method POST -Body $body -ContentType "application/json"
    Write-Host "Succès: $($response.message)"
} catch {
    Write-Host "Erreur avec Admin123: $($_.Exception.Message)"
}

# Si Admin123 ne fonctionne pas, essayons avec Admin
$body2 = @{
    IdUtilisateur = 8
    AncienMotDePasse = "Admin"
    NouveauMotDePasse = "Admin"
} | ConvertTo-Json

Write-Host "Tentative de changement de mot de passe avec Admin..."
try {
    $response2 = Invoke-RestMethod -Uri "http://localhost:5004/api/Utilisateur/changer_mot_de_passe" -Method POST -Body $body2 -ContentType "application/json"
    Write-Host "Succès: $($response2.message)"
} catch {
    Write-Host "Erreur avec Admin: $($_.Exception.Message)"
}
