# Script rapide pour implémenter les contrôleurs restants

Write-Host "🚀 Implémentation rapide des contrôleurs restants..." -ForegroundColor Cyan

$remainingControllers = @(
    "Option", "Promotion", "RessourcePedagogique", "Seance", "Document", 
    "CoursPromotion", "Cours", "AnneeAccademique", "AffectationCours"
)

Write-Host "`n📋 Contrôleurs restants: $($remainingControllers.Count)" -ForegroundColor Yellow

foreach ($controller in $remainingControllers) {
    Write-Host "`n🔧 Code pour $controller..." -ForegroundColor Green
    
    # Code pour le service
    $serviceCode = @"

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var $($controller.ToLower()) = await _context.$($controller)s.FindAsync(id);
            if ($($controller.ToLower()) == null)
                return false;

            $($controller.ToLower()).Statut = !$($controller.ToLower()).Statut;
            await _context.SaveChangesAsync();
            return true;
        }
"@

    # Code pour l'interface
    $interfaceCode = @"

        Task<bool> ToggleStatutAsync(int id);
"@

    # Code pour le contrôleur
    $controllerCode = @"

        // PUT: api/$controller/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _$($controller.ToLower())Repository.ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "$controller non trouvé(e)" });
                }

                // Récupérer l'entité mise à jour
                var entiteAvecRelations = await _$($controller.ToLower())Repository.GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    $($controller.ToLower()) = entiteAvecRelations,
                    nouveauStatut = entiteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
"@

    Write-Host "✅ Code généré pour $controller" -ForegroundColor Green
    Write-Host "   - Service: $($controller)Service.cs" -ForegroundColor Cyan
    Write-Host "   - Interface: I$($controller)Repository.cs" -ForegroundColor Cyan
    Write-Host "   - Contrôleur: $($controller)Controller.cs" -ForegroundColor Cyan
}

Write-Host "`n🎯 Script terminé !" -ForegroundColor Yellow
Write-Host "`n📝 Instructions:" -ForegroundColor Cyan
Write-Host "1. Copiez le code généré dans les fichiers correspondants" -ForegroundColor White
Write-Host "2. Testez avec Swagger" -ForegroundColor White
Write-Host "3. Vous aurez alors TOUS les 27 endpoints ToggleStatut !" -ForegroundColor White
