# Script PowerShell simple pour ajouter la restriction .Where(a => a.Statut == true)
# dans les méthodes Get* des services restants

$services = @(
    "FraisService.cs",
    "EnseignantService.cs", 
    "UniversiteService.cs",
    "PresenceService.cs",
    "PaiementService.cs",
    "DepartementService.cs",
    "FaculteService.cs",
    "EvaluationService.cs",
    "GroupeMessageService.cs",
    "InscriptionService.cs",
    "MessageService.cs",
    "NoteService.cs",
    "NotificationService.cs",
    "OptionService.cs",
    "PromotionService.cs",
    "RessourcePedagogiqueService.cs",
    "SeanceService.cs",
    "DocumentService.cs",
    "CoursPromotionService.cs",
    "CoursService.cs",
    "AffectationCoursService.cs"
)

foreach ($service in $services) {
    $filePath = "Services\$service"
    
    if (Test-Path $filePath) {
        Write-Host "Traitement de $service..." -ForegroundColor Green
        
        $content = Get-Content $filePath -Raw
        
        # Vérifier si le fichier contient déjà des restrictions Statut
        if ($content -notmatch '\.Where\([^)]*Statut == true\)') {
            
            # Pattern pour les méthodes GetAllAsync
            $pattern1 = '(\s+public async Task<IEnumerable<[^>]+>> GetAllAsync\(\)\s*\{\s*return await _context\.(\w+)\.\s*)([^}]+?)(\s+\.ToListAsync\(\);)'
            $content = $content -replace $pattern1, '$1$3.Where($2 => $2.Statut == true)$4'
            
            # Pattern pour les méthodes GetByIdAsync
            $pattern2 = '(\s+public async Task<[^>]+> GetByIdAsync\(int id\)\s*\{\s*return await _context\.(\w+)\.\s*)([^}]+?)(\s+\.FirstOrDefaultAsync\([^)]+\);)'
            $content = $content -replace $pattern2, '$1$3.Where($2 => $2.Statut == true)$4'
            
            # Pattern pour les autres méthodes Get* qui retournent IEnumerable
            $pattern3 = '(\s+public async Task<IEnumerable<[^>]+>> GetBy[^(]+\([^)]*\)\s*\{\s*return await _context\.(\w+)\.\s*)([^}]+?)(\s+\.ToListAsync\(\);)'
            $content = $content -replace $pattern3, '$1$3.Where($2 => $2.Statut == true)$4'
            
            # Pattern pour les autres méthodes Get* qui retournent une entité unique
            $pattern4 = '(\s+public async Task<[^>]+> GetBy[^(]+\([^)]*\)\s*\{\s*return await _context\.(\w+)\.\s*)([^}]+?)(\s+\.FirstOrDefaultAsync\([^)]+\);)'
            $content = $content -replace $pattern4, '$1$3.Where($2 => $2.Statut == true)$4'
            
            # Sauvegarder si des changements ont été apportés
            if ($content -ne (Get-Content $filePath -Raw)) {
                Set-Content $filePath $content -Encoding UTF8
                Write-Host "  ✓ Restriction ajoutée dans $service" -ForegroundColor Yellow
            } else {
                Write-Host "  - Aucune méthode Get* trouvée dans $service" -ForegroundColor Gray
            }
        } else {
            Write-Host "  - Restriction déjà présente dans $service" -ForegroundColor Cyan
        }
    } else {
        Write-Host "  ✗ Fichier $service non trouvé" -ForegroundColor Red
    }
}

Write-Host "`nScript terminé !" -ForegroundColor Green
