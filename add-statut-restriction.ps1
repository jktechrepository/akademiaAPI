# Script PowerShell pour ajouter la restriction .Where(a => a.Statut == true) dans tous les services
# Ce script ajoute la clause de restriction dans toutes les méthodes Get* qui retournent des entités

$servicesPath = "Services"
$services = @(
    "EtudiantService.cs",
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
    $filePath = Join-Path $servicesPath $service
    
    if (Test-Path $filePath) {
        Write-Host "Traitement de $service..." -ForegroundColor Green
        
        # Lire le contenu du fichier
        $content = Get-Content $filePath -Raw
        
        # Pattern pour trouver les méthodes Get* qui retournent des entités
        # et qui n'ont pas déjà la restriction .Where(a => a.Statut == true)
        
        # Pattern 1: GetAllAsync methods
        $pattern1 = '(\s+public async Task<IEnumerable<[^>]+>> GetAllAsync\(\)\s*\{\s*return await _context\.(\w+)\.\s*([^}]+?)(\s+\.ToListAsync\(\);)'
        $replacement1 = '$1return await _context.$2.$3.Where($2 => $2.Statut == true)$4'
        
        # Pattern 2: GetByIdAsync methods  
        $pattern2 = '(\s+public async Task<[^>]+> GetByIdAsync\(int id\)\s*\{\s*return await _context\.(\w+)\.\s*([^}]+?)(\s+\.FirstOrDefaultAsync\([^)]+\);)'
        $replacement2 = '$1return await _context.$2.$3.Where($2 => $2.Statut == true)$4'
        
        # Pattern 3: GetBy* methods qui retournent une entité unique
        $pattern3 = '(\s+public async Task<[^>]+> GetBy[^(]+\([^)]*\)\s*\{\s*return await _context\.(\w+)\.\s*([^}]+?)(\s+\.FirstOrDefaultAsync\([^)]+\);)'
        $replacement3 = '$1return await _context.$2.$3.Where($2 => $2.Statut == true)$4'
        
        # Pattern 4: GetBy* methods qui retournent IEnumerable
        $pattern4 = '(\s+public async Task<IEnumerable<[^>]+>> GetBy[^(]+\([^)]*\)\s*\{\s*return await _context\.(\w+)\.\s*([^}]+?)(\s+\.ToListAsync\(\);)'
        $replacement4 = '$1return await _context.$2.$3.Where($2 => $2.Statut == true)$4'
        
        # Appliquer les transformations seulement si la restriction n'existe pas déjà
        $originalContent = $content
        
        # Vérifier si le fichier contient déjà des restrictions .Where(...Statut == true)
        if ($content -notmatch '\.Where\([^)]*Statut == true\)') {
            # Appliquer les patterns de remplacement
            $content = $content -replace $pattern1, $replacement1
            $content = $content -replace $pattern2, $replacement2  
            $content = $content -replace $pattern3, $replacement3
            $content = $content -replace $pattern4, $replacement4
            
            # Sauvegarder le fichier modifié si des changements ont été apportés
            if ($content -ne $originalContent) {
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
Write-Host "Vérifiez les fichiers modifiés et compilez l'application pour tester." -ForegroundColor Yellow
