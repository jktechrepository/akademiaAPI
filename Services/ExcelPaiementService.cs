using akademiaAPI.Data;
using akademiaAPI.Models;
using akademiaAPI.Models.DTOs;
using akademiaAPI.Services.Repositories;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace akademiaAPI.Services
{
    /// <summary>
    /// Service pour l'import en masse de paiements depuis un fichier Excel
    /// avec recherche intelligente d'étudiants et frais par nom
    /// </summary>
    public class ExcelPaiementService
    {
        private readonly akademiaDbContext _context;
        private readonly IPaiementRepository _paiementRepository;
        private readonly ILogger<ExcelPaiementService> _logger;
        private const int TAILLE_MAX_FICHIER = 10 * 1024 * 1024; // 10 MB
        private const int TAILLE_LOT = 50; // Traitement par lots de 50 paiements

        // Colonnes obligatoires dans le fichier Excel
        private readonly string[] _colonnesObligatoires = new[]
        {
            "DatePaiement",
            "Montant",
            "Devise",
            "ModePaiement",
            "NomCompletEtudiant",
            "LibelleFrais"
        };

        // Dictionnaires pour recherche rapide (chargés en mémoire)
        private Dictionary<string, int> _etudiantsExacts = new Dictionary<string, int>();
        private Dictionary<int, EtudiantInfo> _etudiantsParMots = new Dictionary<int, EtudiantInfo>();
        private Dictionary<string, int> _fraisExacts = new Dictionary<string, int>();
        private Dictionary<int, FraisInfo> _fraisParMots = new Dictionary<int, FraisInfo>();

        public ExcelPaiementService(
            akademiaDbContext context,
            IPaiementRepository paiementRepository,
            ILogger<ExcelPaiementService> logger)
        {
            _context = context;
            _paiementRepository = paiementRepository;
            _logger = logger;
            
            // Configuration EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        /// <summary>
        /// Point d'entrée principal : Traite un fichier Excel et crée les paiements
        /// </summary>
        public async Task<BulkPaiementResult> ProcessExcelFileAsync(
            Stream fileStream,
            string fileName,
            int idUniversite,
            int idUtilisateur)
        {
            var result = new BulkPaiementResult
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

                // Étape 2 : Chargement en mémoire des étudiants et frais
                await LoadEtudiantsByUniversiteAsync(idUniversite);
                await LoadFraisByUniversiteAsync(idUniversite);
                _logger.LogInformation("📚 {Etudiants} étudiants et {Frais} frais chargés en mémoire",
                    _etudiantsExacts.Count, _fraisExacts.Count);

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

                // Étape 4 : Conversion et recherche intelligente
                var paiementsDto = ConvertToPaiementExcelDto(rawData, idUtilisateur);

                // Étape 5 : Validation des données
                ValidatePaiements(paiementsDto, idUniversite);

                // Étape 6 : Déduplication
                DeduplicateInFile(paiementsDto);
                result.DoublonsDetectes = paiementsDto.Count(i => i.Erreurs.Any(e => e.Contains("Doublon détecté")));

                // Étape 7 : Séparation des lignes valides/invalides
                _logger.LogInformation("📊 Avant séparation : {Total} paiements DTO", paiementsDto.Count);
                foreach (var p in paiementsDto)
                {
                    _logger.LogInformation("   Ligne {Ligne}: Valide={Valide}, Erreurs={ErreursCount}, IdEtudiant={IdEtudiant}, IdFrais={IdFrais}",
                        p.NumeroLigne, p.EstValide, p.Erreurs.Count, p.IdEtudiant, p.IdFrais);
                }
                
                var lignesValides = paiementsDto.Where(i => i.EstValide).ToList();
                var lignesInvalides = paiementsDto.Where(i => !i.EstValide).ToList();
                
                _logger.LogInformation("📊 Après séparation : {Valides} valides, {Invalides} invalides", 
                    lignesValides.Count, lignesInvalides.Count);

                result.LignesAvecErreurs = lignesInvalides.Select(l => new LigneErreurPaiement
                {
                    NumeroLigne = l.NumeroLigne,
                    DatePaiement = l.DatePaiement,
                    Montant = l.Montant,
                    Devise = l.Devise,
                    ModePaiement = l.ModePaiement,
                    NomCompletEtudiant = l.NomCompletEtudiantOriginal,
                    LibelleFrais = l.LibelleFraisOriginal,
                    Erreurs = l.Erreurs
                }).ToList();

                result.LignesEchouees = lignesInvalides.Count;

                // Étape 8 : Sauvegarde des paiements échoués
                if (lignesInvalides.Any())
                {
                    await SaveCrashedPaiementsAsync(lignesInvalides, fileName, idUniversite, idUtilisateur);
                }

                // Étape 9 : Traitement par lots des lignes valides
                if (lignesValides.Any())
                {
                    var paiementsCrees = await ProcessBatchesAsync(lignesValides);
                    result.PaiementsCrees = paiementsCrees;
                    result.LignesReussies = paiementsCrees.Count;
                }

                // Étape 10 : Génération du message de résultat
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
        /// Étape 2 : Chargement des étudiants en mémoire pour recherche rapide
        /// </summary>
        private async Task LoadEtudiantsByUniversiteAsync(int idUniversite)
        {
            _etudiantsExacts.Clear();
            _etudiantsParMots.Clear();

            var etudiants = await _context.Etudiants
                .Include(e => e.Promotion)
                    .ThenInclude(p => p.Faculte)
                        .ThenInclude(f => f.Site)
                            .ThenInclude(s => s.Universite)
                .Where(e => e.Statut == true)
                .Where(e => e.Promotion != null && 
                           e.Promotion.Faculte != null && 
                           e.Promotion.Faculte.Site != null &&
                           e.Promotion.Faculte.Site.Universite != null &&
                           e.Promotion.Faculte.Site.Universite.IdUniversite == idUniversite)
                .ToListAsync();

            foreach (var etudiant in etudiants)
            {
                // Construire le nom complet si non fourni
                var nomComplet = etudiant.NomComplet;
                if (string.IsNullOrWhiteSpace(nomComplet))
                {
                    nomComplet = $"{etudiant.Prenom ?? ""} {etudiant.Nom ?? ""} {etudiant.Postnom ?? ""}".Trim();
                }
                
                if (string.IsNullOrWhiteSpace(nomComplet))
                {
                    _logger.LogWarning("⚠️ Étudiant ID {Id} sans nom complet, ignoré", etudiant.IdEtudiant);
                    continue;
                }

                var nomNormalise = NormalizeName(nomComplet);
                
                // Dictionnaire pour recherche exacte
                if (!_etudiantsExacts.ContainsKey(nomNormalise))
                {
                    _etudiantsExacts[nomNormalise] = etudiant.IdEtudiant;
                    _logger.LogDebug("📝 Étudiant chargé : '{NomComplet}' → Normalisé: '{NomNormalise}' (ID: {Id})",
                        nomComplet, nomNormalise, etudiant.IdEtudiant);
                }
                else
                {
                    _logger.LogWarning("⚠️ Collision de nom normalisé : '{NomNormalise}' (ID existant: {IdExistant}, ID nouveau: {IdNouveau})",
                        nomNormalise, _etudiantsExacts[nomNormalise], etudiant.IdEtudiant);
                }

                // Dictionnaire pour recherche par mots
                _etudiantsParMots[etudiant.IdEtudiant] = new EtudiantInfo
                {
                    IdEtudiant = etudiant.IdEtudiant,
                    NomComplet = nomComplet,
                    NomNormalise = nomNormalise,
                    Mots = ExtractWords(nomComplet)
                };
            }

            _logger.LogInformation("✅ {Count} étudiants chargés en mémoire pour l'université {IdUniversite}",
                _etudiantsExacts.Count, idUniversite);
            
            // Log de débogage : afficher les noms chargés
            if (_etudiantsExacts.Count > 0)
            {
                _logger.LogInformation("📋 Étudiants chargés (premiers 5) :");
                var premiers = _etudiantsParMots.Values.Take(5);
                foreach (var etudiant in premiers)
                {
                    _logger.LogInformation("   - '{NomComplet}' → Normalisé: '{NomNormalise}' (ID: {Id})",
                        etudiant.NomComplet, etudiant.NomNormalise, etudiant.IdEtudiant);
                }
            }
        }

        /// <summary>
        /// Étape 2 : Chargement des frais en mémoire pour recherche rapide
        /// </summary>
        private async Task LoadFraisByUniversiteAsync(int idUniversite)
        {
            _fraisExacts.Clear();
            _fraisParMots.Clear();

            // Les frais peuvent être liés à Site, Faculte, Departement, Option, ou Promotion
            // Tous ces éléments appartiennent à une université via Site
            var frais = await _context.Frais
                .Include(f => f.Site)
                    .ThenInclude(s => s.Universite)
                .Include(f => f.Faculte)
                    .ThenInclude(fac => fac.Site)
                        .ThenInclude(s => s.Universite)
                .Include(f => f.Promotion)
                    .ThenInclude(p => p.Faculte)
                        .ThenInclude(fac => fac.Site)
                            .ThenInclude(s => s.Universite)
                .Where(f => f.Statut == true)
                .Where(f => (f.Site != null && f.Site.Universite != null && f.Site.Universite.IdUniversite == idUniversite) ||
                           (f.Faculte != null && f.Faculte.Site != null && f.Faculte.Site.Universite != null && f.Faculte.Site.Universite.IdUniversite == idUniversite) ||
                           (f.Promotion != null && f.Promotion.Faculte != null && f.Promotion.Faculte.Site != null && f.Promotion.Faculte.Site.Universite != null && f.Promotion.Faculte.Site.Universite.IdUniversite == idUniversite))
                .ToListAsync();

            foreach (var fraisItem in frais)
            {
                if (string.IsNullOrWhiteSpace(fraisItem.LibelleFrais))
                    continue;

                var libelleNormalise = NormalizeName(fraisItem.LibelleFrais);
                
                // Dictionnaire pour recherche exacte
                if (!_fraisExacts.ContainsKey(libelleNormalise))
                {
                    _fraisExacts[libelleNormalise] = fraisItem.IdFrais;
                }

                // Dictionnaire pour recherche par mots
                _fraisParMots[fraisItem.IdFrais] = new FraisInfo
                {
                    IdFrais = fraisItem.IdFrais,
                    LibelleFrais = fraisItem.LibelleFrais,
                    LibelleNormalise = libelleNormalise,
                    Mots = ExtractWords(fraisItem.LibelleFrais)
                };
            }

            _logger.LogInformation("✅ {Count} frais chargés en mémoire pour l'université {IdUniversite}",
                _fraisExacts.Count, idUniversite);
        }

        /// <summary>
        /// Normalise un nom pour la recherche (supprime accents, espaces, caractères spéciaux)
        /// </summary>
        private string NormalizeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            // Étape 1 : Suppression des accents
            var normalized = RemoveAccents(name);

            // Étape 2 : Remplacement des caractères spéciaux par des espaces
            normalized = Regex.Replace(normalized, @"[^a-zA-Z0-9\s]", " ");

            // Étape 3 : Normalisation des espaces multiples
            normalized = Regex.Replace(normalized, @"\s+", " ").Trim();

            // Étape 4 : Suppression de TOUS les espaces
            normalized = normalized.Replace(" ", string.Empty);

            // Étape 5 : Mise en majuscules
            return normalized.ToUpperInvariant();
        }

        /// <summary>
        /// Supprime les accents d'une chaîne
        /// </summary>
        private string RemoveAccents(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != System.Globalization.UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// Extrait les mots individuels d'un nom (normalisés)
        /// </summary>
        private List<string> ExtractWords(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<string>();

            // Supprimer les accents et caractères spéciaux
            var normalized = RemoveAccents(name);
            normalized = Regex.Replace(normalized, @"[^a-zA-Z0-9\s]", " ");
            normalized = Regex.Replace(normalized, @"\s+", " ").Trim();

            // Extraire les mots et normaliser chacun
            return normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => word.ToUpperInvariant())
                .Where(word => word.Length > 0)
                .ToList();
        }

        /// <summary>
        /// Recherche intelligente d'un étudiant par nom
        /// </summary>
        private (int? IdEtudiant, string Methode) FindEtudiantByName(string nomComplet)
        {
            if (string.IsNullOrWhiteSpace(nomComplet))
                return (null, string.Empty);

            var nomNormalise = NormalizeName(nomComplet);
            _logger.LogInformation("🔍 Recherche étudiant : '{Nom}' → Normalisé: '{NomNormalise}'", nomComplet, nomNormalise);

            // Étape 1 : Recherche exacte
            if (_etudiantsExacts.TryGetValue(nomNormalise, out var idExact))
            {
                _logger.LogInformation("✅ Élève trouvé (recherche exacte) : '{Nom}' → ID {Id}", nomComplet, idExact);
                return (idExact, "exacte");
            }
            
            _logger.LogInformation("🔍 Recherche exacte échouée pour '{Nom}' (normalisé: '{NomNormalise}'). Tentative recherche par mots...",
                nomComplet, nomNormalise);
            
            // Log de débogage : afficher les clés disponibles
            if (_etudiantsExacts.Count <= 10)
            {
                var cles = string.Join(", ", _etudiantsExacts.Keys);
                _logger.LogInformation("🔑 Clés disponibles dans le dictionnaire : {Cles}", cles);
            }

            // Étape 2 : Recherche par mots individuels (si au moins 2 mots)
            var motsRecherches = ExtractWords(nomComplet);
            if (motsRecherches.Count >= 2)
            {
                foreach (var etudiant in _etudiantsParMots.Values)
                {
                    // Vérifier si tous les mots recherchés sont présents dans les mots de l'étudiant
                    var tousMotsPresents = motsRecherches.All(motRecherche =>
                        etudiant.Mots.Any(motEtudiant => motEtudiant == motRecherche));

                    if (tousMotsPresents)
                    {
                        // Vérifier s'il y a plusieurs correspondances
                        var correspondances = _etudiantsParMots.Values
                            .Where(e => motsRecherches.All(mr => e.Mots.Contains(mr)))
                            .ToList();

                        if (correspondances.Count > 1)
                        {
                            _logger.LogWarning("⚠️ Plusieurs étudiants correspondants pour '{Nom}' : {Count} trouvés, utilisation du premier (ID {Id})",
                                nomComplet, correspondances.Count, etudiant.IdEtudiant);
                        }
                        else
                        {
                            _logger.LogDebug("✅ Élève trouvé (recherche par mots) : '{Nom}' → ID {Id} (Nom BDD: '{NomBDD}')",
                                nomComplet, etudiant.IdEtudiant, etudiant.NomComplet);
                        }

                        return (etudiant.IdEtudiant, "par_mots");
                    }
                }
            }

            _logger.LogWarning("❌ Élève introuvable : '{Nom}'", nomComplet);
            return (null, string.Empty);
        }

        /// <summary>
        /// Recherche intelligente d'un frais par libellé
        /// </summary>
        private (int? IdFrais, string Methode) FindFraisByName(string libelleFrais)
        {
            if (string.IsNullOrWhiteSpace(libelleFrais))
                return (null, string.Empty);

            var libelleNormalise = NormalizeName(libelleFrais);

            // Étape 1 : Recherche exacte
            if (_fraisExacts.TryGetValue(libelleNormalise, out var idExact))
            {
                _logger.LogDebug("✅ Frais trouvé (recherche exacte) : '{Libelle}' → ID {Id}", libelleFrais, idExact);
                return (idExact, "exacte");
            }

            // Étape 2 : Recherche par mots individuels (si au moins 2 mots)
            var motsRecherches = ExtractWords(libelleFrais);
            if (motsRecherches.Count >= 2)
            {
                foreach (var frais in _fraisParMots.Values)
                {
                    // Vérifier si tous les mots recherchés sont présents dans les mots du frais
                    var tousMotsPresents = motsRecherches.All(motRecherche =>
                        frais.Mots.Any(motFrais => motFrais == motRecherche));

                    if (tousMotsPresents)
                    {
                        // Vérifier s'il y a plusieurs correspondances
                        var correspondances = _fraisParMots.Values
                            .Where(f => motsRecherches.All(mr => f.Mots.Contains(mr)))
                            .ToList();

                        if (correspondances.Count > 1)
                        {
                            _logger.LogWarning("⚠️ Plusieurs frais correspondants pour '{Libelle}' : {Count} trouvés, utilisation du premier (ID {Id})",
                                libelleFrais, correspondances.Count, frais.IdFrais);
                        }
                        else
                        {
                            _logger.LogDebug("✅ Frais trouvé (recherche par mots) : '{Libelle}' → ID {Id} (Libellé BDD: '{LibelleBDD}')",
                                libelleFrais, frais.IdFrais, frais.LibelleFrais);
                        }

                        return (frais.IdFrais, "par_mots");
                    }
                }
            }

            _logger.LogWarning("❌ Frais introuvable : '{Libelle}'", libelleFrais);
            return (null, string.Empty);
        }

        // Classes internes pour stocker les informations de recherche
        private class EtudiantInfo
        {
            public int IdEtudiant { get; set; }
            public string NomComplet { get; set; } = string.Empty;
            public string NomNormalise { get; set; } = string.Empty;
            public List<string> Mots { get; set; } = new List<string>();
        }

        private class FraisInfo
        {
            public int IdFrais { get; set; }
            public string LibelleFrais { get; set; } = string.Empty;
            public string LibelleNormalise { get; set; } = string.Empty;
            public List<string> Mots { get; set; } = new List<string>();
        }

        /// <summary>
        /// Étape 3 : Lecture du fichier Excel et conversion en PaiementExcelRaw[]
        /// </summary>
        private async Task<List<PaiementExcelRaw>> ReadExcelFileAsync(Stream fileStream)
        {
            var result = new List<PaiementExcelRaw>();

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
                    var raw = new PaiementExcelRaw
                    {
                        NumeroLigne = row,
                        DatePaiement = GetDateTimeValue(worksheet, row, headers, "DatePaiement"),
                        Montant = GetDoubleValue(worksheet, row, headers, "Montant"),
                        Devise = GetStringValue(worksheet, row, headers, "Devise"),
                        ModePaiement = GetStringValue(worksheet, row, headers, "ModePaiement"),
                        NomCompletEtudiant = GetStringValue(worksheet, row, headers, "NomCompletEtudiant"),
                        LibelleFrais = GetStringValue(worksheet, row, headers, "LibelleFrais"),
                        // Optionnels
                        ReferenceTransaction = GetStringValue(worksheet, row, headers, "ReferenceTransaction"),
                        JustificatifUrl = GetStringValue(worksheet, row, headers, "JustificatifUrl"),
                        Commentaire = GetStringValue(worksheet, row, headers, "Commentaire")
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

        private double? GetDoubleValue(ExcelWorksheet worksheet, int row, Dictionary<string, int> headers, string columnName)
        {
            if (!headers.ContainsKey(columnName))
                return null;

            var col = headers[columnName];
            var value = worksheet.Cells[row, col].Value;

            if (value is double doubleValue)
                return doubleValue;

            if (value is int intValue)
                return intValue;

            if (double.TryParse(value?.ToString(), out var parsedDouble))
                return parsedDouble;

            return null;
        }

        /// <summary>
        /// Étape 4 : Conversion PaiementExcelRaw → PaiementExcelDto avec recherche intelligente
        /// </summary>
        private List<PaiementExcelDto> ConvertToPaiementExcelDto(
            List<PaiementExcelRaw> rawData,
            int idUtilisateur)
        {
            var result = new List<PaiementExcelDto>();

            foreach (var raw in rawData)
            {
                var dto = new PaiementExcelDto
                {
                    NumeroLigne = raw.NumeroLigne,
                    DatePaiement = raw.DatePaiement ?? DateTime.Now,
                    Montant = raw.Montant ?? 0,
                    Devise = raw.Devise ?? "USD",
                    ModePaiement = raw.ModePaiement ?? "Cash",
                    StatutPaiement = "Confirmé",
                    IdUtilisateur = idUtilisateur,
                    NomCompletEtudiantOriginal = raw.NomCompletEtudiant ?? string.Empty,
                    LibelleFraisOriginal = raw.LibelleFrais ?? string.Empty,
                    ReferenceTransaction = raw.ReferenceTransaction,
                    JustificatifUrl = raw.JustificatifUrl,
                    Commentaire = raw.Commentaire
                };

                // Recherche intelligente de l'étudiant
                if (!string.IsNullOrWhiteSpace(raw.NomCompletEtudiant))
                {
                    var (idEtudiant, methode) = FindEtudiantByName(raw.NomCompletEtudiant);
                    dto.IdEtudiant = idEtudiant;
                    dto.MethodeRechercheEtudiant = methode;
                    
                    if (!idEtudiant.HasValue)
                    {
                        dto.Erreurs.Add($"Étudiant '{raw.NomCompletEtudiant}' introuvable dans l'université");
                    }
                }
                else
                {
                    dto.Erreurs.Add("Le nom complet de l'étudiant est obligatoire");
                }

                // Recherche intelligente du frais
                if (!string.IsNullOrWhiteSpace(raw.LibelleFrais))
                {
                    var (idFrais, methode) = FindFraisByName(raw.LibelleFrais);
                    dto.IdFrais = idFrais;
                    dto.MethodeRechercheFrais = methode;
                    
                    if (!idFrais.HasValue)
                    {
                        dto.Erreurs.Add($"Frais '{raw.LibelleFrais}' introuvable dans l'université");
                    }
                }
                else
                {
                    dto.Erreurs.Add("Le libellé du frais est obligatoire");
                }

                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Étape 5 : Validation des données (champs obligatoires, formats)
        /// </summary>
        private void ValidatePaiements(List<PaiementExcelDto> paiements, int idUniversite)
        {
            foreach (var paiement in paiements)
            {
                // Validation des champs obligatoires
                if (paiement.DatePaiement == DateTime.MinValue)
                    paiement.Erreurs.Add("La date de paiement est obligatoire");

                if (paiement.Montant <= 0)
                    paiement.Erreurs.Add("Le montant doit être supérieur à 0");

                if (string.IsNullOrWhiteSpace(paiement.Devise))
                    paiement.Erreurs.Add("La devise est obligatoire");
                else if (!new[] { "USD", "CDF", "EUR" }.Contains(paiement.Devise.ToUpper()))
                    paiement.Erreurs.Add("La devise doit être USD, CDF ou EUR");

                if (string.IsNullOrWhiteSpace(paiement.ModePaiement))
                    paiement.Erreurs.Add("Le mode de paiement est obligatoire");
                else if (!new[] { "Cash", "Carte", "Mobile Money", "Virement", "Chèque" }.Contains(paiement.ModePaiement))
                    paiement.Erreurs.Add("Le mode de paiement doit être : Cash, Carte, Mobile Money, Virement, ou Chèque");

                if (!paiement.IdEtudiant.HasValue)
                    paiement.Erreurs.Add($"Étudiant '{paiement.NomCompletEtudiantOriginal}' introuvable dans l'université {idUniversite}");

                if (!paiement.IdFrais.HasValue)
                    paiement.Erreurs.Add($"Frais '{paiement.LibelleFraisOriginal}' introuvable dans l'université {idUniversite}");
            }
        }

        /// <summary>
        /// Étape 6 : Déduplication des doublons dans le fichier
        /// </summary>
        private void DeduplicateInFile(List<PaiementExcelDto> paiements)
        {
            var seen = new Dictionary<string, int>();

            foreach (var paiement in paiements)
            {
                if (!paiement.EstValide)
                    continue; // Ignorer les lignes déjà invalides

                if (!paiement.IdEtudiant.HasValue || !paiement.IdFrais.HasValue)
                    continue; // Ignorer si étudiant ou frais non trouvé

                var key = $"{paiement.DatePaiement:yyyy-MM-dd}_{paiement.IdEtudiant}_{paiement.IdFrais}_{paiement.Montant}";

                if (seen.ContainsKey(key))
                {
                    paiement.Erreurs.Add($"Doublon détecté dans le fichier (ligne {seen[key]} déjà traitée)");
                    _logger.LogWarning("🔄 Doublon détecté à la ligne {Ligne} (identique à la ligne {LigneOriginale}",
                        paiement.NumeroLigne, seen[key]);
                }
                else
                {
                    seen[key] = paiement.NumeroLigne;
                }
            }
        }

        /// <summary>
        /// Étape 8 : Sauvegarde des paiements échoués dans PaiementCrashed
        /// </summary>
        private async Task SaveCrashedPaiementsAsync(
            List<PaiementExcelDto> paiementsEchoues,
            string nomFichier,
            int idUniversite,
            int idUtilisateur)
        {
            var paiementsCrashed = new List<PaiementCrashed>();

            foreach (var paiement in paiementsEchoues)
            {
                var crashed = new PaiementCrashed
                {
                    DatePaiement = paiement.DatePaiement,
                    Montant = paiement.Montant,
                    Devise = paiement.Devise,
                    ModePaiement = paiement.ModePaiement,
                    StatutPaiement = paiement.StatutPaiement,
                    NomCompletEtudiantOriginal = paiement.NomCompletEtudiantOriginal,
                    LibelleFraisOriginal = paiement.LibelleFraisOriginal,
                    ErreursJson = JsonSerializer.Serialize(paiement.Erreurs),
                    NumeroLigne = paiement.NumeroLigne,
                    NomFichier = nomFichier,
                    IdUtilisateur = idUtilisateur,
                    IdUniversite = idUniversite,
                    ReferenceTransaction = paiement.ReferenceTransaction,
                    JustificatifUrl = paiement.JustificatifUrl,
                    Commentaire = paiement.Commentaire,
                    DateEchec = DateTime.Now
                };

                paiementsCrashed.Add(crashed);
            }

            _context.PaiementsCrashed.AddRange(paiementsCrashed);
            await _context.SaveChangesAsync();

            _logger.LogInformation("💾 {Count} paiements échoués sauvegardés dans PaiementCrashed", paiementsCrashed.Count);
        }

        /// <summary>
        /// Étape 9 : Traitement par lots des paiements valides
        /// </summary>
        private async Task<List<PaiementCree>> ProcessBatchesAsync(List<PaiementExcelDto> paiementsValides)
        {
            var result = new List<PaiementCree>();
            var batches = paiementsValides
                .Select((paiement, index) => new { paiement, index })
                .GroupBy(x => x.index / TAILLE_LOT)
                .Select(g => g.Select(x => x.paiement).ToList())
                .ToList();

            _logger.LogInformation("📦 Traitement de {Count} paiements en {Batches} lot(s)", 
                paiementsValides.Count, batches.Count);

            foreach (var batch in batches)
            {
                foreach (var paiementDto in batch)
                {
                    try
                    {
                        // Créer le paiement
                        var paiement = new Paiement
                        {
                            DatePaiement = paiementDto.DatePaiement,
                            Montant = paiementDto.Montant,
                            Devise = paiementDto.Devise,
                            ModePaiement = paiementDto.ModePaiement,
                            StatutPaiement = paiementDto.StatutPaiement,
                            IdEtudiant = paiementDto.IdEtudiant,
                            IdFrais = paiementDto.IdFrais,
                            IdUtilisateur = paiementDto.IdUtilisateur,
                            ReferenceTransaction = paiementDto.ReferenceTransaction ?? Guid.NewGuid().ToString(),
                            JustificatifUrl = paiementDto.JustificatifUrl ?? string.Empty,
                            Commentaire = paiementDto.Commentaire ?? string.Empty,
                            Statut = true,
                            DateCreation = DateTime.Now
                        };

                        var createdPaiement = await _paiementRepository.CreateAsync(paiement);

                        result.Add(new PaiementCree
                        {
                            IdPaiement = createdPaiement.IdPaiement,
                            DatePaiement = createdPaiement.DatePaiement,
                            Montant = createdPaiement.Montant,
                            Devise = createdPaiement.Devise ?? "USD",
                            ModePaiement = createdPaiement.ModePaiement ?? "Cash",
                            IdEtudiant = createdPaiement.IdEtudiant,
                            IdFrais = createdPaiement.IdFrais,
                            ReferencePaiement = createdPaiement.ReferenceTransaction ?? createdPaiement.ReferencePaiement
                        });

                        _logger.LogInformation("✅ Paiement créé pour l'étudiant {IdEtudiant} (ligne {Ligne})",
                            paiementDto.IdEtudiant, paiementDto.NumeroLigne);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "❌ Erreur lors de la création du paiement (ligne {Ligne})",
                            paiementDto.NumeroLigne);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Génération du message de résultat
        /// </summary>
        private string GenerateResultMessage(BulkPaiementResult result)
        {
            if (result.LignesReussies == result.TotalLignes)
            {
                return $"Traitement terminé : {result.LignesReussies} paiement(s) réussi(s) sur {result.TotalLignes} ligne(s)";
            }
            else if (result.LignesReussies == 0)
            {
                return $"Aucun paiement créé : {result.LignesEchouees} erreur(s) sur {result.TotalLignes} ligne(s)";
            }
            else
            {
                return $"Traitement terminé : {result.LignesReussies} paiement(s) réussi(s) sur {result.TotalLignes} ligne(s), {result.LignesEchouees} échoué(s)";
            }
        }

        /// <summary>
        /// Génère un template Excel pour faciliter la saisie
        /// </summary>
        public byte[] GenerateTemplate()
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Paiements");

            // En-têtes
            var headers = new[]
            {
                "DatePaiement",
                "Montant",
                "Devise",
                "ModePaiement",
                "NomCompletEtudiant",
                "LibelleFrais",
                "ReferenceTransaction",
                "JustificatifUrl",
                "Commentaire"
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
            worksheet.Cells[2, 2].Value = 100.00;
            worksheet.Cells[2, 3].Value = "USD";
            worksheet.Cells[2, 4].Value = "Cash";
            worksheet.Cells[2, 5].Value = "Jean Pierre MUKENDI";
            worksheet.Cells[2, 6].Value = "Minerval";
            worksheet.Cells[2, 7].Value = "REF-001";
            worksheet.Cells[2, 8].Value = "";
            worksheet.Cells[2, 9].Value = "Paiement de minerval";

            // Ajuster la largeur des colonnes
            worksheet.Cells.AutoFitColumns();

            return package.GetAsByteArray();
        }
    }
}

