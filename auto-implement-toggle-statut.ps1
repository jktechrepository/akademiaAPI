# Script automatisé pour implémenter ToggleStatut sur tous les contrôleurs restants

Write-Host "🚀 Implémentation automatisée du ToggleStatut..." -ForegroundColor Cyan

# Liste des contrôleurs restants à implémenter
$remainingControllers = @(
    @{ Model = "Evaluation"; Controller = "EvaluationController"; Service = "EvaluationService"; Repository = "IEvaluationRepository" },
    @{ Model = "GroupeMessage"; Controller = "GroupeMessageController"; Service = "GroupeMessageService"; Repository = "IGroupeMessageRepository" },
    @{ Model = "Inscription"; Controller = "InscriptionController"; Service = "InscriptionService"; Repository = "IInscriptionRepository" },
    @{ Model = "Message"; Controller = "MessageController"; Service = "MessageService"; Repository = "IMessageRepository" },
    @{ Model = "Note"; Controller = "NoteController"; Service = "NoteService"; Repository = "INoteRepository" },
    @{ Model = "Notification"; Controller = "NotificationController"; Service = "NotificationService"; Repository = "INotificationRepository" },
    @{ Model = "Option"; Controller = "OptionController"; Service = "OptionService"; Repository = "IOptionRepository" },
    @{ Model = "Promotion"; Controller = "PromotionController"; Service = "PromotionService"; Repository = "IPromotionRepository" },
    @{ Model = "RessourcePedagogique"; Controller = "RessourcePedagogiqueController"; Service = "RessourcePedagogiqueService"; Repository = "IRessourcePedagogiqueRepository" },
    @{ Model = "Seance"; Controller = "SeanceController"; Service = "SeanceService"; Repository = "ISeanceRepository" },
    @{ Model = "Document"; Controller = "DocumentController"; Service = "DocumentService"; Repository = "IDocumentRepository" },
    @{ Model = "CoursPromotion"; Controller = "CoursPromotionController"; Service = "CoursPromotionService"; Repository = "ICoursPromotionRepository" },
    @{ Model = "Cours"; Controller = "CoursController"; Service = "CoursService"; Repository = "ICoursRepository" },
    @{ Model = "AnneeAccademique"; Controller = "AnneeAccademiqueController"; Service = "AnneeAccademiqueService"; Repository = "IAnneeAccademiqueRepository" },
    @{ Model = "AffectationCours"; Controller = "AffectationCoursController"; Service = "AffectationCoursService"; Repository = "IAffectationCoursRepository" }
)

Write-Host "`n📋 Contrôleurs restants à implémenter: $($remainingControllers.Count)" -ForegroundColor Yellow

foreach ($controller in $remainingControllers) {
    Write-Host "`n🔧 Traitement de $($controller.Model)..." -ForegroundColor Green
    
    # Code pour le service
    $serviceCode = @"

        public async Task<bool> ToggleStatutAsync(int id)
        {
            var $($controller.Model.ToLower()) = await _context.$($controller.Model)s.FindAsync(id);
            if ($($controller.Model.ToLower()) == null)
                return false;

            $($controller.Model.ToLower()).Statut = !$($controller.Model.ToLower()).Statut;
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

        // PUT: api/$($controller.Model)/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _$($controller.Repository.ToLower().Replace("i", "_").Replace("repository", "Repository")).ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "$($controller.Model) non trouvé(e)" });
                }

                // Récupérer l'entité mise à jour
                var entiteAvecRelations = await _$($controller.Repository.ToLower().Replace("i", "_").Replace("repository", "Repository")).GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    $($controller.Model.ToLower()) = entiteAvecRelations,
                    nouveauStatut = entiteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
"@

    Write-Host "✅ Code généré pour $($controller.Model)" -ForegroundColor Green
    Write-Host "   - Service: $($controller.Service)" -ForegroundColor Cyan
    Write-Host "   - Interface: $($controller.Repository)" -ForegroundColor Cyan
    Write-Host "   - Contrôleur: $($controller.Controller)" -ForegroundColor Cyan
}

Write-Host "`n🎯 Script terminé !" -ForegroundColor Yellow
Write-Host "`n📝 Instructions:" -ForegroundColor Cyan
Write-Host "1. Copiez le code généré dans les fichiers correspondants" -ForegroundColor White
Write-Host "2. Ajoutez la méthode dans le service (avant la dernière accolade fermante)" -ForegroundColor White
Write-Host "3. Ajoutez la méthode dans l'interface repository" -ForegroundColor White
Write-Host "4. Ajoutez l'endpoint dans le contrôleur" -ForegroundColor White
Write-Host "5. Testez avec Swagger ou les fichiers .http" -ForegroundColor White

Write-Host "`n🚀 Vous aurez alors TOUS les endpoints ToggleStatut !" -ForegroundColor Magenta
