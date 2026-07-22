using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Text.RegularExpressions;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour l'import en masse d'inscriptions depuis un fichier Excel
    /// </summary>
    public class ExcelInscriptionService
    {
        private readonly akademiaDbContext _context;
        private readonly IInscriptionRepository _inscriptionRepository;
        private readonly ILogger<ExcelInscriptionService> _logger;
        private const int TAILLE_MAX_FICHIER = 10 * 1024 * 1024; // 10 MB
        private const int TAILLE_LOT = 50; // Traitement par lots de 50 inscriptions

        // Colonnes obligatoires dans le fichier Excel
        private readonly string[] _colonnesObligatoires = new[]
        {
            "DateInscription",
            "NomEtudiant",
            "PostnomEtudiant",
            "PrenomEtudiant",
            "GenreEtudiant",
            "DateNaissanceEtudiant",
            "LieuNaissanceEtudiant",
            "NationaliteEtudiant",
            "NomCompletTuteur",
            "GenreTuteur"
        };

        public ExcelInscriptionService(
            akademiaDbContext context,
            IInscriptionRepository inscriptionRepository,
            ILogger<ExcelInscriptionService> logger)
        {
            _context = context;
            _inscriptionRepository = inscriptionRepository;
            _logger = logger;
            
            // Configuration EPPlus (nécessaire pour les versions récentes)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        /// <summary>
        /// Point d'entrée principal : Traite un fichier Excel et crée les inscriptions
        /// </summary>
        public async Task<BulkInscriptionResult> ProcessExcelFileAsync(
            Stream fileStream,
            string fileName,
            int idSite,
            int idPromotion,
            int idAnneeAccademique,
            string typeInscription = "Inscription")
        {
            var result = new BulkInscriptionResult
            {
                DateTraitement = DateTime.UtcNow
            };

            try
            {
                // Étape 1 : Validation du fichier
                var validationErreur = ValidateFile(fileStream, fileName);
                if (!string.IsNullOrEmpty(validationErreur))
                {
                    result.Success = false;
                    result.Message = validationErreur;
                    _logger.LogWarning("❌ Validation du fichier échouée : {Erreur}", validationErreur);
                    return result;
                }

                // Étape 2 : Validation des paramètres
                var paramValidation = await ValidateParametersAsync(idSite, idPromotion, idAnneeAccademique, typeInscription);
                if (!paramValidation.Success)
                {
                    result.Success = false;
                    result.Message = paramValidation.Message;
                    _logger.LogWarning("❌ Validation des paramètres échouée : {Erreur}", paramValidation.Message);
                    return result;
                }

                // Étape 3 : Lecture du fichier Excel
                var rawData = await ReadExcelFileAsync(fileStream);
                if (rawData == null || !rawData.Any())
                {
                    result.Success = false;
                    result.Message = "Le fichier Excel est vide ou ne contient pas de données valides.";
                    _logger.LogWarning("❌ Fichier Excel vide ou invalide");
                    return result;
                }

                result.TotalLignes = rawData.Count;
                _logger.LogInformation("📊 {Count} lignes lues depuis le fichier Excel", rawData.Count);

                // Étape 4 : Conversion et enrichissement
                var inscriptionsDto = ConvertToInscriptionExcelDto(rawData, idSite, idPromotion, idAnneeAccademique, typeInscription);

                // Étape 5 : Validation des données
                ValidateInscriptions(inscriptionsDto);

                // Étape 6 : Déduplication
                DeduplicateInFile(inscriptionsDto);
                result.DoublonsDetectes = inscriptionsDto.Count(i => i.Erreurs.Any(e => e.Contains("Doublon détecté")));

                // Étape 7 : Séparation des lignes valides/invalides
                var lignesValides = inscriptionsDto.Where(i => i.EstValide).ToList();
                var lignesInvalides = inscriptionsDto.Where(i => !i.EstValide).ToList();

                result.LignesAvecErreurs = lignesInvalides.Select(l => new LigneErreur
                {
                    NumeroLigne = l.NumeroLigne,
                    NomEtudiant = l.NomEtudiant,
                    PostnomEtudiant = l.PostnomEtudiant,
                    PrenomEtudiant = l.PrenomEtudiant,
                    Erreurs = l.Erreurs
                }).ToList();

                result.LignesEchouees = lignesInvalides.Count;

                // Étape 8 : Traitement par lots des lignes valides
                if (lignesValides.Any())
                {
                    var inscriptionsCrees = await ProcessBatchesAsync(lignesValides, paramValidation.NomSite);
                    result.InscriptionsCrees = inscriptionsCrees;
                    result.LignesReussies = inscriptionsCrees.Count(i => i.Success);
                }

                // Étape 9 : Génération du message de résultat
                result.Message = GenerateResultMessage(result);
                result.Success = result.LignesReussies > 0;

                _logger.LogInformation("✅ Traitement terminé : {Reussies} réussies, {Echouees} échouées sur {Total} lignes",
                    result.LignesReussies, result.LignesEchouees, result.TotalLignes);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors du traitement du fichier Excel");
                result.Success = false;
                result.Message = $"Erreur lors du traitement : {ex.Message}";
                return result;
            }
        }

        /// <summary>
        /// Étape 1 : Validation du fichier (taille, format, non vide)
        /// </summary>
        private string? ValidateFile(Stream fileStream, string fileName)
        {
            if (fileStream == null || fileStream.Length == 0)
            {
                return "Le fichier est vide ou n'a pas été fourni.";
            }

            if (fileStream.Length > TAILLE_MAX_FICHIER)
            {
                return $"Le fichier dépasse la taille maximale autorisée ({TAILLE_MAX_FICHIER / (1024 * 1024)} MB).";
            }

            var extension = Path.GetExtension(fileName)?.ToLower();
            if (extension != ".xlsx")
            {
                return "Le fichier doit être au format .xlsx (Excel 2007+).";
            }

            return null; // Fichier valide
        }

        /// <summary>
        /// Étape 2 : Validation des paramètres (Site, Promotion, Année académique)
        /// </summary>
        private async Task<(bool Success, string Message, string NomSite)> ValidateParametersAsync(
            int idSite, int idPromotion, int idAnneeAccademique, string typeInscription)
        {
            // Valider le type d'inscription
            var typesValides = new[] { "Inscription", "Réinscription", "Transfert" };
            if (!typesValides.Contains(typeInscription))
            {
                return (false, $"Type d'inscription invalide : '{typeInscription}'. Types valides : {string.Join(", ", typesValides)}", string.Empty);
            }

            // Valider le Site
            var site = await _context.Sites
                .Include(s => s.Universite)
                .FirstOrDefaultAsync(s => s.IdSite == idSite && s.Statut == true);
            
            if (site == null)
            {
                return (false, $"Le site avec l'ID {idSite} n'existe pas ou est désactivé.", string.Empty);
            }

            // Valider la Promotion
            var promotion = await _context.Promotions
                .Include(p => p.Faculte)
                .ThenInclude(f => f.Site)
                .FirstOrDefaultAsync(p => p.IdPromotion == idPromotion && p.Statut == true);
            
            if (promotion == null)
            {
                return (false, $"La promotion avec l'ID {idPromotion} n'existe pas ou est désactivée.", string.Empty);
            }

            if (promotion.Faculte?.Site?.IdSite != idSite)
            {
                return (false, $"La promotion {idPromotion} n'appartient pas au site {idSite}.", string.Empty);
            }

            // Valider l'Année académique
            var anneeAccademique = await _context.AnneeAccademiques
                .Include(a => a.Universite)
                .FirstOrDefaultAsync(a => a.IdAnneeAccademique == idAnneeAccademique && a.Statut == true);
            
            if (anneeAccademique == null)
            {
                return (false, $"L'année académique avec l'ID {idAnneeAccademique} n'existe pas ou est désactivée.", string.Empty);
            }

            if (anneeAccademique.Universite?.IdUniversite != site.IdUniversite)
            {
                return (false, $"L'année académique {idAnneeAccademique} n'appartient pas à l'université du site {idSite}.", string.Empty);
            }

            return (true, string.Empty, site.Nom ?? string.Empty);
        }

        /// <summary>
        /// Étape 3 : Lecture du fichier Excel et conversion en InscriptionExcelRaw[]
        /// </summary>
        private async Task<List<InscriptionExcelRaw>> ReadExcelFileAsync(Stream fileStream)
        {
            var result = new List<InscriptionExcelRaw>();

            try
            {
                using var package = new ExcelPackage(fileStream);
                var worksheet = package.Workbook.Worksheets.FirstOrDefault();
                
                if (worksheet == null)
                {
                    _logger.LogWarning("❌ Le fichier Excel ne contient aucune feuille de calcul");
                    return result;
                }

                var rowCount = worksheet.Dimension?.Rows ?? 0;
                if (rowCount < 2) // Au moins l'en-tête + 1 ligne de données
                {
                    _logger.LogWarning("❌ La feuille de calcul est vide");
                    return result;
                }

                // Lire les en-têtes (ligne 1)
                var headers = new Dictionary<string, int>();
                for (int col = 1; col <= worksheet.Dimension.End.Column; col++)
                {
                    var headerValue = worksheet.Cells[1, col].Value?.ToString()?.Trim();
                    if (!string.IsNullOrEmpty(headerValue))
                    {
                        headers[headerValue] = col;
                    }
                }

                // Vérifier que toutes les colonnes obligatoires sont présentes
                var colonnesManquantes = _colonnesObligatoires.Where(c => !headers.ContainsKey(c)).ToList();
                if (colonnesManquantes.Any())
                {
                    _logger.LogWarning("❌ Colonnes manquantes : {Colonnes}", string.Join(", ", colonnesManquantes));
                    throw new Exception($"Colonnes manquantes dans le fichier Excel : {string.Join(", ", colonnesManquantes)}");
                }

                // Lire les données (lignes 2 à N)
                for (int row = 2; row <= rowCount; row++)
                {
                    var raw = new InscriptionExcelRaw
                    {
                        NumeroLigne = row,
                        DateInscription = GetDateTimeValue(worksheet, row, headers, "DateInscription"),
                        NomEtudiant = GetStringValue(worksheet, row, headers, "NomEtudiant"),
                        PostnomEtudiant = GetStringValue(worksheet, row, headers, "PostnomEtudiant"),
                        PrenomEtudiant = GetStringValue(worksheet, row, headers, "PrenomEtudiant"),
                        GenreEtudiant = GetStringValue(worksheet, row, headers, "GenreEtudiant"),
                        DateNaissanceEtudiant = GetDateTimeValue(worksheet, row, headers, "DateNaissanceEtudiant"),
                        LieuNaissanceEtudiant = GetStringValue(worksheet, row, headers, "LieuNaissanceEtudiant"),
                        NationaliteEtudiant = GetStringValue(worksheet, row, headers, "NationaliteEtudiant"),
                        NomCompletTuteur = GetStringValue(worksheet, row, headers, "NomCompletTuteur"),
                        GenreTuteur = GetStringValue(worksheet, row, headers, "GenreTuteur"),
                        // Colonnes optionnelles
                        ProvinceEtudiant = GetStringValue(worksheet, row, headers, "ProvinceEtudiant"),
                        VilleEtudiant = GetStringValue(worksheet, row, headers, "VilleEtudiant"),
                        CommuneEtudiant = GetStringValue(worksheet, row, headers, "CommuneEtudiant"),
                        QuartierEtudiant = GetStringValue(worksheet, row, headers, "QuartierEtudiant"),
                        AvenueEtudiant = GetStringValue(worksheet, row, headers, "AvenueEtudiant"),
                        NumeroEtudiant = GetStringValue(worksheet, row, headers, "NumeroEtudiant"),
                        CommentaireEtudiant = GetStringValue(worksheet, row, headers, "CommentaireEtudiant"),
                        PhotoEtudiantUrl = GetStringValue(worksheet, row, headers, "PhotoEtudiantUrl"),
                        MatriculeEtudiant = GetStringValue(worksheet, row, headers, "MatriculeEtudiant"),
                        EmailEtudiant = GetStringValue(worksheet, row, headers, "EmailEtudiant"),
                        EmailTuteur = GetStringValue(worksheet, row, headers, "EmailTuteur"),
                        TelephoneTuteur = GetStringValue(worksheet, row, headers, "TelephoneTuteur"),
                        NomCompletRepresentant = GetStringValue(worksheet, row, headers, "NomCompletRepresentant"),
                        TelephoneRepresentant = GetStringValue(worksheet, row, headers, "TelephoneRepresentant")
                    };

                    result.Add(raw);
                }

                _logger.LogInformation("✅ {Count} lignes lues depuis le fichier Excel", result.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Erreur lors de la lecture du fichier Excel");
                throw;
            }
        }

        /// <summary>
        /// Méthodes utilitaires pour lire les valeurs depuis Excel
        /// </summary>
        private string? GetStringValue(ExcelWorksheet worksheet, int row, Dictionary<string, int> headers, string columnName)
        {
            if (!headers.ContainsKey(columnName))
                return null;

            var col = headers[columnName];
            var value = worksheet.Cells[row, col].Value;
            return value?.ToString()?.Trim();
        }

        private DateTime? GetDateTimeValue(ExcelWorksheet worksheet, int row, Dictionary<string, int> headers, string columnName)
        {
            if (!headers.ContainsKey(columnName))
                return null;

            var col = headers[columnName];
            var value = worksheet.Cells[row, col].Value;

            if (value is DateTime dateTime)
                return dateTime;

            if (value is double doubleValue)
                return DateTime.FromOADate(doubleValue);

            if (DateTime.TryParse(value?.ToString(), out var parsedDate))
                return parsedDate;

            return null;
        }

        /// <summary>
        /// Étape 4 : Conversion InscriptionExcelRaw → InscriptionExcelDto avec enrichissement
        /// </summary>
        private List<InscriptionExcelDto> ConvertToInscriptionExcelDto(
            List<InscriptionExcelRaw> rawData,
            int idSite,
            int idPromotion,
            int idAnneeAccademique,
            string typeInscription)
        {
            var result = new List<InscriptionExcelDto>();

            foreach (var raw in rawData)
            {
                var dto = new InscriptionExcelDto
                {
                    NumeroLigne = raw.NumeroLigne,
                    IdSite = idSite,
                    IdPromotion = idPromotion,
                    IdAnneeAccademique = idAnneeAccademique,
                    Type = typeInscription,
                    DateInscription = raw.DateInscription ?? DateTime.Now,
                    NomEtudiant = raw.NomEtudiant ?? string.Empty,
                    PostnomEtudiant = raw.PostnomEtudiant ?? string.Empty,
                    PrenomEtudiant = raw.PrenomEtudiant ?? string.Empty,
                    GenreEtudiant = raw.GenreEtudiant ?? string.Empty,
                    DateNaissanceEtudiant = raw.DateNaissanceEtudiant ?? DateTime.MinValue,
                    LieuNaissanceEtudiant = raw.LieuNaissanceEtudiant ?? string.Empty,
                    NationaliteEtudiant = raw.NationaliteEtudiant ?? string.Empty,
                    NomCompletTuteur = raw.NomCompletTuteur ?? string.Empty,
                    GenreTuteur = raw.GenreTuteur,
                    // Optionnels
                    ProvinceEtudiant = raw.ProvinceEtudiant,
                    VilleEtudiant = raw.VilleEtudiant,
                    CommuneEtudiant = raw.CommuneEtudiant,
                    QuartierEtudiant = raw.QuartierEtudiant,
                    AvenueEtudiant = raw.AvenueEtudiant,
                    NumeroEtudiant = raw.NumeroEtudiant,
                    CommentaireEtudiant = raw.CommentaireEtudiant,
                    PhotoEtudiantUrl = raw.PhotoEtudiantUrl,
                    MatriculeEtudiant = raw.MatriculeEtudiant,
                    EmailEtudiant = raw.EmailEtudiant,
                    EmailTuteur = raw.EmailTuteur,
                    TelephoneTuteur = raw.TelephoneTuteur,
                    NomCompletRepresentant = raw.NomCompletRepresentant,
                    TelephoneRepresentant = raw.TelephoneRepresentant
                };

                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Étape 5 : Validation des données (champs obligatoires, formats)
        /// </summary>
        private void ValidateInscriptions(List<InscriptionExcelDto> inscriptions)
        {
            foreach (var inscription in inscriptions)
            {
                // Validation des champs obligatoires
                if (string.IsNullOrWhiteSpace(inscription.NomEtudiant))
                    inscription.Erreurs.Add("Le nom de l'étudiant est obligatoire");

                if (string.IsNullOrWhiteSpace(inscription.PostnomEtudiant))
                    inscription.Erreurs.Add("Le postnom de l'étudiant est obligatoire");

                if (string.IsNullOrWhiteSpace(inscription.PrenomEtudiant))
                    inscription.Erreurs.Add("Le prénom de l'étudiant est obligatoire");

                if (string.IsNullOrWhiteSpace(inscription.GenreEtudiant))
                    inscription.Erreurs.Add("Le genre de l'étudiant est obligatoire");
                else if (inscription.GenreEtudiant.ToUpper() != "M" && inscription.GenreEtudiant.ToUpper() != "F")
                    inscription.Erreurs.Add("Le genre de l'étudiant doit être M ou F");

                if (inscription.DateNaissanceEtudiant == DateTime.MinValue)
                    inscription.Erreurs.Add("La date de naissance de l'étudiant est obligatoire");
                else if (inscription.DateNaissanceEtudiant > DateTime.Now)
                    inscription.Erreurs.Add("La date de naissance de l'étudiant ne peut pas être dans le futur");

                if (string.IsNullOrWhiteSpace(inscription.LieuNaissanceEtudiant))
                    inscription.Erreurs.Add("Le lieu de naissance de l'étudiant est obligatoire");

                if (string.IsNullOrWhiteSpace(inscription.NationaliteEtudiant))
                    inscription.Erreurs.Add("La nationalité de l'étudiant est obligatoire");

                if (string.IsNullOrWhiteSpace(inscription.NomCompletTuteur))
                    inscription.Erreurs.Add("Le nom complet du tuteur est obligatoire");

                if (string.IsNullOrWhiteSpace(inscription.GenreTuteur))
                    inscription.Erreurs.Add("Le genre du tuteur est obligatoire");
                else if (inscription.GenreTuteur.ToUpper() != "M" && inscription.GenreTuteur.ToUpper() != "F")
                    inscription.Erreurs.Add("Le genre du tuteur doit être M ou F");

                // Validation des formats optionnels
                if (!string.IsNullOrWhiteSpace(inscription.EmailEtudiant) && !IsValidEmail(inscription.EmailEtudiant))
                    inscription.Erreurs.Add("L'email de l'étudiant n'est pas valide");

                if (!string.IsNullOrWhiteSpace(inscription.EmailTuteur) && !IsValidEmail(inscription.EmailTuteur))
                    inscription.Erreurs.Add("L'email du tuteur n'est pas valide");

                if (!string.IsNullOrWhiteSpace(inscription.TelephoneTuteur) && !IsValidPhone(inscription.TelephoneTuteur))
                    inscription.Erreurs.Add("Le téléphone du tuteur n'est pas valide");
            }
        }

        /// <summary>
        /// Étape 6 : Déduplication des doublons dans le fichier
        /// </summary>
        private void DeduplicateInFile(List<InscriptionExcelDto> inscriptions)
        {
            var seen = new Dictionary<string, int>();

            foreach (var inscription in inscriptions)
            {
                if (!inscription.EstValide)
                    continue; // Ignorer les lignes déjà invalides

                var key = $"{inscription.NomEtudiant}_{inscription.PostnomEtudiant}_{inscription.PrenomEtudiant}_{inscription.DateNaissanceEtudiant:yyyy-MM-dd}_{inscription.IdPromotion}";

                if (seen.ContainsKey(key))
                {
                    inscription.Erreurs.Add($"Doublon détecté dans le fichier (ligne {seen[key]} déjà traitée)");
                    _logger.LogWarning("🔄 Doublon détecté à la ligne {Ligne} (identique à la ligne {LigneOriginale}",
                        inscription.NumeroLigne, seen[key]);
                }
                else
                {
                    seen[key] = inscription.NumeroLigne;
                }
            }
        }

        /// <summary>
        /// Étape 8 : Traitement par lots des inscriptions valides
        /// </summary>
        private async Task<List<InscriptionCreee>> ProcessBatchesAsync(
            List<InscriptionExcelDto> inscriptionsValides,
            string nomSite)
        {
            var result = new List<InscriptionCreee>();
            var batches = inscriptionsValides
                .Select((inscription, index) => new { inscription, index })
                .GroupBy(x => x.index / TAILLE_LOT)
                .Select(g => g.Select(x => x.inscription).ToList())
                .ToList();

            _logger.LogInformation("📦 Traitement de {Count} inscriptions en {Batches} lot(s)", 
                inscriptionsValides.Count, batches.Count);

            foreach (var batch in batches)
            {
                foreach (var inscriptionDto in batch)
                {
                    try
                    {
                        // Convertir InscriptionExcelDto → CreateInscriptionDto
                        var createDto = ConvertToCreateInscriptionDto(inscriptionDto, nomSite);

                        // Créer l'inscription
                        var inscriptionResult = await _inscriptionRepository.CreateInscriptionAsync(createDto);

                        if (inscriptionResult.Success)
                        {
                            result.Add(new InscriptionCreee
                            {
                                Success = true,
                                IdInscription = inscriptionResult.IdInscription,
                                IdEtudiant = inscriptionResult.IdEtudiant,
                                MatriculeEtudiant = createDto.MatriculeEtudiant,
                                NomCompletEtudiant = $"{inscriptionDto.PrenomEtudiant} {inscriptionDto.NomEtudiant} {inscriptionDto.PostnomEtudiant}",
                                Message = "Inscription créée avec succès"
                            });

                            _logger.LogInformation("✅ Inscription créée pour {Nom} (ligne {Ligne})",
                                result.Last().NomCompletEtudiant, inscriptionDto.NumeroLigne);
                        }
                        else
                        {
                            result.Add(new InscriptionCreee
                            {
                                Success = false,
                                Message = inscriptionResult.Message
                            });

                            _logger.LogWarning("❌ Échec de l'inscription pour la ligne {Ligne} : {Erreur}",
                                inscriptionDto.NumeroLigne, inscriptionResult.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "❌ Erreur lors de la création de l'inscription (ligne {Ligne})",
                            inscriptionDto.NumeroLigne);

                        result.Add(new InscriptionCreee
                        {
                            Success = false,
                            Message = $"Erreur : {ex.Message}"
                        });
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Conversion InscriptionExcelDto → CreateInscriptionDto
        /// </summary>
        private CreateInscriptionDto ConvertToCreateInscriptionDto(InscriptionExcelDto excelDto, string nomSite)
        {
            var dto = new CreateInscriptionDto
            {
                Type = excelDto.Type,
                IdSite = excelDto.IdSite,
                IdPromotion = excelDto.IdPromotion,
                IdAnneeAccademique = excelDto.IdAnneeAccademique,
                DateInscription = excelDto.DateInscription,
                StatutInscription = "En attente",
                NomEtudiant = excelDto.NomEtudiant,
                PostnomEtudiant = excelDto.PostnomEtudiant,
                PrenomEtudiant = excelDto.PrenomEtudiant,
                GenreEtudiant = excelDto.GenreEtudiant.ToUpper(),
                DateNaissanceEtudiant = excelDto.DateNaissanceEtudiant,
                LieuNaissanceEtudiant = excelDto.LieuNaissanceEtudiant,
                NationaliteEtudiant = excelDto.NationaliteEtudiant,
                NomCompletTuteur = excelDto.NomCompletTuteur,
                TelephoneTuteur = excelDto.TelephoneTuteur,
                // Optionnels
                ProvinceEtudiant = excelDto.ProvinceEtudiant,
                VilleEtudiant = excelDto.VilleEtudiant,
                CommuneEtudiant = excelDto.CommuneEtudiant,
                QuartierEtudiant = excelDto.QuartierEtudiant,
                AvenueEtudiant = excelDto.AvenueEtudiant,
                NumeroEtudiant = excelDto.NumeroEtudiant,
                CommentaireEtudiant = excelDto.CommentaireEtudiant,
                PhotoEtudiantUrl = excelDto.PhotoEtudiantUrl,
                EmailEtudiant = excelDto.EmailEtudiant
            };

            // Générer le matricule si non fourni
            if (string.IsNullOrWhiteSpace(excelDto.MatriculeEtudiant))
            {
                dto.MatriculeEtudiant = _inscriptionRepository.GenerateMatriculeEtudiant(nomSite, dto);
            }
            else
            {
                dto.MatriculeEtudiant = excelDto.MatriculeEtudiant;
            }

            return dto;
        }

        /// <summary>
        /// Génération du message de résultat
        /// </summary>
        private string GenerateResultMessage(BulkInscriptionResult result)
        {
            if (result.LignesReussies == result.TotalLignes)
            {
                return $"Traitement terminé : {result.LignesReussies} inscription(s) réussie(s) sur {result.TotalLignes} ligne(s)";
            }
            else if (result.LignesReussies == 0)
            {
                return $"Aucune inscription créée : {result.LignesEchouees} erreur(s) sur {result.TotalLignes} ligne(s)";
            }
            else
            {
                return $"Traitement terminé : {result.LignesReussies} inscription(s) réussie(s) sur {result.TotalLignes} ligne(s), {result.LignesEchouees} échouée(s)";
            }
        }

        /// <summary>
        /// Génère un template Excel pour faciliter la saisie
        /// </summary>
        public byte[] GenerateTemplate()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Inscriptions");

            // En-têtes
            var headers = new[]
            {
                "DateInscription",
                "NomEtudiant",
                "PostnomEtudiant",
                "PrenomEtudiant",
                "GenreEtudiant",
                "DateNaissanceEtudiant",
                "LieuNaissanceEtudiant",
                "NationaliteEtudiant",
                "NomCompletTuteur",
                "GenreTuteur",
                "EmailTuteur",
                "TelephoneTuteur",
                "ProvinceEtudiant",
                "VilleEtudiant",
                "CommuneEtudiant",
                "QuartierEtudiant",
                "AvenueEtudiant",
                "NumeroEtudiant",
                "EmailEtudiant",
                "MatriculeEtudiant",
                "CommentaireEtudiant",
                "PhotoEtudiantUrl"
            };

            // Écrire les en-têtes
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                worksheet.Cells[1, i + 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                worksheet.Cells[1, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
            }

            // Ajouter des exemples de données (ligne 2)
            worksheet.Cells[2, 1].Value = DateTime.Now.ToString("yyyy-MM-dd");
            worksheet.Cells[2, 2].Value = "MUKENDI";
            worksheet.Cells[2, 3].Value = "KALALA";
            worksheet.Cells[2, 4].Value = "Jean";
            worksheet.Cells[2, 5].Value = "M";
            worksheet.Cells[2, 6].Value = new DateTime(2010, 5, 15).ToString("yyyy-MM-dd");
            worksheet.Cells[2, 7].Value = "Kinshasa";
            worksheet.Cells[2, 8].Value = "Congolaise";
            worksheet.Cells[2, 9].Value = "MUKENDI Pierre";
            worksheet.Cells[2, 10].Value = "M";
            worksheet.Cells[2, 11].Value = "pierre.mukendi@email.com";
            worksheet.Cells[2, 12].Value = "+243900000000";

            // Ajuster la largeur des colonnes
            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }

        // Méthodes utilitaires de validation
        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            // Validation simple : au moins 8 chiffres
            var digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 8;
        }
    }
}

