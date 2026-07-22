# Script pour générer automatiquement les méthodes ToggleStatut
# pour tous les contrôleurs avec le champ "statut"

Write-Host "🔧 Génération des méthodes ToggleStatut..." -ForegroundColor Cyan

# Liste des modèles avec le champ statut et leurs contrôleurs correspondants
$models = @(
    @{ Model = "Utilisateur"; Controller = "UtilisateurController"; Service = "UtilisateurService"; Repository = "IUtilisateurRepository" },
    @{ Model = "Universite"; Controller = "UniversiteController"; Service = "UniversiteService"; Repository = "IUniversiteRepository" },
    @{ Model = "Etudiant"; Controller = "EtudiantController"; Service = "EtudiantService"; Repository = "IEtudiantRepository" },
    @{ Model = "Frais"; Controller = "FraisController"; Service = "FraisService"; Repository = "IFraisRepository" },
    @{ Model = "Presence"; Controller = "PresenceController"; Service = "PresenceService"; Repository = "IPresenceRepository" },
    @{ Model = "Paiement"; Controller = "PaiementController"; Service = "PaiementService"; Repository = "IPaiementRepository" },
    @{ Model = "Site"; Controller = "SiteController"; Service = "SiteService"; Repository = "ISiteRepository" },
    @{ Model = "Departement"; Controller = "DepartementController"; Service = "DepartementService"; Repository = "IDepartementRepository" },
    @{ Model = "Evaluation"; Controller = "EvaluationController"; Service = "EvaluationService"; Repository = "IEvaluationRepository" },
    @{ Model = "Enseignant"; Controller = "EnseignantController"; Service = "EnseignantService"; Repository = "IEnseignantRepository" },
    @{ Model = "Faculte"; Controller = "FaculteController"; Service = "FaculteService"; Repository = "IFaculteRepository" },
    @{ Model = "GroupeMessage"; Controller = "GroupeMessageController"; Service = "GroupeMessageService"; Repository = "IGroupeMessageRepository" },
    @{ Model = "Horaire"; Controller = ""; Service = ""; Repository = "" }, # Pas de contrôleur dédié
    @{ Model = "Inscription"; Controller = "InscriptionController"; Service = "InscriptionService"; Repository = "IInscriptionRepository" },
    @{ Model = "Message"; Controller = "MessageController"; Service = "MessageService"; Repository = "IMessageRepository" },
    @{ Model = "Note"; Controller = "NoteController"; Service = "NoteService"; Repository = "INoteRepository" },
    @{ Model = "Notification"; Controller = "NotificationController"; Service = "NotificationService"; Repository = "INotificationRepository" },
    @{ Model = "Option"; Controller = "OptionController"; Service = "OptionService"; Repository = "IOptionRepository" },
    @{ Model = "Promotion"; Controller = "PromotionController"; Service = "PromotionService"; Repository = "IPromotionRepository" },
    @{ Model = "RessourcePedagogique"; Controller = "RessourcePedagogiqueController"; Service = "RessourcePedagogiqueService"; Repository = "IRessourcePedagogiqueRepository" },
    @{ Model = "Role"; Controller = "RoleController"; Service = "RoleService"; Repository = "IRoleRepository" },
    @{ Model = "Seance"; Controller = "SeanceController"; Service = "SeanceService"; Repository = "ISeanceRepository" },
    @{ Model = "Document"; Controller = "DocumentController"; Service = "DocumentService"; Repository = "IDocumentRepository" },
    @{ Model = "CoursPromotion"; Controller = "CoursPromotionController"; Service = "CoursPromotionService"; Repository = "ICoursPromotionRepository" },
    @{ Model = "Cours"; Controller = "CoursController"; Service = "CoursService"; Repository = "ICoursRepository" },
    @{ Model = "AnneeAccademique"; Controller = "AnneeAccademiqueController"; Service = "AnneeAccademiqueService"; Repository = "IAnneeAccademiqueRepository" },
    @{ Model = "AffectationCours"; Controller = "AffectationCoursController"; Service = "AffectationCoursService"; Repository = "IAffectationCoursRepository" }
)

Write-Host "`n📋 Modèles identifiés avec le champ 'statut': $($models.Count)" -ForegroundColor Yellow

# Générer le code pour chaque modèle
foreach ($model in $models) {
    if ($model.Controller -ne "") {
        Write-Host "`n🔧 Traitement de $($model.Model)..." -ForegroundColor Green
        
        # Générer le code pour le service
        $serviceCode = @"
        public async Task<bool> ToggleStatutAsync(int id)
        {
            var $($model.Model.ToLower()) = await _context.$($model.Model)s.FindAsync(id);
            if ($($model.Model.ToLower()) == null)
                return false;

            $($model.Model.ToLower()).Statut = !$($model.Model.ToLower()).Statut;
            await _context.SaveChangesAsync();
            return true;
        }
"@

        # Générer le code pour l'interface
        $interfaceCode = @"
        Task<bool> ToggleStatutAsync(int id);
"@

        # Générer le code pour le contrôleur
        $controllerCode = @"

        // PUT: api/$($model.Model)/toggle-statut/{id}
        [HttpPut("toggle-statut/{id}")]
        public async Task<ActionResult<object>> ToggleStatut(int id)
        {
            try
            {
                var success = await _$($model.Repository.ToLower().Replace("i", "_").Replace("repository", "Repository")).ToggleStatutAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "$($model.Model) non trouvé(e)" });
                }

                // Récupérer l'entité mise à jour
                var entiteAvecRelations = await _$($model.Repository.ToLower().Replace("i", "_").Replace("repository", "Repository")).GetByIdAsync(id);
                
                return Ok(new { 
                    message = "Statut modifié avec succès", 
                    $($model.Model.ToLower()) = entiteAvecRelations,
                    nouveauStatut = entiteAvecRelations?.Statut 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors du changement de statut", error = ex.Message });
            }
        }
"@

        Write-Host "✅ Code généré pour $($model.Model)" -ForegroundColor Green
        Write-Host "   - Service: $($model.Service)" -ForegroundColor Cyan
        Write-Host "   - Interface: $($model.Repository)" -ForegroundColor Cyan
        Write-Host "   - Contrôleur: $($model.Controller)" -ForegroundColor Cyan
    }
}

Write-Host "`n🎯 Script terminé ! Utilisez le code généré pour implémenter les méthodes." -ForegroundColor Yellow
Write-Host "`n📝 Prochaines étapes:" -ForegroundColor Cyan
Write-Host "1. Ajouter la méthode ToggleStatutAsync dans chaque service" -ForegroundColor White
Write-Host "2. Ajouter la méthode dans l'interface correspondante" -ForegroundColor White
Write-Host "3. Ajouter l'endpoint dans le contrôleur" -ForegroundColor White
Write-Host "4. Tester avec Swagger" -ForegroundColor White
